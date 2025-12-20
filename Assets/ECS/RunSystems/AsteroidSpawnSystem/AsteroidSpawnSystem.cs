using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.AsteroidSpawnSystem
{
    public class AsteroidSpawnSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;

        private readonly AsteroidFactory m_asteroidFactory;

        // Настройка: минимальное и максимальное количество астероидов на экране
        private const int MinAsteroids = 4;
        private const int MaxAsteroids = 10;

        // Задержка между спавнами (чтобы не спавнить все сразу в одном кадре)
        private float m_spawnTimer = 0f;
        private const float SpawnDelay = 1.5f; // секунд между спавнами


        public AsteroidSpawnSystem(AsteroidFactory asteroidFactory)
        {
            m_asteroidFactory = asteroidFactory;
        }


        public void Run()
        {
            var currentCount = 0;

            var asteroid = m_aspect.AsteroidTag;

            foreach (var _ in asteroid)
            {
                currentCount++;
            }

            if (currentCount >= MaxAsteroids)
            {
                return;
            }

            if (currentCount >= MinAsteroids)
            {
                return;
            }

            m_spawnTimer -= Time.deltaTime;

            if (m_spawnTimer > 0f)
            {
                return;
            }

            // Спавним один большой астероид
            m_asteroidFactory.Create(m_world, GetSafeSpawnPosition(), AsteroidSize.Large);

            m_spawnTimer = SpawnDelay;

            Debug.Log($"Spawned new asteroid. Total: {currentCount + 1}");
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