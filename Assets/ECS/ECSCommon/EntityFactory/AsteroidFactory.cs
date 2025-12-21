using System.Collections.Generic;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.ECSCommon.EntityFactory
{
    public class AsteroidFactory : IEntityFactory
    {
        private readonly GameObject m_largePrefab;
        private readonly GameObject m_mediumPrefab;
        private readonly GameObject m_smallPrefab;
        private readonly Transform m_parent;

        private readonly Dictionary<int, GameObject> m_activeAsteroids = new();
        private readonly Queue<GameObject> m_poolLarge = new();
        private readonly Queue<GameObject> m_poolMedium = new();
        private readonly Queue<GameObject> m_poolSmall = new();

        private readonly Vector2 min = new Vector2(-35, -20);
        private readonly Vector2 max = new Vector2(35, 20);

        public ProtoEntity Create(ProtoWorld world)
        {
            throw new System.NotImplementedException();
        }

        public AsteroidFactory(GameObject large, GameObject medium, GameObject small, Transform parent,
            int prewarm = 10)
        {
            m_largePrefab = large;
            m_mediumPrefab = medium;
            m_smallPrefab = small;
            m_parent = parent;

            PrewarmPool(m_poolLarge, m_largePrefab, prewarm);
            PrewarmPool(m_poolMedium, m_mediumPrefab, prewarm);
            PrewarmPool(m_poolSmall, m_smallPrefab, prewarm);
        }

        private void PrewarmPool(Queue<GameObject> pool, GameObject prefab, int count)
        {
            for (var i = 0; i < count; i++)
            {
                var go = Object.Instantiate(prefab, m_parent);
                go.SetActive(false);
                pool.Enqueue(go);
            }
        }

        public ProtoEntity Create(ProtoWorld world, float x, float y, AsteroidSize size,
            Vector2? initialVelocity = null)
        {
            var position = new Vector2(x, y);

            var asteroidAspect = (AsteroidAspect)world.Aspect(typeof(AsteroidAspect));

            var prefab = size switch
            {
                AsteroidSize.Large => m_largePrefab,
                AsteroidSize.Medium => m_mediumPrefab,
                _ => m_smallPrefab
            };

            var pool = size switch
            {
                AsteroidSize.Large => m_poolLarge,
                AsteroidSize.Medium => m_poolMedium,
                _ => m_poolSmall
            };


            // Создаём сущность
            ref var tag = ref asteroidAspect.AsteroidsTag.NewEntity(out var entity);
            tag.AsteroidSize = size;
            var entityId = entity.GetHashCode();

            // Позиция
            ref var pos = ref asteroidAspect.Move.Position.Add(entity);
            pos.Position = position;

            // Скорость (случайная, если не передана)
            var speed = size switch { AsteroidSize.Large => 2f, AsteroidSize.Medium => 5f, _ => 10f };
            var angle = Random.Range(0f, 360f);
            var velocity = initialVelocity ??
                           (new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) *
                            speed);

            ref var vel = ref asteroidAspect.Move.Velocity.Add(entity);
            vel.Velocity = velocity;

            ref var bounds = ref asteroidAspect.Move.Bounds.Add(entity);
            bounds.Min = min;
            bounds.Max = max;

            ref var rad = ref asteroidAspect.Radius.Add(entity);
            //
            rad.Value = 4f;

            // Угол и скорость вращения
            ref var rot = ref asteroidAspect.Rotation.Add(entity);
            rot.Angle = Random.Range(0f, 360f);

            // Берём из пула или создаём новый
            var go = pool.Count > 0 ? TakeFromPool(pos.Position, pool) : SpawnNew(m_parent.position, prefab);
            go.SetActive(true);
            var tr = go.transform;
            tr.position = position;

            // TransformRef
            ref var trRef = ref asteroidAspect.Move.Transform.Add(entity);
            trRef.Transform = tr;

            // Сохраняем связь
            m_activeAsteroids[entityId] = go;

            return entity;
        }

        private GameObject SpawnNew(Vector3 position, GameObject asteroid)
        {
            return Object.Instantiate(asteroid, position, Quaternion.identity, m_parent.transform);
        }

        private GameObject TakeFromPool(Vector3 position, Queue<GameObject> pool)
        {
            var gameObject = pool.Dequeue();
            gameObject.transform.position = position;
            gameObject.SetActive(true);
            return gameObject;
        }

        // При разрушении — спавним осколки
        public void Split(ProtoWorld world, ProtoEntity originalEntity, Vector2 hitPosition)
        {
            var asteroidAspect = (AsteroidAspect)world.Aspect(typeof(AsteroidAspect));

            if (!asteroidAspect.AsteroidsTag.Has(originalEntity)) return;

            var size = asteroidAspect.AsteroidsTag.Get(originalEntity).AsteroidSize;

            if (size == AsteroidSize.Small)
            {
                Destroy(originalEntity, asteroidAspect, world);
                return;
            }

            var childSize = size == AsteroidSize.Large ? AsteroidSize.Medium : AsteroidSize.Small;

            var count = Random.Range(2, 4); // 2–3 осколка

            for (var i = 0; i < count; i++)
            {
                var offset = Random.insideUnitCircle * 1.5f;

                Create(world, hitPosition.x + offset.x, hitPosition.y + offset.y, childSize);
            }

            Destroy(originalEntity, asteroidAspect, world);
        }

        public void Destroy(ProtoEntity entity, AsteroidAspect aspect, ProtoWorld world)
        {
            var entityId = entity.GetHashCode();

            if (!m_activeAsteroids.TryGetValue(entityId, out var go))
            {
                world.DelEntity(entity);

                return;
            }

            m_activeAsteroids.Remove(entityId);

            // Определяем пул по текущему prefab (или по размеру)
            var size = aspect.AsteroidsTag.Get(entity).AsteroidSize;

            var pool = size switch
            {
                AsteroidSize.Large => m_poolLarge,
                AsteroidSize.Medium => m_poolMedium,
                _ => m_poolSmall
            };

            go.SetActive(false);
            pool.Enqueue(go);

            world.DelEntity(entity);
        }
    }
}