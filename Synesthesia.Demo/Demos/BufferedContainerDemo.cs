// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Resources;
using Synesthesia.Engine.Util.StateManagement;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class BufferedContainerDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 container_size = new Vector2(960, 540) / 1.5f;
    private static readonly Vector2 button_size = new Vector2(960, 240) / 1.5f;

    private readonly State<bool> blurred = new State<bool>(false);
    private BufferedContainer bufferedContainer = null!;

    [Injected]
    private IResourceStore<Shader> shaderStore = null!;

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 10f,
                Children =
                [
                    bufferedContainer = new BufferedContainer
                    {
                        Size = container_size,
                        Children =
                        [
                            new Box2D
                            {
                                RelativeSizeAxes = Axes.Both,
                                ResolvedTexture = "Synesthesia.Resources.Textures.BG.jpg"
                            },
                            new Demo.DemoContainer
                            {
                                Depth = 1,
                                RelativeSizeAxes = Axes.Both,
                                Scale = new Vector2(0.8f),
                                Origin = Anchor.Centre,
                                Anchor = Anchor.Centre,
                            },
                        ]
                    },
                    new Text2D
                    {
                        Text = "Everything inside `BufferedContainer` is drawn into texture first"
                    },
                    new Text2D
                    {
                        Text = "allowing for the use of post processing shaders"
                    },
                    new Text2D
                    {
                        Text = "Yes this is demo inception",
                        Color = Color.Gray
                    },
                    new LabelledToggle
                    {
                        Text = "Apply blur post-processing",
                        Size = button_size,
                        Checked = { Ref = blurred },
                    },
                ],
            },
        ];
    }

    protected override void LoadComplete()
    {
        blurred.OnChange(e =>
        {
            if (e.NewValue)
            {
                bufferedContainer.Effect = shaderStore.Get("Synesthesia.Resources.Shaders.Two.blur.glsl");
                bufferedContainer.SetUniforms = (shader, pass) =>
                {
                    shader.SetInt("u_pass", pass);
                    shader.SetInt("u_steps", (int)Math.Floor(30f));
                    shader.SetFloat("u_strength", 15f);
                };
                bufferedContainer.Passes = 2;
            }
            else
            {
                bufferedContainer.Effect = null;
                bufferedContainer.SetUniforms = null;
                bufferedContainer.Passes = 1;
            }
        });
        base.LoadComplete();
    }

    protected override void Dispose(bool isDisposing)
    {
        blurred.Dispose();
        base.Dispose(isDisposing);
    }
}
