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

        public void Run()
        {
            var currentCount = CountAsteroids();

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

            m_spawnTimer = m_asteroidsService.SpawnDelay;
        }

        private int CountAsteroids()
        {
            var count = 0;
            foreach (var _ in m_aspect.AsteroidAspect.AsteroidsTag)
                count++;
            return count;
        }


        private Vector2 FindSafeSpawnPosition(bool preferFarFromCenter = false)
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
        }
    }
}