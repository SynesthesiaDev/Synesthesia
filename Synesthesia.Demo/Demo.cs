using System.Numerics;
using Synesthesia.Demo.Demos;
using Synesthesia.Engine;
using Synesthesia.Engine.Animations.Easings;
using Synesthesia.Engine.Components.Two.Debug;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Logging;
using Synesthesia.Engine.Platform.Host;
using Synesthesia.Engine.Util;
using Synesthesia.Utils.Tasks;
using SynesthesiaDev.ConfigLibrary;
using SynesthesiaDev.ConfigLibrary.Location;
using SynesthesiaDev.Synx.Codon;
using SynesthesiaDev.Synx.Types;

namespace Synesthesia.Demo;

internal static class Demo
{
    private static DemoContainer demoContainer = null!;
    private static List<Type> demos = [];

    public static DemoConfig CurrentConfig => CONFIG.Current;

    public static readonly ConfigLib<DemoConfig, ISynxElement> CONFIG = ConfigLib.For<DemoConfig, ISynxElement>()
        .Encoding(DemoConfig.CODEC, SynxTranscoder.INSTANCE)
        .Location(ConfigLocation.BaseDirectory("demo.synx"))
        .Default(DemoConfig.DEFAULT)
        .Build();

    [STAThread]
    private static void Main(string[] _)
    {
        var game = new GameBuilder()
            .SetWindowName("My first game!")
            .SetWindowHost(new SDL3WindowHost())
            .Build();

        game.OnInitialized.Subscribe(_ =>
        {
            game.DrawableScene2D.Children =
            [
                new Text2D
                {
                    Text = "Hello, World!",
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                }
            ];
        });

        var demoGame = new GameBuilder()
            .AddLocale("cs", "Synesthesia.Resources.Localization.cs.synx")
            .AddLocale("es", "Synesthesia.Resources.Localization.es.synx")
            .AddLocale("id", "Synesthesia.Resources.Localization.id.synx")
            .Build();

        demoGame.Loader.Push("Load Config", () => CONFIG.Load());
        demoGame.Loader.Push("Find Demos", () => demos.AddRange(Reflection.FindClassesWithAttribute<DemoSceneDrawable2D, DemoSceneConstructor>()));
        demoGame.Loader.Push("Pre-load demo assets", () =>
        {
            demoGame.TextureResourceStore.Get("Synesthesia.Resources.Textures.BG.jpg").EnqueueUpload();
            demoGame.AudioBufferResourceStore.Get("Synesthesia.Resources.Audio.ghost.mp3");
        });
        demoGame.Loader.Push("Pre-load demo shaders", () => demoGame.ShaderResourceStore.Get("Synesthesia.Resources.Shaders.Two.blur.glsl"));
        demoGame.Loader.Load(demoContainer = new DemoContainer { Alpha = 0f, RelativeSizeAxes = Axes.Both });

        EngineDebugOverlay.OverlayAnchor = Anchor.TopRight;

        demoGame.OnInitialized.Subscribe(_ =>
        {
            demoGame.DrawableScene2D.Children =
            [
                new DefaultLoadingScreen(demoGame.Loader)
                {
                    RelativeSizeAxes = Axes.Both,
                },
            ];

            demoGame.Loader.AllFinished.Subscribe(_ =>
            {
                demoGame.DrawableScene2D.AddChild(demoContainer);
                demoContainer.FadeTo(1f, 200, Easing.Linear);
            });

            Game.ON_HOT_RELOAD.Subscribe(_ =>
            {
                demoGame.UpdateThread.Schedule(() =>
                {
                    demoGame.DrawableScene2D.RemoveChild(demoContainer);
                    demoGame.DrawableScene2D.AddChild(demoContainer = new DemoContainer { RelativeSizeAxes = Axes.Both });
                });
            });
        });

        demoGame.Run();
    }

