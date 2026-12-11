#if TOOLS
using System;
using System.Collections.Concurrent;
using System.Threading;
using Godot;
using Nexas.Video;

namespace MajiRemake.Editor;

/// <summary>
/// Editor window that plays an MPEG-1 movie (Effect.pac's .mpg files). A background thread
/// decodes a few frames ahead; the window shows them at the movie's frame rate and loops.
/// Picture only: the MP2 audio track is not decoded.
/// </summary>
[Tool]
public partial class MpegPlayer : AcceptDialog
{
    private const int AheadFrames = 12;

    private const string ShaderCode = @"
shader_type canvas_item;
uniform sampler2D cb_tex : filter_linear;
uniform sampler2D cr_tex : filter_linear;
void fragment() {
	// ITU-R BT.601, studio range.
	float l = (texture(TEXTURE, UV).r * 255.0 - 16.0) * 1.164383;
	float u = texture(cb_tex, UV).r * 255.0 - 128.0;
	float v = texture(cr_tex, UV).r * 255.0 - 128.0;
	vec3 rgb = vec3(l + 1.596027 * v, l - 0.391762 * u - 0.812968 * v, l + 2.017232 * u);
	COLOR = vec4(clamp(rgb / 255.0, 0.0, 1.0), 1.0);
}
";

    private sealed record Frame(byte[] Y, byte[] Cb, byte[] Cr);

    private TextureRect _view = null!;
    private Label _status = null!;
    private ImageTexture? _yTexture;
    private ImageTexture? _cbTexture;
    private ImageTexture? _crTexture;

    private Thread? _thread;
    private volatile bool _stop;
    private BlockingCollection<Frame>? _frames;
    private string _decodeError = "";

    private string _label = "";
    private int _width;
    private int _height;
    private double _fps = 30;
    private int _shown;
    private ulong _nextDue;

    public MpegPlayer()
    {
        OkButtonText = "Close";
        MinSize = new Vector2I(640, 520);
        Exclusive = false;
        Confirmed += Stop;
        Canceled += Stop;
        CloseRequested += Stop;

        var box = new VBoxContainer();
        AddChild(box);

        var stage = new Panel { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        stage.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = Colors.Black });
        box.AddChild(stage);

        _view = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Material = new ShaderMaterial { Shader = new Shader { Code = ShaderCode } },
        };
        _view.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        stage.AddChild(_view);

        _status = new Label { ClipText = true };
        box.AddChild(_status);
        SetProcess(false);
    }

    /// <summary>Starts decoding and playing data (the bytes of an .mpg file).</summary>
    public void Play(byte[] data, string label)
    {
        Stop();
        var probe = new Mpeg1Decoder();
        if (!probe.Open(data))
        {
            GD.PushWarning($"[maji_mount] {label}: {probe.Error}");
            return;
        }

        _label = label;
        _width = probe.Width;
        _height = probe.Height;
        _fps = probe.Fps > 0 ? probe.Fps : 30;
        _shown = 0;
        _decodeError = "";
        _yTexture = _cbTexture = _crTexture = null;
        _view.Texture = null;
        Title = $"{label} — {_width}×{_height}, {_fps:0.##} fps";
        _status.Text = "Decoding…";

        _stop = false;
        _frames = new BlockingCollection<Frame>(AheadFrames);
        BlockingCollection<Frame> frames = _frames;
        _thread = new Thread(() => Decode(probe, data, frames)) { IsBackground = true, Name = "MPEG-1 decode" };
        _thread.Start();

        _nextDue = Time.GetTicksMsec();
        SetProcess(true);
        PopupCenteredRatio(0.6f);
    }

    public void Stop()
    {
        SetProcess(false);
        _stop = true;
        if (_thread != null)
        {
            // The decoder checks _stop at least every 50 ms.
            _thread.Join(2000);
            _thread = null;
        }

        _frames?.Dispose();
        _frames = null;
    }

    public override void _ExitTree() => Stop();

    // --- Decoding thread ------------------------------------------------------------

    /// <summary>Decodes the movie over and over, a few frames ahead of playback.</summary>
    private void Decode(Mpeg1Decoder decoder, byte[] data, BlockingCollection<Frame> frames)
    {
        try
        {
            int stride = decoder.MbWidth * 16;
            int chromaWidth = (_width + 1) >> 1;
            int chromaHeight = (_height + 1) >> 1;
            while (!_stop)
            {
                if (!decoder.TryNextFrame(out byte[] y, out byte[] cb, out byte[] cr))
                {
                    // End of the movie: start again for the loop.
                    if (!decoder.Open(data))
                    {
                        _decodeError = decoder.Error;
                        return;
                    }

                    continue;
                }

                var frame = new Frame(Crop(y, stride, _width, _height),
                    Crop(cb, stride >> 1, chromaWidth, chromaHeight),
                    Crop(cr, stride >> 1, chromaWidth, chromaHeight));
                while (!_stop && !frames.TryAdd(frame, 50))
                {
                }
            }
        }
        catch (Exception exception) when (exception is not ThreadInterruptedException)
        {
            _decodeError = exception.Message;
        }
    }

    private static byte[] Crop(byte[] plane, int stride, int width, int height)
    {
        var output = new byte[width * height];
        for (int row = 0; row < height; row++)
        {
            Buffer.BlockCopy(plane, row * stride, output, row * width, width);
        }

        return output;
    }

    // --- Playback ---------------------------------------------------------------------

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            Stop();
            return;
        }

        ulong now = Time.GetTicksMsec();
        if (_frames != null && now >= _nextDue && _frames.TryTake(out Frame? frame))
        {
            ShowFrame(frame);
            _shown++;
            // Keep to the frame rate without drifting; catch up if we fell behind.
            _nextDue = Math.Max(_nextDue + (ulong)(1000.0 / _fps), now);
        }

        _status.Text = _decodeError.Length > 0
            ? "decoder stopped: " + _decodeError
            : $"frame {_shown} · {_width}×{_height} · {_fps:0.##} fps · no audio";
    }

    private void ShowFrame(Frame frame)
    {
        int chromaWidth = (_width + 1) >> 1;
        int chromaHeight = (_height + 1) >> 1;
        Image y = Image.CreateFromData(_width, _height, false, Image.Format.L8, frame.Y);
        Image cb = Image.CreateFromData(chromaWidth, chromaHeight, false, Image.Format.L8, frame.Cb);
        Image cr = Image.CreateFromData(chromaWidth, chromaHeight, false, Image.Format.L8, frame.Cr);

        var material = (ShaderMaterial)_view.Material;
        if (_yTexture == null || _cbTexture == null || _crTexture == null)
        {
            _yTexture = ImageTexture.CreateFromImage(y);
            _cbTexture = ImageTexture.CreateFromImage(cb);
            _crTexture = ImageTexture.CreateFromImage(cr);
            _view.Texture = _yTexture;
            material.SetShaderParameter("cb_tex", _cbTexture);
            material.SetShaderParameter("cr_tex", _crTexture);
        }
        else
        {
            _yTexture.Update(y);
            _cbTexture.Update(cb);
            _crTexture.Update(cr);
        }
    }
}
#endif
