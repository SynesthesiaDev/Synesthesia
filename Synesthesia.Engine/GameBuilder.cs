// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Reflection;
using Synesthesia.Engine.Audio;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Textures;
using Synesthesia.Engine.Graphics.Three;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Platform.Host;
using Synesthesia.Engine.Resources.Stores;
using Synesthesia.Localization;
using Synesthesia.Parsers.Model;

namespace Synesthesia.Engine;

public class GameBuilder
{
    private string windowName = $"{Assembly.GetCallingAssembly().GetName()}";
    private Action<FallbackStoreBuilder<Texture>>? textureResourceStoreInitializer;
    private Action<FallbackStoreBuilder<TextureAtlas>>? textureAtlasResourceStoreInitializer;
    private Action<FallbackStoreBuilder<Font>>? fontResourceStoreInitializer;
    private Action<FallbackStoreBuilder<Mesh>>? meshResourceStoreInitializer;
    private Action<FallbackStoreBuilder<AudioBuffer>>? audioResourceStoreInitializer;
    private Action<FallbackStoreBuilder<Shader>>? shaderResourceStoreInitializer;
    private Action<FallbackStoreBuilder<Locale>>? localeResourceStoreInitializer;
    private Dictionary<string, string> localePaths = [];
    private IWindowHost windowHost = new SDL3WindowHost();

    public GameBuilder AddTextureSources(Action<FallbackStoreBuilder<Texture>> action)
    {
        textureResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddShaderSources(Action<FallbackStoreBuilder<Shader>> action)
    {
        shaderResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddMeshSources(Action<FallbackStoreBuilder<Mesh>> action)
    {
        meshResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddTextureAtlasSources(Action<FallbackStoreBuilder<TextureAtlas>> action)
    {
        textureAtlasResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddAudioBufferSources(Action<FallbackStoreBuilder<AudioBuffer>> action)
    {
        audioResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddLocaleSources(Action<FallbackStoreBuilder<Locale>> action)
    {
        localeResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder AddLocale(string name, string resourcePath)
    {
        localePaths[name] = resourcePath;
        return this;
    }

    public GameBuilder AddFontSources(Action<FallbackStoreBuilder<Font>> action)
    {
        fontResourceStoreInitializer = action;
        return this;
    }

    public GameBuilder SetWindowHost(IWindowHost host)
    {
        windowHost = host;
        return this;
    }

    public GameBuilder SetWindowName(string name)
    {
        windowName = name;
        return this;
    }

    public Game Build()
    {
        ObjFileParser.LogFunc = Logger.Verbose;

        return new Game(
            windowHost,
            textureResourceStoreInitializer,
            meshResourceStoreInitializer,
            textureAtlasResourceStoreInitializer,
            fontResourceStoreInitializer,
            shaderResourceStoreInitializer,
            audioResourceStoreInitializer,
            localeResourceStoreInitializer,
            localePaths,
            windowName
        );
    }
}
