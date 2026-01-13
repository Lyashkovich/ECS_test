using System;
using System.Numerics;
using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Random = System.Random;

namespace ECS.RunSystems.RocketModule.Systems
{
    public class RocketSpawnSystem : IProtoRunSystem
    {
        private const int MAX_ATTEMPTS = 10;
        private const float START_ROCKET_SPAWN_DELAY = 10f;
        private const float MIN_DISTANCE_FROM_PLAYER = 20f;

        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private RocketService m_rocketService;
        [DI] private WorldInfoService m_worldInfoService;
        [DI] private DeltaTimeService m_deltaTimeService;


        private readonly Random m_random = new();
        private float m_spawnTimer = START_ROCKET_SPAWN_DELAY;

        public void Run()
        {
            m_spawnTimer -= m_deltaTimeService.DeltaTime;

            if (m_spawnTimer > 0f)
            {
                return;
            }

            var currentRocketCount = 0;

            foreach (var _ in m_aspect.RocketAspect.Tag)
            {
                currentRocketCount++;
            }

            if (currentRocketCount >= 1)
            {
                return;
            }

            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                ref var playerPosition = ref m_aspect.PlayerAspect.Move.MoveSub.Position.Get(playerE);

                var spawnPosition = FindSpawnPositionOnBorder(playerPosition.Position);
                m_rocketService.RocketFactory.Create(m_world, spawnPosition, 0, playerE, m_rocketService.RocketInfo);
            }

            m_spawnTimer = m_rocketService.SpawnDelay;
        }

        private Vector2 FindSpawnPositionOnBorder(Vector2 playerPos)
        {
            var min = m_worldInfoService.Min;
            var max = m_worldInfoService.Max;

            for (var i = 0; i < MAX_ATTEMPTS; i++)
            {
                var side = m_random.Next(0, 4);

                var candidate = side switch
                {
                    0 => new Vector2(min.X, Lerp(min.Y, max.Y, (float)m_random.NextDouble())), // лево
                    1 => new Vector2(max.X, Lerp(min.Y, max.Y, (float)m_random.NextDouble())), // право
                    2 => new Vector2(Lerp(min.X, max.X, (float)m_random.NextDouble()), min.Y), // низ
                    _ => new Vector2(Lerp(min.X, max.X, (float)m_random.NextDouble()), max.Y) // верх
                };

                if (Vector2.Distance(candidate, playerPos) >= MIN_DISTANCE_FROM_PLAYER)
                {
                    return candidate;
                }
            }

            return GetFarthestBorderPoint(playerPos);
        }

        private Vector2 GetFarthestBorderPoint(Vector2 playerPos)
        {
            var min = m_worldInfoService.Min;
            var max = m_worldInfoService.Max;

            var center = (min + max) * 0.5f;

            var toPlayer = playerPos - center;

            if (Math.Abs(toPlayer.X) > Math.Abs(toPlayer.Y))
            {
                var x = toPlayer.X > 0 ? min.X : max.X;
                var y = Lerp(min.Y, max.Y, 0.5f);
                return new Vector2(x, y);
            }
            else
            {
                var y = toPlayer.Y > 0 ? min.Y : max.Y;
                var x = Lerp(min.X, max.X, 0.5f);
                return new Vector2(x, y);
            }
        }

        private float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}