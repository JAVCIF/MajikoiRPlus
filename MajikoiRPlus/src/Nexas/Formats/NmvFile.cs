using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Godot;

namespace Nexas.Formats;

public sealed class NmvFile
{
    private const uint TagFull = 0x46617247;
    private const uint TagKey = 0x4B617247;
    private const uint TagOgg = 0x5367674F;

    private byte[] _bytes = Array.Empty<byte>();

    public sealed record FrameInfo(int Time, int Offset, int Size);

    public sealed record DecodedFrame(Image Color, Image? Alpha, byte[] Jpeg);

    public int Version { get; private set; }
    public int Mode { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int BytesPerPixel { get; private set; }
    public List<FrameInfo> Frames { get; } = new();

    public byte[] Audio { get; private set; } = Array.Empty<byte>();

    public string Error { get; private set; } = "";

    public bool Parse(byte[] bytes)
    {
        _bytes = bytes;
        Frames.Clear();
        Audio = Array.Empty<byte>();
        Error = "";
        if (bytes.Length < 6)
        {
            Error = "too small to be an .nmv";
            return false;
        }

        Version = bytes[0];
        Mode = bytes[1];
        var audio = new List<byte>();
        int p = 2;
        int size = bytes.Length;
        while (p + 4 <= size)
        {
            uint tag = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(p));
            if (tag == TagFull)
            {
                if (p + 17 > size)
                {
                    break;
                }

                Width = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 4));
                Height = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 8));
                BytesPerPixel = bytes[p + 12];
                int length = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 13));
                Frames.Add(new FrameInfo(0, p + 17, length));
                p += 17 + length;
            }
            else if (tag == TagKey)
            {
                if (p + 12 > size)
                {
                    break;
                }

                int time = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 4));
                int length = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(p + 8));
                Frames.Add(new FrameInfo(time, p + 12, length));
                p += 12 + length;
            }
            else if (tag == TagOgg)
            {
                if (p + 27 > size)
                {
                    break;
                }

                int segments = bytes[p + 26];
                int length = 27 + segments;
                for (int i = 0; i < segments && p + 27 + i < size; i++)
                {
                    length += bytes[p + 27 + i];
                }

                length = Math.Min(length, size - p);
                audio.AddRange(new ArraySegment<byte>(bytes, p, length));
                p += length;
            }
            else
            {
                p++;
            }
        }

        Audio = audio.ToArray();
        if (Frames.Count == 0 || Width <= 0 || Height <= 0)
        {
            Error = "no GraF frame found";
            return false;
        }

        foreach (FrameInfo frame in Frames)
        {
            if (frame.Size < 0 || (long)frame.Offset + frame.Size > size)
            {
                Error = "frame data runs past the end of the file";
                return false;
            }
        }

        return true;
    }

    public int DurationMs
    {
        get
        {
            if (Frames.Count < 2)
            {
                return 1000;
            }

            int last = Frames[^1].Time;
            return last + Math.Max(last - Frames[^2].Time, 1);
        }
    }

    public double FramesPerSecond =>
        Frames.Count < 2 || Frames[^1].Time <= 0 ? 0 : (Frames.Count - 1) * 1000.0 / Frames[^1].Time;

    public int FrameAt(int timeMs)
    {
        int low = 0, high = Frames.Count - 1;
        while (low < high)
        {
            int mid = (low + high + 1) / 2;
            if (Frames[mid].Time <= timeMs)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        return low;
    }

    // Fork: formato según Majikoi Project Studio (media.py). Cabecera: u16 variante, "GraF",
    // ancho, alto, códec (byte 14, aquí BytesPerPixel).
    //   códec 3              zlib(JPEG) opaco; fondo negro = vacío.
    //   códec 4, variante 4  sin zlib: u32 tamaño + JPEG máscara (0 transparente, 128 opaco) + JPEG color.
    //   códec 4, variante 3  zlib: plano alfa ancho×alto (diferencias horizontales por fila, de abajo arriba)
    //                        + JPEG color con R/B intercambiados.
    //   códec 4, variante 0  zlib: BGRA de abajo arriba, filas alineadas a 4 píxeles, cada canal como
    //                        diferencias horizontales por fila.
    //   Las diferencias se dedujeron de los archivos reales (valores agrupados en 0..3 y 252..255).
    private bool? _fullRangeMask;

    // Fork: true si la máscara de todos los fotogramas (variante 4) llega a 250 o más; se mira una
    // vez por archivo para que todos los fotogramas se traten igual y no parpadee.
    private bool FullRangeMask()
    {
        if (_fullRangeMask is bool known)
        {
            return known;
        }

        bool full = Frames.Count > 0;
        foreach (FrameInfo info in Frames)
        {
            try
            {
                byte[] payload = _bytes.AsSpan(info.Offset, info.Size).ToArray();
                int size = BinaryPrimitives.ReadInt32LittleEndian(payload);
                Image mask = Jpeg(payload[4..(4 + size)], "mask");
                mask.Convert(Image.Format.L8);
                byte peak = 0;
                foreach (byte value in mask.GetData())
                {
                    peak = Math.Max(peak, value);
                }

                if (peak < 250)
                {
                    full = false;
                    break;
                }
            }
            catch (Exception)
            {
                full = false;
                break;
            }
        }

        _fullRangeMask = full;
        return full;
    }

    public int Variant => _bytes.Length >= 2 ? BinaryPrimitives.ReadUInt16LittleEndian(_bytes) : 0;

    public DecodedFrame? DecodeFrame(int index)
    {
        FrameInfo info = Frames[index];
        byte[] payload = _bytes.AsSpan(info.Offset, info.Size).ToArray();
        try
        {
            if (BytesPerPixel == 3)
            {
                byte[] jpeg = Inflate(payload);
                Image color = Jpeg(jpeg, "JPEG");
                if (Variant == 3)
                {
                    color = SwapRedBlue(color);
                }

                return new DecodedFrame(color, null, jpeg);
            }

            if (Variant == 4)
            {
                int maskSize = BinaryPrimitives.ReadInt32LittleEndian(payload);
                if (maskSize < 2 || 4 + maskSize >= payload.Length)
                {
                    throw new InvalidDataException($"tamaño de máscara {maskSize} inválido");
                }

                Image mask = Jpeg(payload[4..(4 + maskSize)], "máscara");
                mask.Convert(Image.Format.L8);
                byte[] a = mask.GetData();
                // Fork: la máscara se duplica (スピード線1_H.nmv, 打撃15_H.nmv), salvo en los archivos que
                // llegan a 255 en todos los fotogramas (la luz 日差し1左上_H.nmv de S): duplicarla lo
                // saturaba todo y la luz salía mucho más fuerte que en el original.
                if (!FullRangeMask())
                {
                    for (int i = 0; i < a.Length; i++)
                    {
                        a[i] = (byte)Math.Min(255, a[i] * 255 / 128);
                    }
                }

                byte[] colorJpeg = payload[(4 + maskSize)..];
                // El color va en BGR como en la variante 3 (comprobado: 打撃15_H sale azul y
                // 氷菓風エフェクト赤_H, "rojo", sale rojo solo con el cambio).
                Image color = SwapRedBlue(Jpeg(colorJpeg, "color"));
                return new DecodedFrame(color, Image.CreateFromData(mask.GetWidth(), mask.GetHeight(), false, Image.Format.L8, a), colorJpeg);
            }

            byte[] raw = Inflate(payload);
            if (Variant == 3)
            {
                int plane = Width * Height;
                if (raw.Length <= plane + 2 || raw[plane] != 0xFF || raw[plane + 1] != 0xD8)
                {
                    throw new InvalidDataException("no hay JPEG tras la máscara");
                }

                Image color = Jpeg(raw[plane..], "color");
                color.Convert(Image.Format.Rgb8);
                byte[] rgb = color.GetData();
                var alpha = new byte[plane];
                int count = Math.Min(plane, rgb.Length / 3);
                // El plano es el alfa real, guardado como diferencias horizontales por fila
                // (suma acumulada módulo 256) y de abajo arriba.
                for (int y = 0; y < Height; y++)
                {
                    int auxRow = (Height - 1 - y) * Width;
                    int sum = 0;
                    for (int x = 0; x < Width; x++)
                    {
                        sum = (sum + raw[auxRow + x]) & 255;
                        int i = y * Width + x;
                        if (i >= count)
                        {
                            continue;
                        }

                        int o = i * 3;
                        (rgb[o], rgb[o + 2]) = (rgb[o + 2], rgb[o]);
                        alpha[i] = (byte)sum;
                    }
                }

                Image fixedColor = Image.CreateFromData(Width, Height, false, Image.Format.Rgb8, rgb);
                return new DecodedFrame(fixedColor, Image.CreateFromData(Width, Height, false, Image.Format.L8, alpha), raw[plane..]);
            }

            if (Variant == 0)
            {
                // Lo que se alinea a 4 es el alto, no la fila: 驚き11.nmv (150×150) trae 152 filas de
                // 150 píxeles. Con 150×150 las dos lecturas miden lo mismo; la de filas de 152 salía
                // inclinada. Las filas sobrantes quedan al final (arriba de la imagen).
                int stride = Width;
                if (raw.Length < Width * Height * 4 || raw.Length % (Width * 4) != 0)
                {
                    stride = (Width + 3) & ~3;
                    if (raw.Length != stride * Height * 4 && Height > 0 && raw.Length % (Height * 4) == 0)
                    {
                        stride = raw.Length / (Height * 4);
                    }
                }

                if (stride < Width || raw.Length < stride * Height * 4)
                {
                    throw new InvalidDataException($"RGBA mide {raw.Length}, esperaba {stride * Height * 4}");
                }

                // BGRA de abajo arriba, cada canal como diferencias horizontales por fila.
                var packed = new byte[Width * Height * 4];
                for (int y = 0; y < Height; y++)
                {
                    int src = (Height - 1 - y) * stride * 4;
                    int dst = y * Width * 4;
                    int b = 0, g = 0, r = 0, a = 0;
                    for (int x = 0; x < Width; x++)
                    {
                        int o = src + x * 4;
                        b = (b + raw[o]) & 255;
                        g = (g + raw[o + 1]) & 255;
                        r = (r + raw[o + 2]) & 255;
                        a = (a + raw[o + 3]) & 255;
                        int d = dst + x * 4;
                        packed[d] = (byte)r;
                        packed[d + 1] = (byte)g;
                        packed[d + 2] = (byte)b;
                        packed[d + 3] = (byte)a;
                    }
                }

                return new DecodedFrame(Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, packed), null, Array.Empty<byte>());
            }

            throw new InvalidDataException($"variante {Variant} no soportada");
        }
        catch (Exception exception)
        {
            Error = $"frame {index} (códec {BytesPerPixel}, variante {Variant}): {exception.Message}";
            return null;
        }
    }

    private static Image SwapRedBlue(Image image)
    {
        image.Convert(Image.Format.Rgb8);
        byte[] rgb = image.GetData();
        for (int o = 0; o + 2 < rgb.Length; o += 3)
        {
            (rgb[o], rgb[o + 2]) = (rgb[o + 2], rgb[o]);
        }

        return Image.CreateFromData(image.GetWidth(), image.GetHeight(), false, Image.Format.Rgb8, rgb);
    }

    private static byte[] Inflate(byte[] data)
    {
        using var input = new MemoryStream(data, writable: false);
        using var zlib = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        zlib.CopyTo(output);
        return output.ToArray();
    }

    private static Image Jpeg(byte[] data, string what)
    {
        var image = new Image();
        if (image.LoadJpgFromBuffer(data) != Godot.Error.Ok)
        {
            throw new InvalidDataException($"{what} JPEG no decodifica");
        }

        return image;
    }

    private static int IndexOfJpeg(byte[] data)
    {
        for (int i = 0; i + 2 < data.Length; i++)
        {
            if (data[i] == 0xFF && data[i + 1] == 0xD8 && data[i + 2] == 0xFF)
            {
                return i;
            }
        }

        return -1;
    }

    // Máscara antes del JPEG: tal cual si mide ancho×alto, o comprimida con zlib/deflate.
    private static byte[]? MaskFrom(byte[] prefix, int plane)
    {
        if (prefix.Length == plane)
        {
            return prefix;
        }

        foreach (int skip in new[] { 0, 4, 8 })
        {
            if (prefix.Length <= skip + 2)
            {
                continue;
            }

            foreach (bool raw in new[] { false, true })
            {
                try
                {
                    using var input = new MemoryStream(prefix, skip, prefix.Length - skip, writable: false);
                    using Stream inflate = raw ? new DeflateStream(input, CompressionMode.Decompress) : new ZLibStream(input, CompressionMode.Decompress);
                    using var output = new MemoryStream();
                    inflate.CopyTo(output);
                    if (output.Length >= plane)
                    {
                        return output.ToArray()[..plane];
                    }
                }
                catch (Exception)
                {
                    // probar la siguiente variante
                }
            }
        }

        return null;
    }

    // Fork: la máscara de algunos efectos usa una escala menor que 0-255 (p. ej. 0-16); se estira.
    private static byte[] NormalizeAlpha(byte[] alpha)
    {
        int max = 0;
        foreach (byte value in alpha)
        {
            if (value > max)
            {
                max = value;
            }
        }

        if (max == 0 || max >= 200)
        {
            return alpha;
        }

        var scaled = new byte[alpha.Length];
        for (int i = 0; i < alpha.Length; i++)
        {
            scaled[i] = (byte)Math.Min(255, alpha[i] * 255 / max);
        }

        return scaled;
    }

    private DecodedFrame? RawFrame(byte[] data)
    {
        int plane = Width * Height;
        if (plane <= 0)
        {
            return null;
        }

        var rgba = new byte[plane * 4];
        if (data.Length >= plane * 4)
        {
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = data[i * 4 + 2];
                rgba[i * 4 + 1] = data[i * 4 + 1];
                rgba[i * 4 + 2] = data[i * 4];
                rgba[i * 4 + 3] = data[i * 4 + 3];
            }
        }
        else if (data.Length >= plane * 3)
        {
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = data[i * 3 + 2];
                rgba[i * 4 + 1] = data[i * 3 + 1];
                rgba[i * 4 + 2] = data[i * 3];
                rgba[i * 4 + 3] = 255;
            }
        }
        else if (data.Length >= plane)
        {
            // Solo máscara: blanco con esa transparencia (líneas de velocidad, destellos...).
            byte[] alpha = NormalizeAlpha(data[..plane]);
            for (int i = 0; i < plane; i++)
            {
                rgba[i * 4] = rgba[i * 4 + 1] = rgba[i * 4 + 2] = 255;
                rgba[i * 4 + 3] = alpha[i];
            }
        }
        else
        {
            return null;
        }

        Image image = Image.CreateFromData(Width, Height, false, Image.Format.Rgba8, rgba);
        image.FlipY();
        return new DecodedFrame(image, null, Array.Empty<byte>());
    }
}
