// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Engine.Animations;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Resources;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Engine.Graphics.Two.Container;

public class BlurContainer : BufferedContainer
{
    [Injected]
    private IResourceStore<Shader> shaderResourceStore = null!;

    public State<float> Strength { get; } = new State<float>(30f);
    public State<float> Steps { get; } = new State<float>(30f);

    protected override void OnLoading()
    {
        TextureWrapping = TextureWrapping.ClampToEdge;
        Passes = 2;
        Task.Run(() =>
        {

            Effect = shaderResourceStore.Get("Synesthesia.Resources.Shaders.Two.blur.glsl");
            SetUniforms = (shader, pass) =>
            {
                shader.SetInt("u_pass", pass);
                shader.SetInt("u_steps", (int)Math.Floor(Steps.Value));
                shader.SetFloat("u_strength", Strength.Value);
            };
        });
        base.OnLoading();
    }

    public Animation<float> BlurTo(float newStrength, long duration, Easing easing)
    {
        return TransformTo(nameof(Strength), Strength.Value, newStrength, duration, easing, Transforms.FLOAT, a => Strength.Value = a);
    }

    protected override void Dispose(bool isDisposing)
    {
        Strength.Dispose();
        Steps.Dispose();
        base.Dispose(isDisposing);
    }
}
