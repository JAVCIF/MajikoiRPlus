#if TOOLS
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Nexas.Formats;
using Nexas.Pac;

namespace MajiRemake.Editor;

/// <summary>The .spm sprite-map viewer: animations (played) and raw patterns, plus PNG export.</summary>
public partial class MajiMountPlugin
{
    private const int ModeAnimations = 0;
    private const int ModePatterns = 1;

    private AcceptDialog? _spmWindow;
    private ItemList? _spmList;
    private TextureRect? _spmPreview;
    private Label? _spmInfo;
    private OptionButton? _spmMode;
    private Timer? _spmTimer;
    private SpmFile? _spm;
    private readonly List<Image> _spmImages = new();
    private int _spmAnimation;
    private int _spmFrame = -1;

    /// <summary>Reads an .spm and renders every pattern from its PNGs.</summary>
    private (SpmFile Spm, List<Image> Rendered)? RenderSpm(PacEntry entry)
    {
        byte[]? bytes = ReadEntry(entry);
        if (bytes == null || _fs == null)
        {
            return null;
        }

        var spm = new SpmFile();
        if (!spm.Parse(bytes))
        {
            GD.PushWarning($"[maji_mount] {entry.QualifiedPath}: {spm.Error}");
            return null;
        }

        // The PNGs live next to the .spm (System.pac); fall back to the game's search order.
        var sources = new List<Image?>();
        foreach (string imageName in spm.Images)
        {
            Image? image = null;
            if (entry.Archive.TryGetEntry(imageName, out PacEntry imageEntry) ||
                _fs.TryResolve(imageName, out imageEntry))
            {
                byte[]? imageBytes = ReadEntry(imageEntry);
                if (imageBytes != null && PacResourceLoader.Decode(imageName, imageBytes) is Texture2D texture)
                {
                    image = texture.GetImage();
                    image.Convert(Image.Format.Rgba8);
                }
            }

            if (image == null)
            {
                GD.PushWarning($"[maji_mount] {entry.Name}: image {imageName} not found");
            }

            sources.Add(image);
        }

        var rendered = new List<Image>(spm.Patterns.Count);
        for (int i = 0; i < spm.Patterns.Count; i++)
        {
            rendered.Add(spm.Render(i, sources));
        }

        return (spm, rendered);
    }

    /// <summary>
    /// Shows a sprite map's animations (or its raw patterns) as thumbnails; selecting one shows
    /// it full size and plays it if it has several frames.
    /// </summary>
    private void OpenSpm(PacEntry entry)
    {
        var result = RenderSpm(entry);
        if (result == null)
        {
            ExtractEntry(entry);
            return;
        }

        EnsureSpmWindow();
        _spm = result.Value.Spm;
        _spmImages.Clear();
        _spmImages.AddRange(result.Value.Rendered);

        _spmMode!.Clear();
        if (_spm.Animations.Count > 0)
        {
            _spmMode.AddItem($"Animations ({_spm.Animations.Count})", ModeAnimations);
        }

        _spmMode.AddItem($"Patterns ({_spmImages.Count})", ModePatterns);
        _spmMode.Select(0);
        FillSpmList();

        _spmWindow!.Title = $"{entry.QualifiedPath} — {_spmImages.Count} patterns, " +
                            $"{_spm.Animations.Count} animations";
        _spmWindow.PopupCenteredRatio(0.75f);
    }

    private bool ShowingAnimations => _spmMode != null && _spmMode.GetSelectedId() == ModeAnimations;

    private void FillSpmList()
    {
        if (_spm == null || _spmList == null || _spmPreview == null || _spmInfo == null)
        {
            return;
        }

        _spmTimer?.Stop();
        _spmList.Clear();
        _spmPreview.Texture = null;
        bool animations = ShowingAnimations;
        int count = animations ? _spm.Animations.Count : _spmImages.Count;
        for (int i = 0; i < count; i++)
        {
            Image image;
            string label;
            string tooltip;
            if (animations)
            {
                SpmFile.Animation animation = _spm.Animations[i];
                image = animation.Frames.Count > 0
                    ? _spm.RenderFrame(animation.Frames[0], _spmImages)
                    : Image.CreateEmpty(1, 1, false, Image.Format.Rgba8);
                label = animation.Name.Length > 0 ? $"{i} {animation.Name}" : i.ToString();
                if (animation.Frames.Count > 1)
                {
                    label += " ▶";
                }

                string patterns = string.Join(" ", animation.Frames.Select(f => string.Join(",", f.Patterns)));
                tooltip = $"animation {i}{(animation.Name.Length > 0 ? " · " + animation.Name : "")} · " +
                          $"{animation.Frames.Count} frame(s) · patterns {patterns}";
            }
            else
            {
                image = _spmImages[i];
                label = $"{i}\n{image.GetWidth()}×{image.GetHeight()}";
                tooltip = $"pattern {i} · {image.GetWidth()}×{image.GetHeight()} · " +
                          string.Join(", ", PartImages(_spm, i));
            }

            int index = _spmList.AddItem(label, ImageTexture.CreateFromImage(Thumbnail(image)));
            _spmList.SetItemTooltip(index, tooltip);
        }

        _spmInfo.Text = $"{_spmImages.Count} patterns from {string.Join(", ", _spm.Images)}";
        if (count > 0)
        {
            _spmList.Select(0);
            OnSpmSelected(0);
        }
    }

