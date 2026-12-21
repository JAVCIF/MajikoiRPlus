using System;
using System.Collections.Concurrent;
using System.Threading;
using Godot;
using Nexas.Audio;
using Nexas.Runtime;
using Nexas.Video;

namespace MajikoiRPlus.Player;

public partial class ScenePlayer
{
    private const string YuvShader = @"
shader_type canvas_item;
uniform sampler2D cb_tex : filter_linear;
uniform sampler2D cr_tex : filter_linear;
void fragment() {
	float l = (texture(TEXTURE, UV).r * 255.0 - 16.0) * 1.164383;
	float u = texture(cb_tex, UV).r * 255.0 - 128.0;
	float v = texture(cr_tex, UV).r * 255.0 - 128.0;
	vec3 rgb = vec3(l + 1.596027 * v, l - 0.391762 * u - 0.812968 * v, l + 2.017232 * u);
	COLOR = vec4(clamp(rgb / 255.0, 0.0, 1.0), 1.0);
}
";

    private sealed record MovieFrame(byte[] Y, byte[] Cb, byte[] Cr);

    private bool _moviePlaying;
    private bool _movieSkippable;
    private Control? _movieRoot;
    private TextureRect? _movieView;
    private AudioStreamPlayer? _movieAudio;
    private ImageTexture? _movieY;
    private ImageTexture? _movieCb;
    private ImageTexture? _movieCr;
    private Thread? _movieVideoThread;
    private Thread? _movieAudioThread;
    private volatile bool _movieStop;
    private volatile bool _movieVideoDone;
    private BlockingCollection<MovieFrame>? _movieFrames;
    private (short[] Pcm, int Rate)? _moviePcm;
    private volatile bool _moviePcmReady;
    private bool _movieAudioStarted;
    private int _movieWidth;
    private int _movieHeight;
    private double _movieFps;
    private int _movieShown;
    private ulong _movieStartTicks;
    private int _movieVolume;
    private int _movieGeneration;

