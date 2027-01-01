// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine.Audio;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Graphics.Two;
using Synesthesia.Engine.Graphics.Two.Container;
using Synesthesia.Engine.Graphics.Two.Text;
using Synesthesia.Engine.Util;

namespace Synesthesia.Engine.Components.Two.Debug;

public class AudioLevels : EngineDebugElement
{
    [Injected]
    private AudioManager audioManager = null!;

    private FillFlowContainer2D childrenContainer = null!;

    protected override void OnLoading()
    {
        Width = 310;
        AutoSizeAxes = Axes.Y;
        Children =
        [
            new Container2D
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                AutoSizePadding = new Vector4(10),
                Children =
                [
                    new Box2D
                    {
                        RelativeSizeAxes = Axes.Both,
                        Color = EngineBranding.BACKGROUND2,
                        CornerRadius = 10,
                    },
                    childrenContainer = new FillFlowContainer2D
                    {
                        AutoSizeAxes = Axes.Both,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Direction = Direction.Vertical,
                        Children =
                        [
                        ]
                    },
                ]
            }
        ];
    }

    protected override void LoadComplete()
    {
        updateChannelTree();

        base.LoadComplete();
    }

    private void updateChannelTree()
    {
        childrenContainer.RemoveAllChildren();

        var newChildren = new List<Drawable2D>
        {
            new HeaderComponent(EngineLocalization.DEBUG_OVERLAY_AUDIO_MIXER_TITLE),
            new NestedContainer("Output", 0, audioManager)
        };

        foreach (var channel in audioManager.Buses)
        {
            newChildren.Add(new NestedContainer(channel.Name, 1, channel));
            newChildren.AddRange(channel.Mixers.Select(mixer => new NestedContainer(mixer.Identifier, 2, mixer)));
        }

        childrenContainer.Children = newChildren;
    }

    private class NestedContainer(string name, int levelsDeep, BassAudioHandler? dspAudioHandler) : CompositeDrawable2D
    {
        protected override void OnLoading()
        {
            Size = new Vector2(270, 24);

            Children =
            [
                new Container2D
                {
                    RelativeSizeAxes = Axes.Both,
                    Children =
                    [
                        new FillFlowContainer2D
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Direction = Direction.Horizontal,
                            AutoSizeAxes = Axes.Both,
                            Children =
                            [
                                new Container2D
                                {
                                    RelativeSizeAxes = Axes.Y,
                                    Width = levelsDeep * 24f,
                                },
                                new Text2D
                                {
                                    Text = $"{name}:",
                                    Anchor = Anchor.CentreLeft,
                                    Origin = Anchor.CentreLeft,
                                    Color = EngineBranding.TEXT1,
                                },
                            ]
                        },

                        new DebugAudioMeter
                        {
                            AutoSizeAxes = Axes.Both,
                            AudioSource = { Value = dspAudioHandler },
                            Anchor = Anchor.CentreRight,
                            Origin = Anchor.CentreRight,
                        }
                    ]
                }
            ];
            base.OnLoading();
        }
    }
}
