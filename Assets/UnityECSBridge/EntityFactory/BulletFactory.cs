using System.Collections.Generic;
using Configs.BulletConfig;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.MovementModule.Components;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityECSBridge.EntityFactory
{
    public class BulletFactory : IEntityFactory
    {
        private readonly GameObject m_bullet;
        private readonly Transform m_parent;

        private readonly float bulletSpeed;
        private readonly float bulletOffset;
        private readonly float bulletLifetime;

        private readonly Queue<GameObject> m_pool = new();
        private readonly Dictionary<int, GameObject> m_activeBullets = new();

        public BulletFactory(GameObject bulletPrefab, Transform parent, BulletInfo bulletInfo, int prewarm = 20)
        {
            m_bullet = bulletPrefab;
            m_parent = parent;

            bulletSpeed = bulletInfo.BulletSpeed;
            bulletOffset = bulletInfo.BulletOffset;
            bulletLifetime = bulletInfo.BulletLifetime;

            PrewarmPool(m_pool, m_bullet, prewarm);
        }

        /// <summary>
        /// Создаёт пулю из позиции и угла игрока + привязывает визуал
        /// </summary>
        public void Create(ProtoWorld world, ref PositionComponent playerPos, ref RotationComponent playerRot)
        {
            var bulletAspect = (BulletAspect)world.Aspect(typeof(BulletAspect));

            bulletAspect.BulletTag.NewEntity(out var entity);
            var entityId = entity.GetHashCode();

            var radians = playerRot.Angle * Mathf.Deg2Rad;
            var forward = new System.Numerics.Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            ref var pos = ref bulletAspect.MoveSub.Position.Add(entity);
            pos.Position = playerPos.Position + forward * bulletOffset;

            ref var vel = ref bulletAspect.MoveSub.Velocity.Add(entity);
            vel.Velocity = forward * bulletSpeed;

            ref var life = ref bulletAspect.Lifetime.Add(entity);
            life.Value = bulletLifetime;

            ref var rad = ref bulletAspect.Radius.Add(entity);
            rad.Value = 1f;

            var position = new Vector2(pos.Position.X, pos.Position.Y);

            var bulletGo = m_pool.Count > 0 ? TakeFromPool(position) : SpawnNew(position);
            bulletGo.transform.position = new Vector2(pos.Position.X, pos.Position.Y);
            m_activeBullets[entityId] = bulletGo;

            var tr = bulletGo.transform;

            ref var trRef = ref bulletAspect.MoveSub.Transform.Add(entity);
            trRef.Transform = tr;

            tr.position = position;
            var angles = tr.eulerAngles;
            angles.z = playerRot.Angle;
            tr.eulerAngles = angles;
        }


        /// <summary>
        /// Вызывается из DestroySystem при удалении пули
        /// </summary>
        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            var entityId = entity.GetHashCode();

            if (!m_activeBullets.TryGetValue(entityId, out var bulletGo))
            {
                world.DelEntity(entity);
                return;
            }

            m_activeBullets.Remove(entityId);

            bulletGo.SetActive(false);
            m_pool.Enqueue(bulletGo);

            world.DelEntity(entity);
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

        private GameObject SpawnNew(Vector2 position)
        {
            return Object.Instantiate(m_bullet, position, Quaternion.identity, m_parent.transform);
        }

        private GameObject TakeFromPool(Vector2 position)
        {
            var gameObject = m_pool.Dequeue();
            gameObject.transform.position = position;
            gameObject.SetActive(true);
            return gameObject;
        }
    }
}