    private BuiltinResult PlayMovie(string file, int volume, bool skippable)
    {
        if (_skippingOpening) return BuiltinResult.Continue;
        // Como el original: el salto a la siguiente decisión se detiene en el opening (OP.mpg en S y los A,
        // Opening en el original) y este se ve; los demás videos se saltan sin verse.
        if (_jumpToChoice)
        {
            string stem = System.IO.Path.GetFileNameWithoutExtension(file);
            if (!stem.Equals("OP", StringComparison.OrdinalIgnoreCase) && !stem.Equals("Opening", StringComparison.OrdinalIgnoreCase))
            {
                return BuiltinResult.Continue;
            }

            EndJump(false);
        }
        byte[]? data = _game?.ReadMovie(file);
        var probe = new Mpeg1Decoder();
        if (data == null || !probe.Open(data))
        {
            Log($"movie {file}: {(data == null ? "not found" : probe.Error)}");
            return BuiltinResult.Continue;
        }

        StopMovie();
        _movieWidth = probe.Width;
        _movieHeight = probe.Height;
        _movieFps = probe.Fps > 0 ? probe.Fps : 29.97;
        _movieShown = 0;
        _movieSkippable = skippable || _canSkipOpening;
        _movieVolume = volume;
        _movieStop = false;
        _movieVideoDone = false;
        _moviePcmReady = false;
        _moviePcm = null;
        _movieAudioStarted = false;
        _movieY = _movieCb = _movieCr = null;

        _movieRoot = new Control { Size = Screen, ZIndex = 3600, MouseFilter = MouseFilterEnum.Ignore };
        _movieRoot.AddChild(new ColorRect { Size = Screen, Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore });
        _movieView = new TextureRect
        {
            Size = Screen,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Material = new ShaderMaterial { Shader = new Shader { Code = YuvShader } },
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _movieRoot.AddChild(_movieView);
        _stage.AddChild(_movieRoot);

        var frames = new BlockingCollection<MovieFrame>(12);
        _movieFrames = frames;
        _movieVideoThread = new Thread(() => DecodeMovieVideo(probe, frames)) { IsBackground = true, Name = "movie video" };
        _movieVideoThread.Start();
        int generation = ++_movieGeneration;
        _movieAudioThread = new Thread(() => DecodeMovieAudio(data, generation)) { IsBackground = true, Name = "movie audio" };
        _movieAudioThread.Start();

        _movieStartTicks = Time.GetTicksMsec();
        _moviePlaying = true;
        return BuiltinResult.Wait;
    }

    private void DecodeMovieVideo(Mpeg1Decoder decoder, BlockingCollection<MovieFrame> frames)
    {
        try
        {
            int stride = decoder.MbWidth * 16;
            int chromaWidth = (_movieWidth + 1) >> 1;
            int chromaHeight = (_movieHeight + 1) >> 1;
            while (!_movieStop && decoder.TryNextFrame(out byte[] y, out byte[] cb, out byte[] cr))
            {
                var frame = new MovieFrame(Crop(y, stride, _movieWidth, _movieHeight),
                    Crop(cb, stride >> 1, chromaWidth, chromaHeight),
                    Crop(cr, stride >> 1, chromaWidth, chromaHeight));
                while (!_movieStop && !frames.TryAdd(frame, 50))
                {
                }
            }
        }
        catch (ObjectDisposedException)
        {
        }
        catch (Exception exception)
        {
            GD.PushWarning($"[player] movie video: {exception.Message}");
        }

        _movieVideoDone = true;
    }

    private void DecodeMovieAudio(byte[] data, int generation)
    {
        (short[] Pcm, int Rate)? pcm = null;
        try
        {
            byte[] stream = Mpeg1Decoder.DemuxAudio(data);
            pcm = stream.Length > 0 ? Mp2Decoder.Decode(stream) : null;
        }
        catch (Exception exception)
        {
            GD.PushWarning($"[player] movie audio: {exception.Message}");
        }

        if (generation == _movieGeneration)
        {
            _moviePcm = pcm;
            _moviePcmReady = true;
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

    private double MovieClock()
    {
        if (_movieAudioStarted && _movieAudio != null && _movieAudio.Playing)
        {
            return _movieAudio.GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix() - AudioServer.GetOutputLatency();
        }

        return (Time.GetTicksMsec() - _movieStartTicks) / 1000.0;
    }

    private void UpdateMovie()
    {
        if (!_moviePlaying || _movieFrames == null)
        {
            return;
        }

        if (_moviePcmReady && !_movieAudioStarted)
        {
            _movieAudioStarted = true;
            if (_moviePcm is { } pcm && pcm.Pcm.Length > 0)
            {
                var bytes = new byte[pcm.Pcm.Length * 2];
                Buffer.BlockCopy(pcm.Pcm, 0, bytes, 0, bytes.Length);
                var wav = new AudioStreamWav
                {
                    Format = AudioStreamWav.FormatEnum.Format16Bits,
                    Stereo = true,
                    MixRate = pcm.Rate,
                    Data = bytes,
                };
                _movieAudio = new AudioStreamPlayer
                {
                    Stream = wav,
                    Bus = "BGM",
                    VolumeDb = Mathf.LinearToDb(Math.Max(_movieVolume, 1) / 100f),
                };
                AddChild(_movieAudio);
                _movieAudio.Play((float)((Time.GetTicksMsec() - _movieStartTicks) / 1000.0));
            }
        }

        int due = (int)(MovieClock() * _movieFps);
        MovieFrame? latest = null;
        while (_movieShown <= due && _movieFrames.TryTake(out MovieFrame? frame))
        {
            latest = frame;
            _movieShown++;
        }

        if (latest != null)
        {
            ShowMovieFrame(latest);
        }

        bool soundDone = !_movieAudioStarted || _movieAudio == null || !_movieAudio.Playing;
        if (_movieVideoDone && _movieFrames.Count == 0 && soundDone && _moviePcmReady)
        {
            EndMovie();
        }
    }

    private void ShowMovieFrame(MovieFrame frame)
    {
        int chromaWidth = (_movieWidth + 1) >> 1;
        int chromaHeight = (_movieHeight + 1) >> 1;
        Image y = Image.CreateFromData(_movieWidth, _movieHeight, false, Image.Format.L8, frame.Y);
        Image cb = Image.CreateFromData(chromaWidth, chromaHeight, false, Image.Format.L8, frame.Cb);
        Image cr = Image.CreateFromData(chromaWidth, chromaHeight, false, Image.Format.L8, frame.Cr);
        if (_movieView == null)
        {
            return;
        }

        var material = (ShaderMaterial)_movieView.Material;
        if (_movieY == null || _movieCb == null || _movieCr == null)
        {
            _movieY = ImageTexture.CreateFromImage(y);
            _movieCb = ImageTexture.CreateFromImage(cb);
            _movieCr = ImageTexture.CreateFromImage(cr);
            _movieView.Texture = _movieY;
            material.SetShaderParameter("cb_tex", _movieCb);
            material.SetShaderParameter("cr_tex", _movieCr);
        }
        else
        {
            _movieY.Update(y);
            _movieCb.Update(cb);
            _movieCr.Update(cr);
        }
    }

    private bool _canSkipOpening, _skippingOpening;

    private bool SkipOpening()
    {
        if (!_canSkipOpening || _menuOpen || _pauseShade != null || _waitingButton) return false;
        _skippingOpening = true;
        _voice.Stop();
        if (_moviePlaying) EndMovie();
        return true;
    }

    private bool MovieInput(InputEvent @event)
    {
        if (!_moviePlaying && !_canSkipOpening) return false;

        bool skip = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } ||
                    @event is InputEventKey { Pressed: true, Keycode: Key.Enter or Key.Escape or Key.Space or Key.Ctrl };
        if (_canSkipOpening && (skip || IsButtonA(@event) || @event is InputEventScreenTouch { Pressed: true }
            or InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelDown }) && SkipOpening()) return true;
        if (!_moviePlaying) return false;
        if (skip && _movieSkippable)
        {
            EndMovie();
        }

        return true;
    }

    private void EndMovie()
    {
        StopMovie();
        _vm?.Resume(ScriptValue.Zero);
    }

    private void StopMovie()
    {
        _moviePlaying = false;
        _movieStop = true;
        _movieVideoThread?.Join(1000);
        _movieVideoThread = null;
        _movieAudioThread = null;
        _movieFrames?.Dispose();
        _movieFrames = null;
        if (_movieAudio != null && IsInstanceValid(_movieAudio))
        {
            _movieAudio.Stop();
            _movieAudio.QueueFree();
        }

        _movieAudio = null;
        if (_movieRoot != null && IsInstanceValid(_movieRoot))
        {
            _movieRoot.QueueFree();
        }

        _movieRoot = null;
        _movieView = null;
    }
}
