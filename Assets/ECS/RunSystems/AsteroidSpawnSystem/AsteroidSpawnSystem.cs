using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.AsteroidSpawnSystem
{
    public class AsteroidSpawnSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private AsteroidsService m_asteroidsService;

        private float m_spawnTimer;

        public void Run()
        {
            var currentCount = 0;

            var asteroid = m_aspect.AsteroidAspect.AsteroidsTag;

            foreach (var _ in asteroid)
            {
                currentCount++;
            }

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

            var position = GetSafeSpawnPosition();

            m_asteroidsService.AsteroidFactory.Create(m_world, position.x, position.y,
                m_asteroidsService.LargeAsteroidInfo);

            m_spawnTimer = m_asteroidsService.SpawnDelay;
        }

        private Vector2 GetSafeSpawnPosition()
        {
            var angle = Random.Range(0f, 360f);
            var distance = Random.Range(10f, 14f);

            return new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            ) * distance;
        }
    }
}