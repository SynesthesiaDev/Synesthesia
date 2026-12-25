// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.CompilerServices;
using SDL3;
using Silk.NET.OpenGL;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Materials;
using Synesthesia.Engine.Graphics.Textures;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Shaders;
using Synesthesia.Engine.Threading;
using Synesthesia.Engine.Util.Exceptions;
using Synesthesia.Engine.Util.Statistics;
using Synesthesia.Utils.Extensions;
using Framebuffer = Synesthesia.Engine.Graphics.Framebuffer;
using Shader = Synesthesia.Engine.Graphics.Shader;
using Texture = Synesthesia.Engine.Graphics.Textures.Texture;

namespace Synesthesia.Engine.Platform.Render;

public class GraphicsDevice
{
    public const ClearFlags DEFAULT_CLEAR_FLAGS = ClearFlags.ColorBuffer | ClearFlags.DepthBuffer | ClearFlags.StencilBuffer;

    private const string shader_uniform_texture = "u_texture";
    private const string shader_uniform_use_texture = "u_useTexture";

    public required OpenGLSurface Surface { get; init; }

    public int BackBufferWidth { get; private set; }
    public int BackBufferHeight { get; private set; }
    public ClearFlags ClearFlags = DEFAULT_CLEAR_FLAGS;
    private int stencilDepthStack;

    public Shader CurrentShader { get; private set; } = null!;

    public int TextureShaderLocation;
    public int UseTextureShaderLocation;

    public Renderer2D Renderer2D = null!;
    public Renderer3D Renderer3D = null!;

    public Texture? CurrentTexture { get; private set; }
    public TextureFilterMode CurrentTextureFilterMode { get; private set; } = TextureFilterMode.Linear;
    public TextureWrapping CurrentTextureWrapping { get; private set; } = TextureWrapping.Repeat;

    public static readonly ConcurrentQueue<Texture> TEXTURE_UPLOAD_QUEUE = new ConcurrentQueue<Texture>();

    private bool openGlInitialized;

    public void Initialize()
    {
        if (openGlInitialized) throw new InvalidOperationException("OpenGL is already initialized");
        var gl = GL.GetApi(name =>
        {
            var ptr = OpenGLSurface.GetProcAddress(name);
            return ptr;
        });

        OpenGL = gl ?? throw new InvalidOperationException("Silk.NET could not bind to OpenGL");

        BackBufferHeight = Surface.BackBufferHeight;
        BackBufferWidth = Surface.BackBufferWidth;

        openGlInitialized = true;
        Renderer2D = new Renderer2D(this);
        Renderer3D = new Renderer3D(this);

        PushViewport();
        OpenGL.Enable(EnableCap.Blend);
        applyBlendMode(BlendMode.Alpha);

        var version = OpenGL.GetStringS(GLEnum.Version);
        var shadingLanguageVersion = OpenGL.GetStringS(GLEnum.ShadingLanguageVersion);
        var vendor = OpenGL.GetStringS(GLEnum.Vendor);
        var renderer = OpenGL.GetStringS(GLEnum.Renderer);

        Logger.EmptyLine();
        Logger.Debug("OpenGL Initialized", Logger.Platform);
        Logger.Debug($"- Version:   {version}", Logger.Platform);
        Logger.Debug($"- Vendor:    {vendor}", Logger.Platform);
        Logger.Debug($"- Renderer   {renderer}", Logger.Platform);
        Logger.Debug($"- GLSL:      {shadingLanguageVersion}", Logger.Platform);
    }

    public GL OpenGL
    {
        get
        {
            EnsureInitialized();
            return field;
        }

        private set;
    } = null!;

    public DefaultMaterial DefaultMaterial = null!;

    public bool CanDraw => BackBufferWidth > 0 && BackBufferHeight > 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void EnsureInitialized()
    {
        if (!openGlInitialized) throw new InvalidOperationException("OpenGL is not initialized yet");
    }

    public void CompileDefaultShaders()
    {
        BuiltInShaders.Initialize(this);
        DefaultMaterial = DefaultMaterial.From("Default Material", Color.White);
        DefaultMaterial.CacheUniformLocations();

        BindShader(BuiltInShaders.DefaultShader2D);
    }

    public void FlushAllVertexBuffers()
    {
        if (CurrentShader.Kind == ShaderKind.Two)
            Renderer2D.FlushVertexBatch();
        else
            Renderer3D.FlushVertexBatch();
    }