    public class DemoContainer : CompositeDrawable2D
    {
        private FillFlowContainer2D demosContainer = null!;
        private static readonly Vector2 button_size = new Vector2(250, 32);

        public int Depth { get; set; } = 0;

        private static Type? lastDemoType;

        private Container2D demoSceneContainer = null!;

        protected override void OnLoading()
        {
            Task.Run(() =>
            {
                demos = Reflection.FindClassesWithAttribute<DemoSceneDrawable2D, DemoSceneConstructor>();
            }).Then(loadComponents);

            Children =
            [
                new FillFlowContainer2D
                {
                    RelativeSizeAxes = Axes.Both,
                    Direction = Direction.Horizontal,
                    Children =
                    [
                        new Container2D
                        {
                            RelativeSizeAxes = Axes.Y,
                            Size = new Vector2(260, 0),
                            Children =
                            [
                                new Box2D
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Color = EngineBranding.NEW_BACKGROUND
                                },

                                new ScrollableContainer
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    ScrollContent =
                                    [
                                        demosContainer = new FillFlowContainer2D
                                        {
                                            Anchor = Anchor.TopCentre,
                                            Origin = Anchor.TopCentre,
                                            AutoSizeAxes = Axes.Both,
                                            Spacing = 10f,
                                            Y = 10,
                                            Children =
                                            [
                                                new DefaultButton
                                                {
                                                    Text = "Clear",
                                                    Size = button_size,
                                                    Style = DefaultComponentColors.PRIMARY,
                                                    FontSize = 16,
                                                    OnClick = () =>
                                                    {
                                                        setDemo(null, null);
                                                    }
                                                }
                                            ]
                                        },
                                    ]
                                }
                            ]
                        },

                        demoSceneContainer = new Container2D
                        {
                            FillRemainingAxes = Axes.Both,
                            Masking = true,
                        }
                    ]
                },
            ];
        }

        private void setDemo(DemoSceneDrawable2D? demo, Type? demoType)
        {
            if (Depth != 0)
            {
                demoSceneContainer.AddChild(new Box2D
                {
                    RelativeSizeAxes = Axes.Both,
                    Color = Color.Black
                });
                demoSceneContainer.AddChild(new TextboxDemo
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    RelativeSizeAxes = Axes.Both,
                    Scale = new Vector2(0.7f)
                });
                return;
            }


            demoSceneContainer.RemoveAllChildren();
            // demoSceneContainer.AddChild(new Box2D()
            // {
            //     RelativeSizeAxes = Axes.Both,
            //     Color = Color.Red,
            // });
            Task.Run(() => CONFIG.Current = new DemoConfig(demoType?.ToString()));
            if (demo == null) return;

            lastDemoType = demoType;
            demoSceneContainer.AddChild(demo);
        }

        private void loadComponents()
        {
            foreach (var demo in demos)
            {
                var button = new DefaultButton
                {
                    Text = demo.Name,
                    Size = button_size,
                    Style = DefaultComponentColors.SECONDARY,
                    FontSize = 16,
                    OnClick = () =>
                    {
                        var instance = (DemoSceneDrawable2D)Activator.CreateInstance(demo)!;
                        instance.RelativeSizeAxes = Axes.Both;
                        setDemo(instance, demo);
                    }
                };

                demosContainer.AddChild(button);
            }

            if (CurrentConfig.LastViewedDemoClass != null)
            {
                try
                {
                    var type = Type.GetType(CurrentConfig.LastViewedDemoClass);
                    lastDemoType = type;
                }
                catch (Exception exception)
                {
                    lastDemoType = null;
                    Logger.Error($"Failed to get type {CurrentConfig.LastViewedDemoClass} ({exception.Message})");
                }
            }

            if (lastDemoType != null)
            {
                var instance = (DemoSceneDrawable2D)Activator.CreateInstance(lastDemoType)!;
                instance.RelativeSizeAxes = Axes.Both;
                setDemo(instance, lastDemoType);
            }
        }
    }
}
