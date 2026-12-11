#if TOOLS
using System.Text;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>The .nmv animation player and exporter, and the .mpg movie player.</summary>
public partial class MajiMountPlugin
{
    /// <summary>Joins an .nmv frame's JPEG colour with its separate alpha plane on the GPU.</summary>
    private const string NmvShader = @"
shader_type canvas_item;
uniform sampler2D alpha_tex : filter_linear;
uniform bool use_alpha = true;
void fragment() {
	vec4 c = texture(TEXTURE, UV);
	COLOR = vec4(c.rgb, use_alpha ? texture(alpha_tex, UV).r : 1.0);
}
";

    private AcceptDialog? _nmvWindow;
    private TextureRect? _nmvView;
    private Label? _nmvLabel;
    private Timer? _nmvTimer;
    private AudioStreamPlayer? _nmvAudio;
    private NmvFile? _nmv;
    private ImageTexture? _nmvColor;
    private ImageTexture? _nmvAlpha;
    private int _nmvFrame = -1;
    private ulong _nmvStarted;
    private MpegPlayer? _mpegPlayer;

    // --- .mpg ------------------------------------------------------------------------------

    private void PlayMpeg(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return;
        }

        if (_mpegPlayer == null || !GodotObject.IsInstanceValid(_mpegPlayer))
        {
            _mpegPlayer = new MpegPlayer();
            EditorInterface.Singleton.GetBaseControl().AddChild(_mpegPlayer);
        }

