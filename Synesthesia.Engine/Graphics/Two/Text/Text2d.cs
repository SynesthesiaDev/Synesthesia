// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Textures;
using Synesthesia.Engine.Platform.Render;
using Synesthesia.Engine.Resources;
using Synesthesia.Engine.Util;
using Synesthesia.Localization;
using Synesthesia.Utils.Extensions;

namespace Synesthesia.Engine.Graphics.Two.Text;

public class Text2D : Drawable2D
{
    private const float spread = 8f;
    private const string default_font_atlas = "Synesthesia.Resources.Fonts.MapleMono-ExtraLight.fna";

    [Injected]
    private Renderer2D renderer = null!;

    [Injected]
    private IResourceStore<Font> fontResourceStore = null!;

    [Injected]
    private LocalizationManager localizationManager = null!;

    private Font defaultFont = null!;

    public float FontSize { get; set; } = 16f;

    private uint packedColor;

    public long? Count
    {
        get;
        set
        {
            field = value;
            if (IsLoaded) updateLocale(Text);
        }
    } = null;

    public LocalizableString Text
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            updateLocale(value);
            Invalidate(Invalidation.Size);
        }
    } = "";

    public string ResolvedText { get; private set; } = "";

    private IDisposable localeChangeCallback = null!;

    public FontWeight Weight { get; set; } = FontWeight.Normal;

    public Font Font { get; set; } = null!;

    public Color Color
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.DrawNode);
        }
    } = Color.White;

    private void updateLocale(LocalizableString text)
    {
        if (!IsLoaded) return;
        ResolvedText = localizationManager.GetString(text, Count);
        Invalidate(Invalidation.Size);
    }

    protected override void OnLoading()
    {
        defaultFont = fontResourceStore.Get(default_font_atlas);
        Font = defaultFont;

        base.OnLoading();
    }

    protected override void OnLayout(Invalidation dirty)
    {
        base.OnLayout(dirty);

        if (dirty.HasFlagFast(Invalidation.Size))
        {
            Size = Font.MeasureText(ResolvedText, FontSize);
        }

        if (dirty.HasFlagFast(Invalidation.DrawNode))
        {
            packedColor = Color.ToRgba32();
        }
    }

    protected override void LoadComplete()
    {
        localeChangeCallback = localizationManager.Current.OnChange(_ =>
        {
            updateLocale(Text);
        }, true);

        base.LoadComplete();
    }

    protected override void OnDraw2d()
    {
        if (!Font.Atlas.TextureAtlas.IsUploaded || string.IsNullOrWhiteSpace(ResolvedText)) return;

        float scale = FontSize / FontAtlas.RENDER_SIZE;
        var cursorX = spread * scale;
        var baselineY = (Font.Atlas.Ascent + spread) * scale;

        foreach (var character in ResolvedText)
        {
            if (!Font.Atlas.Glyphs.TryGetValue(character, out var glyph))
            {
                if (character == ' ')
                {
                    cursorX += (Font.Atlas.Glyphs.TryGetValue(' ', out var s)) ? s.Advance * scale : (FontSize / 3f);
                }

                continue;
            }

            var region = Font.Atlas.TextureAtlas.GetRegionOrNull(glyph.RegionHandle);
            if (region != null)
            {
                var charPos = new Vector2(
                    cursorX + (glyph.Bearing.X - spread) * scale,
                    baselineY - (glyph.Bearing.Y + spread) * scale
                );

                renderer.DrawQuad(
                    drawMatrix: DrawMatrix,
                    position: charPos,
                    size: region.Value.Size * scale,
                    alpha: InheritedAlpha,
                    packedColor: packedColor,
                    borderThickness: 0,
                    borderHasSingleColor: true,
                    borderColor: CachedBorderColor,
                    texture: Font.Atlas.TextureAtlas.Texture,
                    textureCoord: region.Value.UvRect,
                    vertexMode: VertexMode.Font,
                    cornerRadius: getWeightRadius()
                );
            }

            cursorX += glyph.Advance * scale;
        }
    }

    public Animation<Color> FadeColorTo(Color newColor, long duration, Easing easing)
    {
        return TransformTo(nameof(Color), Color, newColor, duration, easing, Transforms.COLOR, color => Color = color);
    }

    protected override void Dispose(bool isDisposing)
    {
        localeChangeCallback.Dispose();
        base.Dispose(isDisposing);
    }

    private float getWeightRadius()
    {
        return Weight switch
        {
            FontWeight.Bold => 0.32f,
            FontWeight.Normal => 0.26f,
            FontWeight.Thin => 0.19f,
            _ => 0.23f,
        };
    }
}