    public void BindShader(Shader shader)
    {
        ThreadSafety.AssertRunningOnRenderThread();
        if (!shader.IsUploaded) shader.Upload(this);

        if (CurrentShader == shader) return;

        CurrentShader ??= shader;

        // Flush any pending vertices BEFORE swapping shaders
        if (openGlInitialized) FlushAllVertexBuffers();

        CurrentShader = shader;
        shader.Use();

        cacheShaderUniformLocations();

        if (CurrentShader.Kind == ShaderKind.Two)
            Renderer2D.UpdateShaderMatrix();
        else
            Renderer3D.UpdateShaderMatrix();

        if (CurrentTexture != null)
        {
            CurrentShader.SetInt(TextureShaderLocation, 0);
            CurrentShader.SetInt(UseTextureShaderLocation, 1);
        }
        else
        {
            CurrentShader.SetInt(UseTextureShaderLocation, 0);
        }
    }

    public void UnbindShader()
    {
        ThreadSafety.AssertRunningOnRenderThread();
        BindShader(BuiltInShaders.DefaultShader2D);

        Renderer2D.UpdateShaderMatrix();
    }

    private void cacheShaderUniformLocations()
    {
        TextureShaderLocation = CurrentShader.GetUniformLocation(shader_uniform_texture);
        UseTextureShaderLocation = CurrentShader.GetUniformLocation(shader_uniform_use_texture);


        if (CurrentShader.Kind == ShaderKind.Two)
            Renderer2D.CacheGlobalUniformLocations();
        else
            Renderer3D.CacheGlobalUniformLocations();
    }

    public void BindMaterial(Material? material)
    {
        material ??= DefaultMaterial;
        if (!material.UniformLocationsCached) material.CacheUniformLocations();
        material.Bind(this);
    }

    public void BindTexture(Texture? texture, TextureFilterMode mode = TextureFilterMode.Linear, TextureWrapping wrapping = TextureWrapping.Repeat)
    {
        ThreadSafety.AssertRunningOnRenderThread();

        bool sameTexture = CurrentTexture == texture;
        bool sameFilter = CurrentTextureFilterMode == mode;
        if (sameTexture && sameFilter) return;

        Renderer2D.FlushVertexBatch();

        CurrentTexture = texture;
        if (texture != null && texture.Bind(OpenGL))
        {
            if (!sameFilter || !sameTexture)
            {
                var (glMin, glMag) = mode switch
                {
                    TextureFilterMode.Nearest => ((int)TextureMinFilter.Nearest, (int)TextureMagFilter.Nearest),
                    TextureFilterMode.Trilinear => ((int)TextureMinFilter.LinearMipmapLinear, (int)TextureMagFilter.Linear),
                    _ => ((int)TextureMinFilter.Linear, (int)TextureMagFilter.Linear),
                };
                OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, glMin);
                OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, glMag);
            }


