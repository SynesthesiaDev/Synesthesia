// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Numerics;
using Synesthesia.Engine;
using Synesthesia.Engine.Dependency;
using Synesthesia.Engine.Extensions;
using Synesthesia.Engine.Graphics.Layout;
using Synesthesia.Engine.Input;
using Synesthesia.Engine.Physics.Two;
using Synesthesia.Engine.Timing;

namespace Synesthesia.Demo.TopDownPhysics;

[DemoSceneConstructor]
public class SideScrollerTest : DemoSceneDrawable2D
{
    private LittlePhysicsGuy guy = null!;
    private const float velocity_modifier = 1900.0f;

    [Injected]
    private Game game = null!;

    protected override void OnLoading()
    {
        Children =
        [
            new PhysicsAndCollisionContainer2D
            {
                RelativeSizeAxes = Axes.Both,
                CollisionSolver = TestAABBSolver.INSTANCE,
                PhysicsSolver = new SideScrollingPhysicsSolver
                {
                    Gravity = new Vector2(0, 4000f)
                },
                Children =
                [
                    new FloorDrawable
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Size = new Vector2(500, 30),
                        Y = 400f
                    },
                    guy = new LittlePhysicsGuy("Synesthesia.Resources.Textures.guy.png")
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Size = new Vector2(16 * 6, 25 * 6)
                    },
                    new LittlePhysicsGuy("Synesthesia.Resources.Textures.box.png")
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        X = 100,
                        Size = new Vector2(16 * 6)
                    },
                    new LittlePhysicsGuy("Synesthesia.Resources.Textures.box.png")
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        X = -100,
                        Size = new Vector2(16 * 6)
                    }
                ]
            }
        ];
    }

    protected override void OnUpdate(FrameInfo frameInfo)
    {
        var deltaSeconds = frameInfo.DeltaSeconds;

        if (Key.A.IsDown()) guy.Velocity -= new Vector2(velocity_modifier * deltaSeconds, 0f);
        if (Key.D.IsDown()) guy.Velocity += new Vector2(velocity_modifier * deltaSeconds, 0f);
        // if (Key.W.IsDown()) guy.Velocity -= new Vector2(0f, velocity_modifier * deltaSeconds);
        // if (Key.S.IsDown()) guy.Velocity += new Vector2(0f, velocity_modifier * deltaSeconds);

        if (Key.Space.IsDown()) guy.Velocity = guy.Velocity with { Y = -velocity_modifier };

        base.OnUpdate(frameInfo);
    }


}
