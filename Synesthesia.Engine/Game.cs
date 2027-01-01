// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Audio;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Textures;
using Synesthesia.Engine.Graphics.Three;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Platform;
using Synesthesia.Engine.Platform.Host;
using Synesthesia.Engine.Resources;
using Synesthesia.Engine.Resources.Stores;
using Synesthesia.Engine.Threading.Threads;
using Synesthesia.Engine.Util;
using Synesthesia.Engine.Util.Future;
using Synesthesia.Localization;
using Synesthesia.Resources;
using Synesthesia.Utils;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine;

public class Game
{
    public IWindowHost WindowHost { get; }

    public InputHandler InputHandler { get; }
    public AudioManager AudioManager { get; }
    public LocalizationManager LocalizationManager { get; } = new LocalizationManager();

    public InputThread InputThread { get; }
    public UpdateThread UpdateThread { get; }
    public AudioThread AudioThread { get; }
    public RenderThread RenderThread => renderThread ?? throw new InvalidOperationException("Render Thread is still not initialized");

    private RenderThread? renderThread;

    private bool initialized;

    public AudioBus MasterAudioBus = null!;
    public AudioMixer MasterAudioMixer = null!;

    public static readonly EventDispatcher<Type[]> ON_HOT_RELOAD = new EventDispatcher<Type[]>();
    public readonly EventDispatcher<Game> OnInitialized = new EventDispatcher<Game>();

    public readonly Loader Loader = new Loader();

    /// <summary>
    /// Resource store which contains Textures. Is <see cref="CachedResourceStore{Texture}"/>, <see cref="AsyncResourceStore{Texture}"/>, and <see cref="DeferredResourceStore{Texture}"/>.
    /// </summary>
    /// <remarks>
    /// The deferred store is unlocked after the <see cref="RenderThread"/> is fully loaded.
    /// </remarks>
    /// <exception cref="FileNotFoundException">File was not found</exception>
    /// <exception cref="InvalidOperationException">Deferred store is not ready yet</exception>
    /// <example>
    /// <code>
    /// [Singleton]
    /// private IResourceStore&lt;Texture&gt; textureResourceStore = null!;
    /// <br></br>
    /// protected override void OnLoading() {
    ///     textureResourceStore.Get("Synesthesia.Resources.Textures.dull_blade.png")
    /// }
    ///
    /// </code>
    /// </example>
    public readonly IResourceStore<Texture> TextureResourceStore;

    public readonly IResourceStore<Shader> ShaderResourceStore;

    /// <summary>
    /// Resource store which contains Fonts. Is <see cref="CachedResourceStore{Font}"/>, <see cref="AsyncResourceStore{Font}"/>, and <see cref="DeferredResourceStore{Font}"/>.
    /// </summary>
    /// <remarks>
    /// The deferred store is unlocked after the <see cref="RenderThread"/> is fully loaded.
    /// </remarks>
    /// <exception cref="FileNotFoundException">File was not found</exception>
    /// <exception cref="InvalidOperationException">Deferred store is not ready yet</exception>
    /// <example>
    /// <code>
    /// [Singleton]
    /// private IResourceStore&lt;Font&gt; fontResourceStore = null!;
    /// <br></br>
    /// protected override void OnLoading() {
    ///     fontResourceStore.Get("Synesthesia.Resources.Font.Quicksand-regular.ttf")
    /// }
    ///
    /// </code>
    /// </example>
    public readonly IResourceStore<Font> FontResourceStore;

    public readonly IResourceStore<TextureAtlas> TextureAtlasResourceStore;

    public readonly IResourceStore<Mesh> MeshResourceStore;
    public readonly IResourceStore<AudioBuffer> AudioBufferResourceStore;
    public readonly IResourceStore<Locale> LocaleResourceStore;

    public bool IsDebug { get; private set; }

    private readonly InternalGameContainer2D internalGameContainer2D = new InternalGameContainer2D();

    /// <summary>
    /// This is the main 2d scene where you add your drawables.
    /// While <see cref="DrawableScene2D.AddChild"/> exists, please do so by overriding the children field directly
    /// </summary>
    /// <code>
    /// DrawableScene2d.Children =
    /// [
    ///     new Text2d
    ///     {
    ///         Text = "Hello World!"
    ///     }
    /// ];
    /// </code>
    public DrawableScene2D DrawableScene2D => internalGameContainer2D.DrawableScene2D;

