using System;
using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;
using Random = System.Random;
using Vector2 = System.Numerics.Vector2;

namespace ECS.RunSystems.AsteroidSpawnSystem
{
    public class AsteroidSpawnSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private AsteroidsService m_asteroidsService;

        private float m_spawnTimer;
        private readonly Random m_random = new();

        // TODO: вынести в инфо о мире Границы экрана
        private readonly Vector2 m_screenMin = new(-35f, -20f);
        private readonly Vector2 m_screenMax = new(35f, 20f);

        private const float MIN_DISTANCE_FROM_PLAYER = 22f;

        private const int MAX_SPAWN_ATTEMPTS = 15;

        public void Run()
        {
            var dt = Time.deltaTime;
            m_spawnTimer -= dt;

            if (m_spawnTimer > 0f)
                return;

            var currentCount = CountAsteroids();

            if (currentCount >= m_asteroidsService.MaxAsteroids)
                return;

            if (currentCount >= m_asteroidsService.MinAsteroids)
                return;

            var playerPosition = Vector2.Zero;
            var hasPlayer = false;

            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                ref var pos = ref m_aspect.PlayerAspect.Move.Move.Position.Get(playerE);
                playerPosition = pos.Position;
                hasPlayer = true;
                break;
            }

            // Спавним астероид за экраном
            var spawnPosition = FindSpawnPositionOnBorder(hasPlayer ? playerPosition : Vector2.Zero, hasPlayer);

            m_asteroidsService.AsteroidFactory.Create(m_world, spawnPosition.X, spawnPosition.Y,
                m_asteroidsService.LargeAsteroidInfo);

            m_spawnTimer = m_asteroidsService.SpawnDelay;


            //старый вариант спавно
            /*var currentCount = CountAsteroids();

            if (currentCount >= m_asteroidsService.MaxAsteroids)
            {
                return;
            }

            if (currentCount >= m_asteroidsService.MinAsteroids)
            {
                return;
            }

            m_spawnTimer -= Time.deltaTime;

            if (m_spawnTimer > 0f)
            {
                return;
            }

            var safePosition = FindSafeSpawnPosition();

            m_asteroidsService.AsteroidFactory.Create(m_world, safePosition.X, safePosition.Y,
                m_asteroidsService.LargeAsteroidInfo);

            m_spawnTimer = m_asteroidsService.SpawnDelay;*/
        }

        private int CountAsteroids()
        {
            var count = 0;

            foreach (var _ in m_aspect.AsteroidAspect.Tag)
            {
                count++;
            }

            return count;
        }

        private Vector2 FindSpawnPositionOnBorder(Vector2 playerPos, bool checkPlayerDistance)
        {
            for (var i = 0; i < MAX_SPAWN_ATTEMPTS; i++)
            {
                var side = m_random.Next(0, 4);

                var candidate = side switch
                {
                    0 => new Vector2(m_screenMin.X, Lerp(m_screenMin.Y, m_screenMax.Y, (float)m_random.NextDouble())),
                    1 => new Vector2(m_screenMax.X, Lerp(m_screenMin.Y, m_screenMax.Y, (float)m_random.NextDouble())),
                    2 => new Vector2(Lerp(m_screenMin.X, m_screenMax.X, (float)m_random.NextDouble()), m_screenMin.Y),
                    _ => new Vector2(Lerp(m_screenMin.X, m_screenMax.X, (float)m_random.NextDouble()), m_screenMax.Y)
                };

                if (!checkPlayerDistance || Vector2.Distance(candidate, playerPos) >= MIN_DISTANCE_FROM_PLAYER)
                {
                    return candidate;
                }
            }

            // Fallback: самая дальняя сторона от игрока
            return GetFarthestBorderPoint(playerPos);
        }

        private Vector2 GetFarthestBorderPoint(Vector2 playerPos)
        {
            var center = (m_screenMin + m_screenMax) * 0.5f;
            var toPlayer = playerPos - center;

            if (MathF.Abs(toPlayer.X) > MathF.Abs(toPlayer.Y))
            {
                // Горизонтальная сторона
                var x = toPlayer.X > 0 ? m_screenMin.X : m_screenMax.X;
                var y = Lerp(m_screenMin.Y, m_screenMax.Y, 0.5f);
                return new Vector2(x, y);
            }
            else
            {
                // Вертикальная сторона
                var y = toPlayer.Y > 0 ? m_screenMin.Y : m_screenMax.Y;
                var x = Lerp(m_screenMin.X, m_screenMax.X, 0.5f);
                return new Vector2(x, y);
            }
        }

        private float Lerp(float a, float b, float t) => a + (b - a) * t;

        //Старый вариант спавна
        /*private Vector2 FindSafeSpawnPosition(bool preferFarFromCenter = false)
        {
            var playerAspect = m_aspect.PlayerAspect;

            var playerCount = 0;
            var playerPosition = Vector2.Zero;

            foreach (var entity in playerAspect.Tag)
            {
                ref var pos = ref playerAspect.Move.Move.Position.Get(entity);
                playerPosition = pos.Position;
                playerCount++;
            }


            for (var i = 0; i < m_asteroidsService.MaxSpawnAttempts; i++)
            {
                var angleRad = m_random.NextDouble() * 2 * Math.PI;
                var distance = preferFarFromCenter
                    ? (float)(m_random.NextDouble() *
                              (m_asteroidsService.MaxSpawnRadius - m_asteroidsService.MinSafeDistanceFromPlayer) +
                              m_asteroidsService.MinSafeDistanceFromPlayer)
                    : (float)(m_random.NextDouble() * m_asteroidsService.MaxSpawnRadius);

                var candidate = new Vector2(
                    (float)Math.Cos(angleRad) * distance,
                    (float)Math.Sin(angleRad) * distance
                );

                if (playerCount == 1 && Vector2.Distance(candidate, playerPosition) >=
                    m_asteroidsService.MinSafeDistanceFromPlayer)
                {
                    return candidate;
                }
            }

            if (playerCount == 1)
            {
                var directionAway = Vector2.Normalize(Vector2.Zero - playerPosition);
                return directionAway * m_asteroidsService.MaxSpawnRadius;
            }

            return new Vector2(m_asteroidsService.MaxSpawnRadius, 0f);
        }*/
    }
}