            if (CurrentTextureWrapping != wrapping)
            {
                var wrapMode = wrapping switch
                {
                    TextureWrapping.Repeat => TextureWrapMode.Repeat,
                    TextureWrapping.ClampToBorder => TextureWrapMode.ClampToBorder,
                    TextureWrapping.ClampToEdge => TextureWrapMode.ClampToEdge,
                    TextureWrapping.MirroredRepeat => TextureWrapMode.MirroredRepeat,
                    _ => throw new ArgumentOutOfRangeException(nameof(wrapping), wrapping, null),
                };

                OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)wrapMode);
                OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)wrapMode);
            }

            CurrentTextureFilterMode = mode;

            CurrentShader.SetInt(TextureShaderLocation, 0);
            CurrentShader.SetInt(UseTextureShaderLocation, 1);
        }
        else
        {
            OpenGL.BindTexture(TextureTarget.Texture2D, 0);
            CurrentShader.SetInt(UseTextureShaderLocation, 0);
            CurrentTextureFilterMode = mode;
        }
    }

    public void PushViewport()
    {
        EnsureInitialized();

        SDL.GetWindowSizeInPixels(Surface.WindowHandle, out int w, out int h);
        BackBufferWidth = w;
        BackBufferHeight = h;

        OpenGL.Viewport(0, 0, (uint)w, (uint)h);
    }

    public void BeginDrawing()
    {
        EnsureInitialized();

        DrawStatistics.Reset();
        stencilDepthStack = 0;
        ClearBufferMask mask = ClearBufferMask.None;

        if (ClearFlags.HasFlagFast(ClearFlags.ColorBuffer))
            mask |= ClearBufferMask.ColorBufferBit;
        if (ClearFlags.HasFlagFast(ClearFlags.DepthBuffer))
            mask |= ClearBufferMask.DepthBufferBit;
        if (ClearFlags.HasFlagFast(ClearFlags.StencilBuffer))
            mask |= ClearBufferMask.StencilBufferBit;

        if (mask != ClearBufferMask.None) OpenGL.Clear(mask);

        DrawStatistics.Set(DrawStatistics.Type.TextureUploadQueue, TEXTURE_UPLOAD_QUEUE.Count);

        while (!TEXTURE_UPLOAD_QUEUE.IsEmpty)
        {
            TEXTURE_UPLOAD_QUEUE.TryDequeue(out var texture);
            texture?.Upload(OpenGL);
        }
    }

    public void EndDrawing()
    {
        EnsureInitialized();
        DrawStatistics.TakeSnapshot();

        Surface.SwapBuffers();
        BindTexture(texture: null);
        ClearFlags = DEFAULT_CLEAR_FLAGS;
    }

    public void BeginStencil()
    {
        if (stencilDepthStack == 0)
        {
            OpenGL.Enable(GLEnum.StencilTest);
        }

        stencilDepthStack++;
    }

    public Framebuffer CreateFramebuffer(Vector2 size, PixelFormat format = PixelFormat.Rgba, int samples = 4)
    {
        var (width, height) = ((uint)size.X, (uint)size.Y);
        OpenGL.GetInteger(GLEnum.MaxSamples, out int maxSamples);
        var sampleCount = (uint)Math.Min(samples, maxSamples);

        var resolveFbo = OpenGL.GenFramebuffer();
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, resolveFbo);

        var colorTex = OpenGL.GenTexture();
        OpenGL.BindTexture(TextureTarget.Texture2D, colorTex);
        unsafe
        {
            OpenGL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8,
                width, height, 0, format, PixelType.UnsignedByte, pixels: null);
        }

        OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        OpenGL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        OpenGL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0,
            TextureTarget.Texture2D, colorTex, 0);

        if (OpenGL.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != GLEnum.FramebufferComplete)
            throw new OpenGLException("Resolve framebuffer incomplete");

        var fbo = OpenGL.GenFramebuffer();
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);

        var colorRbo = OpenGL.GenRenderbuffer();
        OpenGL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, colorRbo);
        OpenGL.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, sampleCount,
            InternalFormat.Rgba8, width, height);
        OpenGL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0,
            RenderbufferTarget.Renderbuffer, colorRbo);

        var depthStencil = OpenGL.GenRenderbuffer();
        OpenGL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, depthStencil);
        OpenGL.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, sampleCount,
            InternalFormat.Depth24Stencil8, width, height);
        OpenGL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthStencilAttachment,
            RenderbufferTarget.Renderbuffer, depthStencil);

        if (OpenGL.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != GLEnum.FramebufferComplete)
            throw new OpenGLException("Multisampled framebuffer incomplete");

        OpenGL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, 0);
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

        EngineStatistics.Increment(EngineStatistics.Type.FrameBuffers);
        return new Framebuffer(fbo, resolveFbo, colorTex, colorRbo, depthStencil, size, format);
    }

    public void BindFramebuffer(Framebuffer framebuffer)
    {
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, framebuffer.Fbo);
        OpenGL.Viewport(0, 0, (uint)framebuffer.Size.X, (uint)framebuffer.Size.Y);
    }

    public void ResolveFramebuffer(Framebuffer buffer)
    {
        var (w, h) = ((int)buffer.Size.X, (int)buffer.Size.Y);
        OpenGL.BindFramebuffer(FramebufferTarget.ReadFramebuffer, buffer.Fbo);
        OpenGL.BindFramebuffer(FramebufferTarget.DrawFramebuffer, buffer.ResolveFbo);
        OpenGL.BlitFramebuffer(0, 0, w, h, 0, 0, w, h,
            ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, buffer.Fbo);
    }

    public void UnbindFramebuffer()
    {
        OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        PushViewport();
    }

    public void DeleteFrameBuffer(Framebuffer buffer)
    {
        OpenGL.DeleteFramebuffer(buffer.Fbo);
        OpenGL.DeleteTexture(buffer.ColorTexture);
        OpenGL.DeleteRenderbuffer(buffer.DepthStencil);
        OpenGL.DeleteFramebuffer(buffer.ResolveFbo);
        OpenGL.DeleteRenderbuffer(buffer.ColorRbo);

        EngineStatistics.Decrement(EngineStatistics.Type.FrameBuffers);
    }

    public void BeginStencilMask()
    {
        OpenGL.Enable(EnableCap.Multisample);
        OpenGL.Enable(EnableCap.SampleAlphaToCoverage);
        OpenGL.ColorMask(red: false, green: false, blue: false, alpha: false);

        OpenGL.StencilFunc(StencilFunction.Equal, stencilDepthStack - 1, 0xFF);
        OpenGL.StencilOp(StencilOp.Keep, StencilOp.Keep, StencilOp.Incr);

        BindShader(BuiltInShaders.StencilShader2D);
    }

    public void EndStencilMask()
    {
        OpenGL.ColorMask(red: true, green: true, blue: true, alpha: true);
        OpenGL.Disable(EnableCap.SampleAlphaToCoverage);

        OpenGL.StencilFunc(StencilFunction.Equal, stencilDepthStack, 0xFF);
        OpenGL.StencilOp(StencilOp.Keep, StencilOp.Keep, StencilOp.Keep);

        UnbindShader();
    }

    public void EndStencil()
    {
        OpenGL.Disable(EnableCap.SampleAlphaToCoverage);
        stencilDepthStack--;

        if (stencilDepthStack == 0)
        {
            OpenGL.Disable(EnableCap.StencilTest);
        }
        else
        {
            OpenGL.StencilFunc(StencilFunction.Equal, stencilDepthStack, 0xFF);
            OpenGL.StencilOp(StencilOp.Keep, StencilOp.Keep, StencilOp.Keep);
        }

        OpenGL.ColorMask(red: true, green: true, blue: true, alpha: true);
        UnbindShader();
    }

    public void BeginStencilRestore()
    {
        OpenGL.Enable(EnableCap.Multisample);
        OpenGL.ColorMask(red: false, green: false, blue: false, alpha: false);
        OpenGL.Enable(EnableCap.SampleAlphaToCoverage);

        OpenGL.StencilFunc(StencilFunction.Equal, stencilDepthStack, 0xFF);
        OpenGL.StencilOp(StencilOp.Keep, StencilOp.Keep, StencilOp.Decr);

        BindShader(BuiltInShaders.StencilShader2D);
    }

    public int SuspendStencil()
    {
        var depth = stencilDepthStack;
        stencilDepthStack = 0;
        OpenGL.Disable(EnableCap.StencilTest);
        return depth;
    }

    public void ResumeStencil(int depth)
    {
        stencilDepthStack = depth;
        if (depth == 0) return;

        OpenGL.Enable(EnableCap.StencilTest);
        OpenGL.StencilFunc(StencilFunction.Equal, depth, 0xFF);
        OpenGL.StencilOp(StencilOp.Keep, StencilOp.Keep, StencilOp.Keep);
    }

    private readonly Stack<BlendMode> blendModeStack = new();
    public BlendMode CurrentBlendMode { get; private set; } = BlendMode.Alpha;

    public void BeginBlendMode(BlendMode blendMode)
    {
        blendModeStack.Push(CurrentBlendMode);

        if (blendMode == CurrentBlendMode) return;
        FlushAllVertexBuffers();
        applyBlendMode(blendMode);
    }

    public void EndBlendMode()
    {
        var previous = blendModeStack.Pop();
        if (previous == CurrentBlendMode) return;

        FlushAllVertexBuffers();
        applyBlendMode(previous);
    }


    private void applyBlendMode(BlendMode mode)
    {
        var gl = OpenGL;

        switch (mode)
        {
            case BlendMode.None:
                // dstRGBA = srcRGBA
                gl.BlendFuncSeparate(BlendingFactor.One, BlendingFactor.Zero,
                    BlendingFactor.One, BlendingFactor.Zero);
                break;

            case BlendMode.Alpha:
                // dstRGB = src*srcA + dst*(1-srcA), dstA = srcA + dstA*(1-srcA)
                gl.BlendFuncSeparate(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha,
                    BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha);
                break;

            case BlendMode.Additive:
                // dstRGB = src*srcA + dst, dstA = dstA
                gl.BlendFuncSeparate(BlendingFactor.SrcAlpha, BlendingFactor.One,
                    BlendingFactor.Zero, BlendingFactor.One);
                break;

            case BlendMode.Mod:
                // dstRGB = src*dst, dstA = dstA
                gl.BlendFuncSeparate(BlendingFactor.DstColor, BlendingFactor.Zero,
                    BlendingFactor.Zero, BlendingFactor.One);
                break;

            case BlendMode.Multiply:
                // dstRGB = src*dst + dst*(1-srcA), dstA = dstA
                gl.BlendFuncSeparate(BlendingFactor.DstColor, BlendingFactor.OneMinusSrcAlpha,
                    BlendingFactor.Zero, BlendingFactor.One);
                break;

            case BlendMode.BlendPremultiplied:
                // dstRGBA = src + dst*(1-srcA)
                gl.BlendFuncSeparate(BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha,
                    BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha);
                break;

            case BlendMode.AddPremultiplied:
                // dstRGB = src + dst, dstA = dstA
                gl.BlendFuncSeparate(BlendingFactor.One, BlendingFactor.One,
                    BlendingFactor.Zero, BlendingFactor.One);
                break;

            case BlendMode.Invalid:
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported blend mode");
        }

        CurrentBlendMode = mode;
    }
}
