// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Drawing;
using System.Numerics;
using Silk.NET.OpenGL;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Textures;
using Synesthesia.Engine.Platform.Render;
using Synesthesia.Engine.Shaders;
using Synesthesia.Engine.Threading.Threads;

namespace Synesthesia.Engine.Graphics.Two.Container;

public class BufferedContainer : Container2D
{
    [Injected]
    private GraphicsDevice graphicsDevice = null!;

    [Injected]
    private Renderer2D renderer2D = null!;

    [Injected]
    private RenderThread renderThread = null!;

    public Shader? Effect { get; set; }
    public Action<Shader, int>? SetUniforms { get; set; }

    public int Passes { get; set; } = 1;

    public TextureWrapping TextureWrapping
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            samplerDirty = true;
            Invalidate(Invalidation.DrawNode);
        }
    } = TextureWrapping.Repeat;

    public TextureFilterMode TextureFilterMode
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            samplerDirty = true;
            Invalidate(Invalidation.DrawNode);
        }
    } = TextureFilterMode.Linear;

    private Framebuffer? buffer;
    private Framebuffer? pingPongBuffer;
    private bool samplerDirty;

    protected override void OnDraw2d()
    {
        var bounds = DrawMatrix.GetScreenBounds(Size);
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        // we snap to whole pixels so sub pixel changes don't reallocate the buffers
        var min = new Vector2(MathF.Floor(bounds.Left), MathF.Floor(bounds.Top));
        var size = new Vector2(MathF.Ceiling(bounds.Right), MathF.Ceiling(bounds.Bottom)) - min;

        renderer2D.FlushVertexBatch();
        graphicsDevice.BindTexture(null);

        ensureBuffer(ref buffer, size);
        if (Passes > 1) ensureBuffer(ref pingPongBuffer, size);

        if (samplerDirty)
        {
            applySampler(buffer!.Value);
            if (pingPongBuffer is { } other) applySampler(other);
            samplerDirty = false;
        }

        var area = new RectangleF(min.X, min.Y, size.X, size.Y);

        renderer2D.PushTarget(buffer!.Value, area);
        base.OnDraw2d();
        graphicsDevice.FlushAllVertexBuffers();
        graphicsDevice.ResolveFramebuffer(buffer.Value);
        graphicsDevice.BindTexture(null);

        var source = buffer.Value;

        if (Passes > 1)
        {
            var target = pingPongBuffer!.Value;
            graphicsDevice.BeginBlendMode(BlendMode.None);

            for (var pass = 0; pass < Passes - 1; pass++)
            {
                renderer2D.SwitchTarget(target);
                renderer2D.ClearCurrentTarget(); // in the case of shader discaring some pixels, we should clear
                DrawPass(source, min, size, pass);
                graphicsDevice.ResolveFramebuffer(target);

                (source, target) = (target, source);
            }

            graphicsDevice.EndBlendMode();
        }

        renderer2D.PopTarget();

        graphicsDevice.BeginBlendMode(BlendMode.BlendPremultiplied);
        DrawPass(source, min, size, Passes - 1);
        graphicsDevice.EndBlendMode();

        graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
        graphicsDevice.UnbindShader();
    }

    protected virtual void DrawPass(Framebuffer source, Vector2 min, Vector2 size, int pass)
    {
        graphicsDevice.BindShader(Effect ?? BuiltInShaders.BufferedShader2D);
        SetUniforms?.Invoke(graphicsDevice.CurrentShader, pass);
        graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, source.ColorTexture);

        renderer2D.DrawQuad(
            drawMatrix: new DrawMatrix { Matrix = Matrix4x4.Identity },
            position: min, size: size,
            packedColor: Color.WhitePacked, alpha: 1f, // children already have alpha applied, applying it here again would make it 2x the effect
            borderThickness: 0, borderHasSingleColor: true,
            borderColor: CachedBorderColor, cornerRadius: 0,
            textureCoord: new RectangleF(0, 1, 1, -1)
        );

        renderer2D.FlushVertexBatch();
    }

    private void ensureBuffer(ref Framebuffer? framebuffer, Vector2 size)
    {
        if (framebuffer is { } existing)
        {
            if (existing.Size == size) return;
            graphicsDevice.DeleteFrameBuffer(existing);
        }

        framebuffer = graphicsDevice.CreateFramebuffer(size);
        applySampler(framebuffer.Value);
    }

    private void applySampler(Framebuffer framebuffer)
    {
        var gl = graphicsDevice.OpenGL;

        var (glMin, glMag) = TextureFilterMode switch
        {
            TextureFilterMode.Nearest => ((int)TextureMinFilter.Nearest, (int)TextureMagFilter.Nearest),
            _ => ((int)TextureMinFilter.Linear, (int)TextureMagFilter.Linear),
        };

        var wrapMode = TextureWrapping switch
        {
            TextureWrapping.Repeat => TextureWrapMode.Repeat,
            TextureWrapping.ClampToBorder => TextureWrapMode.ClampToBorder,
            TextureWrapping.ClampToEdge => TextureWrapMode.ClampToEdge,
            TextureWrapping.MirroredRepeat => TextureWrapMode.MirroredRepeat,
            _ => throw new InvalidOperationException(),
        };

        gl.BindTexture(TextureTarget.Texture2D, framebuffer.ColorTexture);
        gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, glMin);
        gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, glMag);
        gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)wrapMode);
        gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)wrapMode);
        gl.BindTexture(TextureTarget.Texture2D, 0);
    }

    protected override void Dispose(bool isDisposing)
    {
        renderThread.Schedule(() =>
        {
            if (buffer is { } old) graphicsDevice.DeleteFrameBuffer(old);
            if (pingPongBuffer is { } oldPingPong) graphicsDevice.DeleteFrameBuffer(oldPingPong);

            buffer = null;
            pingPongBuffer = null;
        });

        base.Dispose(isDisposing);
    }
}
