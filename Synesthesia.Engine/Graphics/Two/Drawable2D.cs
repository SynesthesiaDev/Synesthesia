// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Animations;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Input.ActionBindings;
using Synesthesia.Engine.Input.Events;
using Synesthesia.Engine.Platform.Render;
using Synesthesia.Engine.Timing;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.Statistics;
using Synesthesia.Utils.Extensions;
using System.Runtime.InteropServices;

namespace Synesthesia.Engine.Graphics.Two;

public abstract class Drawable2D : Drawable
{
    private Invalidation invalidatedFlags = Invalidation.All;

    [Injected]
    private GraphicsDevice graphicsDevice = null!;

    public float X
    {
        get;
        set
        {
            if (Precision.IsSame(field, value)) return;
            field = value;
            Invalidate(Invalidation.Geometry);
        }
    } = 0;

    public float Y
    {
        get;
        set
        {
            if (Precision.IsSame(field, value)) return;
            field = value;
            Invalidate(Invalidation.Geometry);
        }
    } = 0;

    public float Width
    {
        get;
        set
        {
            if (Precision.IsSame(field, value)) return;
            field = value;
            Invalidate(Invalidation.Geometry | Invalidation.Layout | Invalidation.Size);
            Parent?.Invalidate(Invalidation.Layout);
            invalidateChildrenIfComposite(Invalidation.Size | Invalidation.Geometry);
        }
    } = 0f;

    public bool Visible
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            OnVisibilityChange(value);

