using System;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Random = System.Random;
using Vector2 = System.Numerics.Vector2;

namespace ECS.RunSystems.AsteroidModule
{
    public class AsteroidSpawnSystem : IProtoRunSystem
    {
        private const float MIN_DISTANCE_FROM_PLAYER = 22f;
        private const int MAX_SPAWN_ATTEMPTS = 15;

        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private AsteroidsService m_asteroidsService;
        [DI] private TimeService m_timeService;
        [DI] private WorldInfoService m_worldInfoService;


        private float m_spawnTimer;
        private readonly Random m_random = new();

        public void Run()
        {
            var dt = m_timeService.DeltaTime;

            m_spawnTimer -= dt;

            if (m_spawnTimer > 0f)
            {
                return;
            }

            if (CountBigAndMediumAsteroids() >= m_asteroidsService.MaxAsteroids)
            {
                return;
            }

            if (CountBigAsteroids() >= m_asteroidsService.MinAsteroids)
            {
                return;
            }

            var playerPosition = Vector2.Zero;
            var hasPlayer = false;

            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                ref var pos = ref m_aspect.PlayerAspect.Move.MoveSub.Position.Get(playerE);
                playerPosition = pos.Position;
                hasPlayer = true;
                break;
            }

            var spawnPosition = FindSpawnPositionOnBorder(hasPlayer ? playerPosition : Vector2.Zero, hasPlayer);

            m_asteroidsService.AsteroidFactory.Create(m_world, spawnPosition.X, spawnPosition.Y,
                m_asteroidsService.LargeAsteroidInfo);

            m_spawnTimer = m_asteroidsService.SpawnDelay;
        }


        /// <summary>
        /// Считает только большие и средние астероиды
        /// </summary>
        private int CountBigAndMediumAsteroids()
        {
            var count = 0;

            foreach (var asteroidE in m_aspect.AsteroidAspect.Tag)
            {
                var size = m_aspect.AsteroidAspect.Tag.Get(asteroidE).AsteroidSize;

                if (size == AsteroidSize.Large || size == AsteroidSize.Medium)
                {
                    count++;
                }
            }

            return count;
        }

        private int CountBigAsteroids()
        {
            var count = 0;

            foreach (var asteroidE in m_aspect.AsteroidAspect.Tag)
            {
                var size = m_aspect.AsteroidAspect.Tag.Get(asteroidE).AsteroidSize;

                if (size == AsteroidSize.Large)
                {
                    count++;
                }
            }

            return count;
        }

        private Vector2 FindSpawnPositionOnBorder(Vector2 playerPos, bool checkPlayerDistance)
        {
            var min = m_worldInfoService.Min;
            var max = m_worldInfoService.Max;

            for (var i = 0; i < MAX_SPAWN_ATTEMPTS; i++)
            {
                var side = m_random.Next(0, 4);

                var candidate = side switch
                {
                    0 => new Vector2(min.X, Lerp(min.Y, max.Y, (float)m_random.NextDouble())),
                    1 => new Vector2(max.X, Lerp(min.Y, max.Y, (float)m_random.NextDouble())),
                    2 => new Vector2(Lerp(min.X, max.X, (float)m_random.NextDouble()), min.Y),
                    _ => new Vector2(Lerp(min.X, max.X, (float)m_random.NextDouble()), max.Y)
                };

                if (!checkPlayerDistance || Vector2.Distance(candidate, playerPos) >= MIN_DISTANCE_FROM_PLAYER)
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

            if (MathF.Abs(toPlayer.X) > MathF.Abs(toPlayer.Y))
            {
                // Горизонтальная сторона
                var x = toPlayer.X > 0 ? min.X : max.X;
                var y = Lerp(min.Y, max.Y, 0.5f);
                return new Vector2(x, y);
            }
            else
            {
                // Вертикальная сторона
                var y = toPlayer.Y > 0 ? min.Y : max.Y;
                var x = Lerp(min.X, max.X, 0.5f);
                return new Vector2(x, y);
            }
        }

        private float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}