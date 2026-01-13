using System;
using System.Numerics;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.CollisionModule.System
{
    public class SuperBeamCollisionSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private AsteroidsService m_asteroidsService;
        [DI] private RocketService m_rocketService;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeam.IsActive)
            {
                ref var dir = ref m_aspect.SuperBeam.Direction.Get(beamE);

                var beamStart = GetBeamStart();
                var beamEnd = beamStart + GetForwardVector(dir.Angle) * dir.Length;

                foreach (var asteroidE in m_aspect.AsteroidAspect.Tag)
                {
                    ref var astPos = ref m_aspect.AsteroidAspect.MoveSub.Position.Get(asteroidE);
                    var astRadius = m_aspect.AsteroidAspect.Radius.Get(asteroidE).Value;

                    if (IsPointOnLineSegment(astPos.Position, beamStart, beamEnd, astRadius))
                    {
                        m_aspect.AsteroidAspect.Destroy.Add(asteroidE);

                        m_asteroidsService.AsteroidFactory.Split(m_world, asteroidE, astPos.Position.X,
                            astPos.Position.Y);
                    }
                }

                foreach (var rocketE in m_aspect.RocketAspect.Tag)
                {
                    ref var astPos = ref m_aspect.RocketAspect.MoveSub.Position.Get(rocketE);
                    var astRadius = m_aspect.RocketAspect.Radius.Get(rocketE).Value;

                    if (IsPointOnLineSegment(astPos.Position, beamStart, beamEnd, astRadius))
                    {
                        m_rocketService.RocketFactory.Destroy(rocketE, m_world);
                    }
                }
            }
        }

        private Vector2 GetBeamStart()
        {
            ProtoIt it = new(new[] { typeof(PlayerTag) });

            it.Init(m_world);

            var (playerE, ok) = it.FirstSlow();

            var player = m_aspect.PlayerAspect;

            if (!ok)
            {
                return Vector2.Zero;
            }

            ref var playerPos = ref player.Move.MoveSub.Position.Get(playerE);
            var forward = GetForwardVector(player.Move.Rotation.Get(playerE).Angle);
            return playerPos.Position + forward * 1.5f;
        }

        //TODO : убрать магичнеские числа
        private Vector2 GetForwardVector(float angleDegrees)
        {
            var rad = angleDegrees * 0.017453292f;
            return new Vector2((float)Math.Cos(rad), (float)Math.Sin(rad));
        }

        // Расстояние от точки до линии < radius
        private bool IsPointOnLineSegment(Vector2 point, Vector2 lineStart, Vector2 lineEnd, float radius)
        {
            var dx = lineEnd.X - lineStart.X;
            var dy = lineEnd.Y - lineStart.Y;
            var lengthSq = dx * dx + dy * dy;

            if (lengthSq == 0f) return Vector2.Distance(point, lineStart) <= radius;

            var t = ((point.X - lineStart.X) * dx + (point.Y - lineStart.Y) * dy) / lengthSq;
            t = Math.Max(0f, Math.Min(1f, t));

            var projection = lineStart + new Vector2(dx * t, dy * t);
            var distSq = (point.X - projection.X) * (point.X - projection.X) +
                         (point.Y - projection.Y) * (point.Y - projection.Y);

            return distSq <= radius * radius;
        }
    }
}