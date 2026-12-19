using System.Numerics;
using Synesthesia.Engine;
using Synesthesia.Engine.Components.Two.Debug;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Util;
using Synesthesia.Utils.Tasks;

namespace Synesthesia.Demo;

internal static class Demo
{
    private static DemoContainer demoContainer = null!;

    [STAThread]
    private static void Main(string[] _)
    {
        var game = new GameBuilder().Build();

        EngineDebugOverlay.OverlayAnchor = Anchor.TopRight;

        game.OnInitialized.Subscribe(_ =>
        {
            game.DrawableScene2D.Children =
            [
                demoContainer = new DemoContainer
                {
                    RelativeSizeAxes = Axes.Both
                }
            ];

            Game.ON_HOT_RELOAD.Subscribe(_ =>
            {
                game.UpdateThread.Schedule(() =>
                {
                    game.DrawableScene2D.RemoveChild(demoContainer);
                    game.DrawableScene2D.AddChild(demoContainer = new DemoContainer { RelativeSizeAxes = Axes.Both });
                });
            });
        });

        game.Run();
    }

    private class DemoContainer : CompositeDrawable2D
    {
        private List<Type> demos = [];
        private FillFlowContainer2D demosContainer = null!;
        private static readonly Vector2 button_size = new Vector2(250, 32);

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
            demoSceneContainer.RemoveAllChildren();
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

            if (lastDemoType != null)
            {
                var instance = (DemoSceneDrawable2D)Activator.CreateInstance(lastDemoType)!;
                instance.RelativeSizeAxes = Axes.Both;
                setDemo(instance, lastDemoType);
            }
        }
    }
}