    private static Image Thumbnail(Image image)
    {
        var thumbnail = (Image)image.Duplicate();
        int longest = Math.Max(thumbnail.GetWidth(), thumbnail.GetHeight());
        if (longest > 96)
        {
            double factor = 96.0 / longest;
            thumbnail.Resize(Math.Max(1, (int)(thumbnail.GetWidth() * factor)),
                Math.Max(1, (int)(thumbnail.GetHeight() * factor)), Image.Interpolation.Bilinear);
        }

        return thumbnail;
    }

    private static IEnumerable<string> PartImages(SpmFile spm, int index) =>
        spm.Patterns[index].Parts
            .Where(p => p.Image >= 0 && p.Image < spm.Images.Count)
            .Select(p => spm.Images[p.Image])
            .Distinct();

    private void OnSpmSelected(long index)
    {
        _spmTimer?.Stop();
        if (_spm == null || _spmPreview == null)
        {
            return;
        }

        if (!ShowingAnimations)
        {
            if (index >= 0 && index < _spmImages.Count)
            {
                _spmPreview.Texture = ImageTexture.CreateFromImage(_spmImages[(int)index]);
            }

            return;
        }

        if (index < 0 || index >= _spm.Animations.Count)
        {
            return;
        }

        _spmAnimation = (int)index;
        _spmFrame = -1;
        StepSpmAnimation();
    }

    /// <summary>Shows the next frame of the selected animation and waits for its duration.</summary>
    private void StepSpmAnimation()
    {
        if (_spm == null || _spmPreview == null || _spmAnimation >= _spm.Animations.Count)
        {
            return;
        }

        List<SpmFile.Frame> frames = _spm.Animations[_spmAnimation].Frames;
        if (frames.Count == 0)
        {
            _spmPreview.Texture = null;
            return;
        }

        _spmFrame = (_spmFrame + 1) % frames.Count;
        SpmFile.Frame frame = frames[_spmFrame];
        _spmPreview.Texture = ImageTexture.CreateFromImage(_spm.RenderFrame(frame, _spmImages));
        if (frames.Count > 1)
        {
            _spmTimer?.Start(Math.Max(frame.Duration, 1) / 60.0);
        }
    }

    private void EnsureSpmWindow()
    {
        if (_spmWindow != null && GodotObject.IsInstanceValid(_spmWindow))
        {
            return;
        }

        _spmWindow = MakeWindow(new Vector2I(1000, 640));
        var box = new VBoxContainer();
        _spmWindow.AddChild(box);

        _spmMode = new OptionButton();
        _spmMode.ItemSelected += _ => FillSpmList();
        box.AddChild(_spmMode);

        var split = new HSplitContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        box.AddChild(split);

        _spmList = new ItemList
        {
            CustomMinimumSize = new Vector2(360, 0),
            MaxColumns = 0,
            IconMode = ItemList.IconModeEnum.Top,
            FixedColumnWidth = 110,
            SameColumnWidth = true,
        };
        _spmList.ItemSelected += OnSpmSelected;
        split.AddChild(_spmList);

        (Panel stage, TextureRect view) = MakeStage(new Color(0.22f, 0.22f, 0.26f),
            TextureRect.StretchModeEnum.KeepCentered);
        _spmPreview = view;
        split.AddChild(stage);

        _spmInfo = new Label { ClipText = true };
        box.AddChild(_spmInfo);

        _spmTimer = new Timer { OneShot = true };
        _spmTimer.Timeout += StepSpmAnimation;
        _spmWindow.AddChild(_spmTimer);
        _spmWindow.VisibilityChanged += () =>
        {
            if (_spmWindow != null && !_spmWindow.Visible)
            {
                _spmTimer?.Stop();
            }
        };
    }

    /// <summary>Writes every pattern to extracted/&lt;archive&gt;/&lt;name&gt;/NNN.png.</summary>
    private void ExportSpm(PacEntry entry)
    {
        var result = RenderSpm(entry);
        if (result == null)
        {
            return;
        }

        List<Image> images = result.Value.Rendered;
        string folder = ExportFolder(entry);
        for (int i = 0; i < images.Count; i++)
        {
            images[i].SavePng(folder.PathJoin($"{i:000}.png"));
        }

        GD.Print($"[maji_mount] {entry.QualifiedPath} -> {folder} ({images.Count} patterns)");
    }
}
#endif
