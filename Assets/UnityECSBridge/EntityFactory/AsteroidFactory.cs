using System.Collections.Generic;
using Configs.AsteroidsConfig;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using Leopotam.EcsProto;
using UnityEngine;

namespace UnityECSBridge.EntityFactory
{
    public class AsteroidFactory : IEntityFactory
    {
        private readonly GameObject m_largePrefab;
        private readonly GameObject m_mediumPrefab;
        private readonly GameObject m_smallPrefab;
        private readonly AsteroidInfo m_largeInfo;
        private readonly AsteroidInfo m_mediumInfo;
        private readonly AsteroidInfo m_smallInfo;
        private readonly Transform m_parent;

        private readonly Dictionary<int, GameObject> m_activeAsteroids = new();
        private readonly Queue<GameObject> m_poolLarge = new();
        private readonly Queue<GameObject> m_poolMedium = new();
        private readonly Queue<GameObject> m_poolSmall = new();

        private readonly System.Numerics.Vector2 min = new(-35, -20);
        private readonly System.Numerics.Vector2 max = new(35, 20);

        public ProtoEntity Create(ProtoWorld world)
        {
            throw new System.NotImplementedException();
        }

        public AsteroidFactory(AsteroidsConfig config, Transform parent, int prewarm = 10)
        {
            m_largePrefab = config.LargeAsteroidViewPrefab;
            m_mediumPrefab = config.MediumAsteroidViewPrefab;
            m_smallPrefab = config.SmallAsteroidViewPrefab;
            m_largeInfo = config.LargeAsteroidInfo;
            m_mediumInfo = config.MediumAsteroidInfo;
            m_smallInfo = config.SmallAsteroidInfo;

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

        public ProtoEntity Create(ProtoWorld world, float x, float y, AsteroidInfo asteroidInfo)
        {
            var position = new Vector2(x, y);

            var asteroidAspect = (AsteroidAspect)world.Aspect(typeof(AsteroidAspect));

            var prefab = asteroidInfo.Size switch
            {
                AsteroidSize.Large => m_largePrefab,
                AsteroidSize.Medium => m_mediumPrefab,
                _ => m_smallPrefab
            };

            var pool = asteroidInfo.Size switch
            {
                AsteroidSize.Large => m_poolLarge,
                AsteroidSize.Medium => m_poolMedium,
                _ => m_poolSmall
            };

            ref var tag = ref asteroidAspect.Tag.NewEntity(out var entity);
            tag.AsteroidSize = asteroidInfo.Size;

            ref var score = ref asteroidAspect.Score.Add(entity);
            score.Score = asteroidInfo.Score;

            var entityId = entity.GetHashCode();

            ref var pos = ref asteroidAspect.MoveSub.Position.Add(entity);
            pos.Position = new System.Numerics.Vector2(position.x, position.y);

            var speed = asteroidInfo.Speed;
            var angle = Random.Range(0f, 360f);
            var velocity =
                new System.Numerics.Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) *
                speed;

            ref var vel = ref asteroidAspect.MoveSub.Velocity.Add(entity);
            vel.Velocity = velocity;

            ref var bounds = ref asteroidAspect.MoveSub.Bounds.Add(entity);
            bounds.Min = min;
            bounds.Max = max;

            ref var rad = ref asteroidAspect.Radius.Add(entity);
            rad.Value = asteroidInfo.Radius;

            ref var rot = ref asteroidAspect.Rotation.Add(entity);
            rot.Angle = Random.Range(0f, 360f);

            var go = pool.Count > 0
                ? TakeFromPool(new Vector2(pos.Position.X, pos.Position.Y), pool)
                : SpawnNew(m_parent.position, prefab);
            go.SetActive(true);

            var tr = go.transform;
            tr.position = position;

            ref var trRef = ref asteroidAspect.MoveSub.Transform.Add(entity);
            trRef.Transform = tr;

            m_activeAsteroids[entityId] = go;

            return entity;
        }


        public void Split(ProtoWorld world, ProtoEntity originalEntity, float x, float y)
        {
            var asteroidAspect = (AsteroidAspect)world.Aspect(typeof(AsteroidAspect));

            if (!asteroidAspect.Tag.Has(originalEntity)) return;

            var size = asteroidAspect.Tag.Get(originalEntity).AsteroidSize;

            if (size == AsteroidSize.Small)
            {
                //Destroy(originalEntity, asteroidAspect, world);
                return;
            }

            var info = size == AsteroidSize.Large ? m_mediumInfo : m_smallInfo;

            var count = Random.Range(2, 4);

            for (var i = 0; i < count; i++)
            {
                var offset = Random.insideUnitCircle * 1.5f;

                Create(world, x + offset.x, y + offset.y, info);
            }

            //Destroy(originalEntity, asteroidAspect, world);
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

            var size = aspect.Tag.Get(entity).AsteroidSize;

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

        private GameObject SpawnNew(Vector3 position, GameObject asteroid)
        {
            return Object.Instantiate(asteroid, position, Quaternion.identity, m_parent.transform);
        }

        private GameObject TakeFromPool(Vector2 position, Queue<GameObject> pool)
        {
            var gameObject = pool.Dequeue();
            gameObject.transform.position = position;
            gameObject.SetActive(true);
            return gameObject;
        }
    }
}