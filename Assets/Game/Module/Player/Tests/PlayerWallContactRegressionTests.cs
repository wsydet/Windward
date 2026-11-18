using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player.Tests
{
    public sealed partial class PlayerStateTests
    {
        [TestCase(-1)]
        [TestCase(1)]
        public void WallSlide_ClosesProbeGapThroughPhysicsAndKeepsVerticalSlide(int direction)
        {
            InstallWalls();
            var wall = WallBox("ContactWall", new Vector2(direction * 1.05f, 5), new Vector2(1, 12));
            var player = Character(new Vector2(0, 5), Vector2.down);
            Keys(direction > 0 ? Key.D : Key.A);
            Decide(player);
            Assert.That(player.CurrentStateId, Is.EqualTo("wall-slide"));
            Assert.That(player.Context.Motor.Velocity.x * direction, Is.GreaterThan(0));
            for (int i = 0; i < 8; i++) Simulate(player);
            var gap = player.Context.Sensors.Shape.Distance(wall).distance;
            Assert.That(gap, Is.LessThan(.025f), "不能停留在0.06墙探测距离");
            Assert.That(gap, Is.GreaterThanOrEqualTo(-.001f), "不得穿墙");
            Assert.That(player.CurrentStateId, Is.EqualTo("wall-slide"));
            Assert.That(player.Context.Motor.Velocity.y, Is.EqualTo(-.5f).Within(.01));
        }
    }
}