    public DrawableScene3D DrawableScene3D { get; } = new DrawableScene3D();

    /// <summary>
    /// Primary game class
    /// </summary>
    /// <param name="gameWindowHost">Window Host that the game uses to create window and handle os events</param>
    /// <param name="meshResourceStoreInitializer"></param>
    /// <param name="textureAtlasResourceStoreInitializer"></param>
    /// <param name="fontResourceStoreInitializer"></param>
    /// <param name="textureResourceStoreInitializer"></param>
    /// <param name="localeBufferResourceStoreInitializer"></param>
    /// <param name="localePaths"></param>
    /// <param name="windowName"></param>
    /// <param name="shaderResourceStoreInitializer"></param>
    /// <param name="audioBufferResourceStoreInitializer"></param>
    public Game(
        IWindowHost gameWindowHost,
        Action<FallbackStoreBuilder<Texture>>? textureResourceStoreInitializer,
        Action<FallbackStoreBuilder<Mesh>>? meshResourceStoreInitializer,
        Action<FallbackStoreBuilder<TextureAtlas>>? textureAtlasResourceStoreInitializer,
        Action<FallbackStoreBuilder<Font>>? fontResourceStoreInitializer,
        Action<FallbackStoreBuilder<Shader>>? shaderResourceStoreInitializer,
        Action<FallbackStoreBuilder<AudioBuffer>>? audioBufferResourceStoreInitializer,
        Action<FallbackStoreBuilder<Locale>>? localeBufferResourceStoreInitializer,
        Dictionary<string, string> localePaths,
        string windowName
    )
    {
#if DEBUG
        IsDebug = true;
#endif

        FontResourceStore = new ResourceStoreBuilder<Font>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, Font>>(StringComparer.Ordinal)
            {
                { "ttf", ResourceLoaders.LoadFont },
                { ResourceLoaders.FONT_ATLAS_FILE_EXT, ResourceLoaders.LoadFontFromAtlas },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Fonts/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                fontResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .MakeAsync()
            .MakeDeferred()
            .Build();

        MeshResourceStore = new ResourceStoreBuilder<Mesh>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, Mesh>>(StringComparer.Ordinal)
            {
                { "obj", ResourceLoaders.LoadMesh },
                { "tobj", ResourceLoaders.LoadMesh },
            })
            .AddFallback(fallback =>
            {
                fallback.AddBuiltIn(builder =>
                {
                    builder.AddGraphicsDeferred("default_cube", _ => Cube3D.CreateSharedMesh());
                });
                fallback.AddFileSystemStore("Assets/Meshes/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                meshResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .MakeAsync()
            .MakeDeferred()
            .Build();

        TextureResourceStore = new ResourceStoreBuilder<Texture>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, Texture>>(StringComparer.Ordinal)
            {
                { "png", (stream, name) => ResourceLoaders.LoadTexture(stream, name) },
                { "bmp", (stream, name) => ResourceLoaders.LoadTexture(stream, name) },
                { "jpg", (stream, name) => ResourceLoaders.LoadTexture(stream, name) },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Textures/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                textureResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .MakeAsync()
            .MakeDeferred()
            .Build();

        TextureAtlasResourceStore = new ResourceStoreBuilder<TextureAtlas>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, TextureAtlas>>(StringComparer.Ordinal)
            {
                { ResourceLoaders.TEXTURE_ATLAS_FILE_EXT, (stream, _) => ResourceLoaders.LoadFromTextureAtlasFile(stream) },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Atlases/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                textureAtlasResourceStoreInitializer?.Invoke(fallback);
            })
            .Build();

        ShaderResourceStore = new ResourceStoreBuilder<Shader>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, Shader>>(StringComparer.Ordinal)
            {
                { "glsl", ResourceLoaders.LoadShader },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Shaders/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                shaderResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .MakeDeferred()
            .Build();

        AudioBufferResourceStore = new ResourceStoreBuilder<AudioBuffer>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, AudioBuffer>>(StringComparer.Ordinal)
            {
                { "mp3", ResourceLoaders.LoadAudio },
                { "wav", ResourceLoaders.LoadAudio },
                { "ogg", ResourceLoaders.LoadAudio },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Audio/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                audioBufferResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .MakeDeferred()
            .Build();

        LocaleResourceStore = new ResourceStoreBuilder<Locale>()
            .AddLoaders(new Dictionary<string, Func<Stream, string, Locale>>(StringComparer.Ordinal)
            {
                { "synx", ResourceLoaders.LoadLocale },
            })
            .AddFallback(fallback =>
            {
                fallback.AddFileSystemStore("Assets/Localization/");
                fallback.AddAssemblyStream(AssemblyInfo.ResourceAssembly);
                localeBufferResourceStoreInitializer?.Invoke(fallback);
            })
            .MakeCached()
            .Build();

        WindowHost = gameWindowHost;
        InputHandler = new InputHandler(this);
        InputThread = new InputThread();
        UpdateThread = new UpdateThread();
        AudioThread = new AudioThread();

        DependencyContainer.AddSingleton(this);
        DependencyContainer.AddSingleton(FontResourceStore);
        DependencyContainer.AddSingleton(TextureResourceStore);
        DependencyContainer.AddSingleton(AudioBufferResourceStore);
        DependencyContainer.AddSingleton(MeshResourceStore);
        DependencyContainer.AddSingleton(ShaderResourceStore);
        DependencyContainer.AddSingleton(InputHandler);
        DependencyContainer.AddSingleton(InputThread);
        DependencyContainer.AddSingleton(AudioThread);
        DependencyContainer.AddSingleton(UpdateThread);
        DependencyContainer.AddSingleton(WindowHost);
        DependencyContainer.AddSingleton(WindowHost.Clipboard);
        DependencyContainer.AddSingleton(LocalizationManager);

        AudioManager = new AudioManager();
        DependencyContainer.AddSingleton(AudioManager);

        AudioManager.Schedule(() =>
        {
            MasterAudioBus = AudioManager.CreateBus("Master");
            MasterAudioMixer = MasterAudioBus.CreateMixer("master");

            // Do not blow up ears
            MasterAudioBus.Volume = 0.2f;
        });

        WindowHost.Title = windowName;

        LocalizationManager.AddLocale("cs", LocaleResourceStore.Get("Synesthesia.Resources.Localization.cs.synx"));
        foreach (var (name, locale) in localePaths)
        {
            LocalizationManager.AddLocale(name, LocaleResourceStore.Get(locale));
        }

        //Note: RenderThread is registered as a dependency after initialization of IWindowHost
    }

    public void Run()
    {
        try
        {
            if (initialized) throw new InvalidOperationException("Game is already initialized");

            WindowHost.Initialize();
            renderThread = new RenderThread(WindowHost.GraphicsDevice);

            DependencyContainer.AddSingleton(renderThread.GraphicsDevice);
            DependencyContainer.AddSingleton(renderThread.GraphicsDevice.Renderer2D);
            DependencyContainer.AddSingleton(renderThread.GraphicsDevice.Renderer3D);
            DependencyContainer.AddSingleton(renderThread);

            WindowHost.Surface.ReleaseOwnership();

            RenderThread.ActiveUpdateRate.Value = Defaults.RENDER_THREAD_HZ;
            UpdateThread.ActiveUpdateRate.Value = Defaults.UPDATE_THREAD_HZ;
            AudioThread.ActiveUpdateRate.Value = Defaults.AUDIO_THREAD_HZ;
            InputThread.ActiveUpdateRate.Value = Defaults.INPUT_THREAD_HZ;

            renderThread.Start();
            InputThread.Start();
            UpdateThread.Start();
            AudioThread.Start();

            WindowHost.ExitRequested.Subscribe(_ =>
            {
                initialized = false;
                RenderThread.Dispose();
                InputHandler.Dispose();
            });

            WindowHost.WindowActive.OnChange(e => InputHandler.FocusedDrawable?.OnWindowActiveChange(e.NewValue));

            CompletableFuture.All(RenderThread.LoadFuture, UpdateThread.LoadFuture, AudioThread.LoadFuture, InputThread.LoadFuture).Then(_ =>
            {
                initialized = true;
                Loader.Run();
                OnInitialized.Dispatch(this);
            });

            if (RuntimeInfo.IsDesktop)
                HotReloadCallbackReceiver.CompilationFinished += hotReload;

            WindowHost.RunWindow();
        }
        catch (Exception ex)
        {
            Logger.Exception(ex, Logger.Platform);
        }
    }

    public InternalGameContainer2D GetInternalGameContainer() => internalGameContainer2D;

    public void Exit() => Environment.Exit(0);

    private void hotReload(Type[] types)
    {
        ON_HOT_RELOAD.Dispatch(types);
    }
}
