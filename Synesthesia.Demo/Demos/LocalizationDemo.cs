// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Components.Two.Default;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Util;

namespace Synesthesia.Demo.Demos;

[DemoSceneConstructor]
public class LocalizationDemo : DemoSceneDrawable2D
{
    private static readonly Vector2 button_size = new Vector2(220, 52);

    [Injected]
    private LocalizationManager localizationManager = null!;

    protected override void OnLoading()
    {
        Children =
        [
            new FillFlowContainer2D
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Spacing = 25f,
                Children =
                [
                    new Text2D
                    {
                        Text = DemoLocalization.DEMO_TITLE,
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        FontSize = 24f,
                        Weight = FontWeight.Bold
                    },

                    new Text2D
                    {
                        Text = DemoLocalization.DEMO_DESCRIPTION,
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        FontSize = 20f,
                        Weight = FontWeight.Thin
                    },

                    new FillFlowContainer2D
                    {
                        Direction = Direction.Vertical,
                        AutoSizeAxes = Axes.Both,
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Spacing = 15f,
                        Children =
                        [
                            new Text2D
                            {
                                Text = DemoLocalization.DEMO_THING,
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Count = 0,
                            },
                            new Text2D
                            {
                                Text = DemoLocalization.DEMO_THING,
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Count = 1,
                            },
                            new Text2D
                            {
                                Text = DemoLocalization.DEMO_THING,
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Count = 2,
                            },
                            new Text2D
                            {
                                Text = DemoLocalization.DEMO_THING,
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Count = 3,
                            },
                            new Text2D
                            {
                                Text = DemoLocalization.DEMO_THING,
                                Anchor = Anchor.TopCentre,
                                Origin = Anchor.TopCentre,
                                Count = 67,
                            },
                        ]
                    },

                    new FillFlowContainer2D
                    {
                        Direction = Direction.Horizontal,
                        AutoSizeAxes = Axes.Both,
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Spacing = 15f,
                        Children =
                        [
                            new DefaultButton
                            {
                                Size = button_size,
                                Text = DemoLocalization.DEMO_BUTTON_EN,
                                OnClick = () =>
                                {
                                    localizationManager.Current.Value = null;
                                }
                            },
                            new DefaultButton
                            {
                                Size = button_size,
                                Text = DemoLocalization.DEMO_BUTTON_CZ,
                                OnClick = () =>
                                {
                                    localizationManager.Current.Value = localizationManager.Locales["cs"];
                                }
                            },
                            new DefaultButton
                            {
                                Size = button_size,
                                Text = DemoLocalization.DEMO_BUTTON_ID,
                                OnClick = () =>
                                {
                                    localizationManager.Current.Value = localizationManager.Locales["id"];
                                }
                            },
                            new DefaultButton
                            {
                                Size = button_size,
                                Text = DemoLocalization.DEMO_BUTTON_ES,
                                OnClick = () =>
                                {
                                    localizationManager.Current.Value = localizationManager.Locales["es"];
                                }
                            }
                        ]
                    },

                    new Text2D
                    {
                        Text = "Thank you to Kiara and Fae for helping with testing this <3",
                        Color = Color.FromHex("#ffadfa"),
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                    }
                ]
            },
        ];

        base.OnLoading();
    }
}