            Invalidate(Invalidation.Size | Invalidation.Layout | Invalidation.Size);
        }
    } = true;

    public float Height
    {
        get;
        set
        {
            if (Precision.IsSame(field, value)) return;
            field = value;
            Invalidate(Invalidation.Geometry | Invalidation.Layout | Invalidation.Size);
            Parent?.Invalidate(Invalidation.Layout);
            invalidateChildrenIfComposite(Invalidation.Size | Invalidation.Geometry);
        }
    } = 0f;

    public Vector2 Size
    {
        get => new Vector2(Width, Height);
        set
        {
            Width = value.X;
            Height = value.Y;
        }
    }

    public Vector2 Position
    {
        get => new Vector2(X, Y);
        set
        {
            X = value.X;
            Y = value.Y;
        }
    }

    public float Rotation
    {
        get;
        set
        {
            if (Precision.IsSame(value, field)) return;
            if (!float.IsFinite(value)) throw new ArgumentException($@"{nameof(Rotation)} must be finite, but is {value}.", nameof(value));
            field = value;
            Invalidate(Invalidation.Geometry);
        }
    } = 0f;

    public Vector4 Margin
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Geometry | Invalidation.Size);
        }
    } = Vector4.Zero;

    public Anchor Origin
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Layout | Invalidation.Size);
        }
    } = Anchor.TopLeft;

    public Anchor Anchor
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Layout | Invalidation.Size);
        }
    } = Anchor.TopLeft;


    public Axes RelativeSizeAxes
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Size | Invalidation.Layout);
        }
    } = Axes.None;


    public Axes FillRemainingAxes
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Size | Invalidation.Layout);
        }
    } = Axes.None;

    public Axes AutoSizeAxes
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Size | Invalidation.Layout);
        }
    } = Axes.None;

    public Vector2 Scale
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.Geometry | Invalidation.Size);
        }
    } = Vector2.One;

    public CompositeDrawable2D? Parent
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            if (RelativeSizeAxes != Axes.None || FillRemainingAxes != Axes.None)
                Invalidate(Invalidation.Layout | Invalidation.Size);
            markGeometryDirty();
        }
    } = null;

    public Gradient BorderColor
    {
        get;
        set
        {
            if (field.Equals(value)) return;

            field = value;
            Invalidate(Invalidation.DrawNode);
        }
    } = Gradient.Black;

    public int BorderThickness
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Invalidate(Invalidation.DrawNode);
        }
    } = 0;

    protected Matrix4x4 CachedBorderColor;

    public bool IsHovered { get; set; } = false;

    public bool IsMouseDown { get; set; } = false;

    public bool IsLoaded => LoadState >= DrawableLoadState.Loaded;

    public bool ShouldBeDrawn => Visible && IsLoaded && Alpha > 0;

    protected virtual bool AcceptsInput { get; } = true;

    public bool CanHandleInput => IsLoaded && AcceptsInput;

    public Vector2 InheritedScale
    {
        get
        {
            refreshGeometry();
            return cachedScale;
        }
    }

    public Vector2 ScreenSpacePosition
    {
        get
        {
            refreshGeometry();
            return cachedPosition;
        }
    }

    protected float InheritedAlpha => Alpha * (Parent?.InheritedAlpha ?? 1f);

    public Vector2 ToLocalSpace(Vector2 screenSpacePoint)
    {
        if (Parent == null) return screenSpacePoint - Position;

        var pointInParentSpace = Parent.ToLocalSpace(screenSpacePoint);

        // offset applied in matrix4
        var anchorOffset = GetAnchorOffset(Parent.Size, Anchor);
        var originOffset = GetAnchorOffset(Size, Origin);

        var localPoint = (pointInParentSpace - (anchorOffset + Position + new Vector2(Margin.X, Margin.Y))) + originOffset;

        return localPoint / Scale;
    }

    private bool geometryDirty;
    private Vector2 cachedScale;
    private Vector2 cachedPosition;

    private void refreshGeometry()
    {
        if (!geometryDirty) return;

        var parentScale = Parent?.InheritedScale ?? Vector2.One;
        cachedScale = parentScale * Scale;

        var anchorPos = Parent == null
            ? Vector2.Zero
            : Parent.ScreenSpacePosition + GetAnchorOffset(Parent.Size, Anchor) * parentScale;

        var posOffset = (Position + getMarginOffset()) * parentScale;
        var originOffset = GetAnchorOffset(Size, Origin) * cachedScale;

        cachedPosition = anchorPos + posOffset + getMarginOffset() - originOffset;
        geometryDirty = false;
    }

    private void markGeometryDirty()
    {
        if (geometryDirty) return; // everything below is already dirty
        geometryDirty = true;

        if (this is not CompositeDrawable2D composite) return;

        foreach (ref Drawable2D child in CollectionsMarshal.AsSpan(composite.InternalChildren))
            child.markGeometryDirty();
    }

    public void Invalidate(Invalidation flags)
    {
        if (flags.HasEitherFlag(Invalidation.Geometry, Invalidation.Layout, Invalidation.Size))
        {
            markGeometryDirty();
        }
        if ((invalidatedFlags & flags) == flags) return;

        invalidatedFlags |= flags;
        DrawStatistics.Increment(DrawStatistics.Type.Invalidations);

        if ((flags & Invalidation.Geometry) != Invalidation.None)
        {
            if (this is CompositeDrawable2D composite)
            {
                for (int i = 0; i < composite.InternalChildren.Count; i++)
                    composite.InternalChildren[i].Invalidate(Invalidation.Geometry);
            }
        }

        if ((flags & Invalidation.Size) != Invalidation.None)
        {
            Parent?.Invalidate(Invalidation.Size);
        }
    }

    protected virtual void OnVisibilityChange(bool newVisibility)
    {

    }

    protected void UpdateLayout()
    {
        if (invalidatedFlags == Invalidation.None) return;

        var dirty = invalidatedFlags;
        invalidatedFlags = Invalidation.None;

        OnLayout(dirty);
    }

    protected internal override void OnUpdate(FrameInfo frameInfo)
    {
        UpdateLayout();
        if (Animator.IsValueCreated)
        {
            Animator.Value.Update(frameInfo);
        }
    }

    protected virtual void OnLayout(Invalidation dirty)
    {
        if (dirty.HasFlagFast(Invalidation.Size))
        {
            UpdateRelativeSize();
        }

        if (dirty.HasFlagFast(Invalidation.DrawNode))
        {
            CachedBorderColor = BorderColor.ToMatrix4();
        }
    }

    protected virtual void OnActivate(bool visible)
    {
    }

    protected virtual void UpdateRelativeSize()
    {
        if (Parent == null) return;

        var targetWidth = RelativeSizeAxes.HasFlagFast(Axes.X)
            ? Parent.Size.X - Margin.X - Margin.Z
            : Width;

        var targetHeight = RelativeSizeAxes.HasFlagFast(Axes.Y)
            ? Parent.Size.Y - Margin.Y - Margin.W
            : Height;

        // Use size setter only if values actually changed to
        // avoid unnecessary child invalidations
        if (!Precision.IsSame(targetWidth, Width) || !Precision.IsSame(targetHeight, Height))
        {
            Size = new Vector2(targetWidth, targetHeight);
        }
    }

    protected abstract void OnDraw2d();

    protected override void InternalLoadComplete()
    {
        Invalidate(Invalidation.All);
        UpdateLayout();
    }

    protected internal override void OnDraw()
    {
        if (!Visible || InheritedAlpha <= 0.001f || !IsLoaded) return;

        updateDrawMatrix();

        var blending = BlendMode != BlendMode.Alpha;
        if (blending) graphicsDevice.BeginBlendMode(BlendMode);
        OnDraw2d();
        if (blending) graphicsDevice.EndBlendMode();
    }

    private void updateDrawMatrix()
    {
        DrawMatrix.Reset();

        if (Parent != null)
        {
            DrawMatrix.Matrix = Parent.DrawMatrix.Matrix;
            DrawMatrix.InverseMatrix = Parent.DrawMatrix.InverseMatrix;
        }

        var anchorPos = Parent != null ? GetAnchorOffset(Parent.Size, Anchor) : Vector2.Zero;
        DrawMatrix.Translate(anchorPos.X + Position.X + Margin.X, anchorPos.Y + Position.Y + Margin.Y, 0);

        DrawMatrix.Scale(Scale.X, Scale.Y, 1f);
        if (Rotation != 0) DrawMatrix.Rotate(Rotation, 0, 0, 1);

        var originOffset = GetAnchorOffset(Size, Origin);
        DrawMatrix.Translate(-originOffset.X - Margin.X, -originOffset.Y - Margin.Y, 0);
    }

    public Vector2 GetScreenSpaceCenter()
    {
        var screenPos = ScreenSpacePosition;
        var scaledSize = Size * InheritedScale;
        return screenPos + scaledSize / 2f;
    }

    public Vector2 ScreenSpaceOrigin => ScreenSpacePosition + GetAnchorOffset(Size, Origin) * InheritedScale;


    public static Vector2 GetAnchorOffset(Vector2 size, Anchor anchor)
    {
        return anchor switch
        {
            Anchor.TopLeft => new Vector2(0, 0),
            Anchor.TopCentre => new Vector2(size.X / 2f, 0),
            Anchor.TopRight => new Vector2(size.X, 0),

            Anchor.CentreLeft => new Vector2(0, size.Y / 2f),
            Anchor.Centre => new Vector2(size.X / 2f, size.Y / 2f),
            Anchor.CentreRight => new Vector2(size.X, size.Y / 2f),

            Anchor.BottomLeft => new Vector2(0, size.Y),
            Anchor.BottomCentre => new Vector2(size.X / 2f, size.Y),
            Anchor.BottomRight => new Vector2(size.X, size.Y),

            _ => Vector2.Zero,
        };
    }

    private Vector2 getMarginOffset()
    {
        var x = Anchor.HasFlagFast(Anchor.Left) ? Margin.X : (Anchor.HasFlagFast(Anchor.Right) ? -Margin.Z : 0);
        var y = Anchor.HasFlagFast(Anchor.Top) ? Margin.Y : (Anchor.HasFlagFast(Anchor.Bottom) ? -Margin.W : 0);

        if (Anchor is Anchor.Centre or Anchor.TopCentre or Anchor.BottomCentre)
            x = (Margin.X - Margin.Z) / 2f;
        if (Anchor is Anchor.Centre or Anchor.CentreLeft or Anchor.CentreRight)
            y = (Margin.Y - Margin.W) / 2f;

        return new Vector2(x, y);
    }

    private void invalidateChildrenIfComposite(Invalidation invalidation)
    {
        if (this is CompositeDrawable2D composite) composite.InvalidateChildren(invalidation);
    }

    #region Input

    protected internal virtual bool OnHover(IPositionalInputEvent e)
    {
        return false;
    }

    protected internal virtual void OnHoverLost(IPositionalInputEvent e)
    {
    }

    protected internal virtual bool OnMouseDown(ICursorInputEvent e)
    {
        return false;
    }

    protected internal virtual void OnMouseUp(ICursorInputEvent e)
    {
    }

    protected internal virtual bool OnKeyDown(KeyboardInputEvent e)
    {
        return false;
    }

    protected internal virtual void OnKeyUp(KeyboardInputEvent e)
    {
    }

    protected internal virtual bool OnPlatformBindingDown(PlatformActionBinding e)
    {
        return false;
    }

    protected internal virtual void OnPlatformBindingUp(PlatformActionBinding e)
    {
    }


    protected internal virtual bool OnMouseWheel(float delta)
    {
        return false;
    }

    #endregion

    #region Transforms

    public Animation<T> TransformTo<T>(string field, T startValue, T endValue, long duration, Easing easing, Transform<T> transform, Action<T> onUpdate, Action? onComplete = null, long delay = 0L)
    {
        var animation = new Animation<T>
        {
            StartValue = startValue,
            EndValue = endValue,
            Duration = duration,
            Transform = transform,
            Easing = easing,
            OnUpdate = onUpdate,
            OnComplete = onComplete,
            Delay = delay,
        };
        Animator.Value.AddAnimation(field, animation);
        return animation;
    }

    public Animation<Vector2> MoveTo(Vector2 newPosition, long duration, Easing easing)
    {
        return TransformTo(nameof(Position), Position, newPosition, duration, easing, Transforms.VECTOR2, vec => { Position = vec; });
    }

    public Animation<float> MoveXTo(float newX, long duration, Easing easing)
    {
        return TransformTo(nameof(X), X, newX, duration, easing, Transforms.FLOAT, f => { X = f; });
    }

    public Animation<float> MoveYTo(float newY, long duration, Easing easing)
    {
        return TransformTo(nameof(Y), Y, newY, duration, easing, Transforms.FLOAT, f => { Y = f; });
    }

    public Animation<Vector2> ScaleTo(float newScale, long duration, Easing easing)
    {
        return ScaleTo(new Vector2(newScale), duration, easing);
    }

    public Animation<Vector2> ScaleFromTo(float oldScale, float newScale, long duration, Easing easing)
    {
        return ScaleFromTo(new Vector2(oldScale), new Vector2(newScale), duration, easing);
    }

    public Animation<float> ResizeWidthTo(float newWidth, long duration, Easing easing)
    {
        return TransformTo(nameof(Width), Width, newWidth, duration, easing, Transforms.FLOAT, a => Width = a);
    }

    public Animation<float> ResizeHeightTo(float newHeight, long duration, Easing easing)
    {
        return TransformTo(nameof(Height), Height, newHeight, duration, easing, Transforms.FLOAT, a => Height = a);
    }

    public Animation<Vector2> ScaleTo(Vector2 newScale, long duration, Easing easing)
    {
        return TransformTo(nameof(Scale), Scale, newScale, duration, easing, Transforms.VECTOR2, vec => { Scale = vec; });
    }

    public Animation<Vector2> ScaleFromTo(Vector2 oldScale, Vector2 newScale, long duration, Easing easing)
    {
        return TransformTo(nameof(Scale), oldScale, newScale, duration, easing, Transforms.VECTOR2, vec => { Scale = vec; });
    }

    public Animation<Vector2> ResizeTo(Vector2 newSize, long duration, Easing easing)
    {
        return TransformTo(nameof(Size), Size, newSize, duration, easing, Transforms.VECTOR2, vec => { Size = vec; });
    }

    public Animation<float> RotateTo(float newRotation, long duration, Easing easing)
    {
        return TransformTo(nameof(Rotation), Rotation, newRotation, duration, easing, Transforms.FLOAT, f => { Rotation = f; });
    }

    public Animation<float> FadeTo(float newAlpha, long duration, Easing easing)
    {
        return TransformTo(nameof(Alpha), Alpha, newAlpha, duration, easing, Transforms.FLOAT, a => Alpha = a);
    }

    public Animation<float> FadeFromTo(float startAlpha, float endAlpha, long duration, Easing easing)
    {
        return TransformTo(nameof(Alpha), startAlpha, endAlpha, duration, easing, Transforms.FLOAT, a => Alpha = a);
    }

    public Animation<Gradient> FadeBorderColorTo(Gradient newColor, long duration, Easing easing)
    {
        return TransformTo(nameof(BorderColor), BorderColor, newColor, duration, easing, Transforms.COMPLEX_COLOR, color => BorderColor = color);
    }

    #endregion

    public bool Contains(Vector2 screenSpacePoint)
    {
        if (!Visible) return false;

        var pos = ScreenSpacePosition;
        var scaledSize = Size * InheritedScale;

        return screenSpacePoint.X >= pos.X && screenSpacePoint.X <= pos.X + scaledSize.X &&
               screenSpacePoint.Y >= pos.Y && screenSpacePoint.Y <= pos.Y + scaledSize.Y;
    }

    public void ForkDispose()
    {
        Parent?.RemoveChild(this);
    }
}