        StopNmv();
        _mpegPlayer.Play(bytes, entry.QualifiedPath);
    }

    // --- .nmv ------------------------------------------------------------------------------

    private static NmvFile? ReadNmv(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null)
        {
            return null;
        }

        var nmv = new NmvFile();
        if (!nmv.Parse(bytes))
        {
            GD.PushWarning($"[maji_mount] {entry.QualifiedPath}: {nmv.Error}");
            return null;
        }

        return nmv;
    }

    private void PlayNmv(PacEntry entry)
    {
        NmvFile? nmv = ReadNmv(entry);
        if (nmv == null)
        {
            return;
        }

        StopNmv();
        EnsureNmvWindow();
        _nmv = nmv;
        _nmvFrame = -1;
        _nmvColor = null;
        _nmvAlpha = null;

        string title = $"{entry.QualifiedPath} — {nmv.Width}×{nmv.Height}, {nmv.Frames.Count} frames, " +
                       $"{nmv.FramesPerSecond:0.0} fps, {nmv.DurationMs / 1000.0:0.00}s" +
                       (nmv.Audio.Length > 0 ? ", with audio" : "");
        _nmvWindow!.Title = title;
        _nmvLabel!.Text = title;

        if (nmv.Audio.Length > 0)
        {
            AudioStreamOggVorbis? stream = AudioStreamOggVorbis.LoadFromBuffer(nmv.Audio);
            if (stream != null)
            {
                stream.Loop = true;
                _nmvAudio!.Stream = stream;
                _nmvAudio.Play();
            }
        }

        _nmvStarted = Time.GetTicksMsec();
        ShowNmvFrame(0);
        _nmvTimer!.Start();
        _nmvWindow.PopupCenteredRatio(0.6f);
    }

    private void EnsureNmvWindow()
    {
        if (_nmvWindow != null && GodotObject.IsInstanceValid(_nmvWindow))
        {
            return;
        }

        _nmvWindow = MakeWindow(new Vector2I(640, 480));
        _nmvWindow.Confirmed += StopNmv;
        _nmvWindow.Canceled += StopNmv;
        _nmvWindow.CloseRequested += StopNmv;

        var box = new VBoxContainer();
        _nmvWindow.AddChild(box);
        (Panel stage, TextureRect view) = MakeStage(new Color(0.16f, 0.16f, 0.18f),
            TextureRect.StretchModeEnum.KeepAspectCentered);
        view.Material = new ShaderMaterial { Shader = new Shader { Code = NmvShader } };
        _nmvView = view;
        box.AddChild(stage);

        _nmvLabel = new Label { ClipText = true };
        box.AddChild(_nmvLabel);

        _nmvTimer = new Timer { WaitTime = 1.0 / 120.0 };
        _nmvTimer.Timeout += TickNmv;
        _nmvWindow.AddChild(_nmvTimer);

        _nmvAudio = new AudioStreamPlayer();
        _nmvWindow.AddChild(_nmvAudio);
    }

    private void TickNmv()
    {
        if (_nmv == null || _nmvWindow == null || !_nmvWindow.Visible)
        {
            StopNmv();
            return;
        }

        ulong elapsed = (Time.GetTicksMsec() - _nmvStarted) % (ulong)System.Math.Max(_nmv.DurationMs, 1);
        ShowNmvFrame(_nmv.FrameAt((int)elapsed));
    }

    private void ShowNmvFrame(int index)
    {
        if (_nmv == null || _nmvView == null || index == _nmvFrame)
        {
            return;
        }

        NmvFile.DecodedFrame? frame = _nmv.DecodeFrame(index);
        if (frame == null)
        {
            GD.PushWarning("[maji_mount] " + _nmv.Error);
            StopNmv();
            return;
        }

        _nmvFrame = index;
        if (_nmvColor == null || (Vector2I)_nmvColor.GetSize() != frame.Color.GetSize())
        {
            _nmvColor = ImageTexture.CreateFromImage(frame.Color);
            _nmvView.Texture = _nmvColor;
        }
        else
        {
            _nmvColor.Update(frame.Color);
        }

        var material = (ShaderMaterial)_nmvView.Material;
        material.SetShaderParameter("use_alpha", frame.Alpha != null);
        if (frame.Alpha != null)
        {
            if (_nmvAlpha == null || (Vector2I)_nmvAlpha.GetSize() != frame.Alpha.GetSize())
            {
                _nmvAlpha = ImageTexture.CreateFromImage(frame.Alpha);
                material.SetShaderParameter("alpha_tex", _nmvAlpha);
            }
            else
            {
                _nmvAlpha.Update(frame.Alpha);
            }
        }
    }

    private void StopNmv()
    {
        if (_nmvTimer != null && GodotObject.IsInstanceValid(_nmvTimer))
        {
            _nmvTimer.Stop();
        }

        if (_nmvAudio != null && GodotObject.IsInstanceValid(_nmvAudio))
        {
            _nmvAudio.Stop();
        }

        _nmv = null;
    }

    /// <summary>
    /// Writes every frame as NNNN.jpg (colour) and NNNN_alpha.png (alpha) plus frames.csv with
    /// the timings (and audio.ogg if there is sound), into extracted/&lt;archive&gt;/&lt;name&gt;/.
    /// </summary>
    private void ExportNmv(PacEntry entry)
    {
        NmvFile? nmv = ReadNmv(entry);
        if (nmv == null)
        {
            return;
        }

        string folder = ExportFolder(entry);
        var timings = new StringBuilder("frame,time_ms,color,alpha\n");
        int written = 0;
        for (int i = 0; i < nmv.Frames.Count; i++)
        {
            NmvFile.DecodedFrame? frame = nmv.DecodeFrame(i);
            if (frame == null)
            {
                GD.PushWarning("[maji_mount] " + nmv.Error);
                continue;
            }

            string stem = $"{i:0000}";
            WriteFile(folder.PathJoin(stem + ".jpg"), frame.Jpeg);
            string alphaName = "";
            if (frame.Alpha != null)
            {
                alphaName = stem + "_alpha.png";
                frame.Alpha.SavePng(folder.PathJoin(alphaName));
            }

            timings.Append($"{i},{nmv.Frames[i].Time},{stem}.jpg,{alphaName}\n");
            written++;
        }

        WriteText(folder.PathJoin("frames.csv"), timings.ToString());
        if (nmv.Audio.Length > 0)
        {
            WriteFile(folder.PathJoin("audio.ogg"), nmv.Audio);
        }

        GD.Print($"[maji_mount] {entry.QualifiedPath} -> {folder} ({written} frames)");
    }
}
#endif
