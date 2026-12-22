// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Components.Two.Barebones;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine.Components.Two.Default;

public class DefaultTextbox : CompositeDrawable2D, IAcceptsFocus, ICanBeDisabled
{
    private static readonly Gradient border_active_color = Gradient.Single(EngineBranding.LIGHT_BLUE);
    private static readonly Gradient border_inactive_color = Gradient.Single(EngineBranding.NEW_BUTTON_DARK_BG);
    private static readonly Color background_color = EngineBranding.NEW_DARKEST;
    private static readonly Color text_color = EngineBranding.NEW_TEXT;
    private const float corner_radius = 20f;

    public bool IsFocused { get; private set; }

    public readonly State<bool> IsPassword = new State<bool>(defaultValue: false);
    public State<bool> Disabled { get; } = new State<bool>(false);

    public int MaxLength
    {
        get;
        set
        {
            field = value;
            if (IsLoaded) textbox.MaxLength = value;
        }
    }

    public Func<string, bool>? Filter { get; init; }

    public EventDispatcher<string> OnCommit => textbox.OnCommit;
    public State<string> Text => textbox.Text;
    public State<Color> SelectionColor => textbox.SelectionColor;
    public bool HasSelection => textbox.HasSelection;
    public string SelectedText => textbox.SelectedText;

    public Drawable2D OwningDrawable => this;

    private Box2D background = null!;
    private BarebonesTextbox textbox = null!;
    private HoverOverlay2D hoverOverlay = null!;

    protected override void OnLoading()
    {
        Children =
        [
            background = new Box2D
            {
                RelativeSizeAxes = Axes.Both,
                Color = background_color,
                BorderColor = border_inactive_color,
                BorderThickness = 2,
                CornerRadius = corner_radius,
            },

            hoverOverlay = new HoverOverlay2D
            {
                CornerRadius = corner_radius,
                Strength = 0.1f,
            },

            new Container2D
            {
                RelativeSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Margin = new Vector4(12),
                Children =
                [
                    textbox = new BarebonesTextbox
                    {
                        RelativeSizeAxes = Axes.Both,
                        TextColor = text_color,
                        MaxLength = MaxLength,
                        Filter = Filter,
                        IsPassword = IsPassword.Value,
                        Caret = () => new BarebonesTextboxCaret
                        {
                            RelativeSizeAxes = Axes.Y,
                            Size = new Vector2(1, 0),
                        },
                    },
                ],
            },
            new DisableOverlay2D
            {
                Active = { Ref = Disabled },
                RelativeSizeAxes = Axes.Both,
                CornerRadius = corner_radius,
            },
        ];

        base.OnLoading();
    }

    protected override void LoadComplete()
    {
        IsPassword.OnChange(e => textbox.IsPassword = e.NewValue);
        base.LoadComplete();
    }

    private void updateBorderColor()
    {
        background.FadeBorderColorTo(IsFocused ? border_active_color : border_inactive_color, 150, Easing.OutCubic);
    }

    protected internal override bool OnKeyDown(KeyboardInputEvent e)
    {
        return Disabled.Value || base.OnKeyDown(e);
    }

    protected internal override bool OnMouseDown(ICursorInputEvent e)
    {
        if (Disabled.Value) return true;
        InputHandler.FocusedDrawable = this;
        return true;
    }

    protected internal override bool OnHover(IPositionalInputEvent e)
    {
        hoverOverlay.In();
        return true;
    }

    protected internal override void OnHoverLost(IPositionalInputEvent e)
    {
        hoverOverlay.Out();
    }

    public void OnFocusGained()
    {
        IsFocused = true;
        textbox.OnFocusGained();
        updateBorderColor();
    }

    public void OnFocusLost()
    {
        IsFocused = false;
        textbox.OnFocusLost();
        updateBorderColor();
    }

    public void OnTextTyped(string text)
    {
        if (Disabled.Value) return;
        textbox.OnTextTyped(text);
    }

    protected override void Dispose(bool isDisposing)
    {
        IsPassword.Dispose();
        Disabled.Dispose();
        base.Dispose(isDisposing);
    }
}
