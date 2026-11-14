using Game.Entity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player.Tests
{
    public sealed partial class PlayerStateTests
    {
        [Test]
        public void SafetyWallRejectsWallActionsAndInterruptsDash()
        {
            InstallWalls(); InstallDash(); var player = AtRightWall();
            var sensors = player.Context.Sensors; sensors.Sample();
            var wall = sensors.RightWall;
            Assert.That(wall, Is.Not.Null);
            wall.gameObject.AddComponent<EntityWallSurface2D>().Configure(false);
            sensors.Sample();
            Assert.That(sensors.RightWall, Is.Null);
            Assert.That(sensors.SolidRightWall, Is.EqualTo(wall));
            Keys(Key.D); Decide(player);
            Assert.That(player.Context.CanStartWallSlide, Is.False);
            Assert.That(player.CurrentStateId, Is.Not.EqualTo("wall-slide"));
            Keys(Key.D, Key.LeftShift); Decide(player); Decide(player);
            Assert.That(player.Context.Dash.IsActive, Is.False);
            Assert.That(player.Context.Dash.EndReason, Is.EqualTo(PlayerDashEndReason.Wall));
            Assert.That(DashResource(player, false).RemainingUses, Is.EqualTo(1));
            Keys(Key.D, Key.Space); Decide(player);
            Assert.That(player.CurrentStateId, Is.Not.EqualTo("wall-jump"));
            Assert.That(player.Context.CanStartWallJump, Is.False);
        }
    }
}
