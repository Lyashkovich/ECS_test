using System;
using System.Collections.Generic;
using ECS.ECSCommon.Aspects;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECS.ECSCommon.EntityFactory
{
    //TODO: доделать
    public class BulletFactory : IEntityFactory
    {
        private readonly GameObject m_bullet;
        private readonly Transform m_parent;

        //TODO: вынести в конфиг
        private const float BulletSpeed = 50f;
        private const float BulletOffset = 3f;
        private const float BulletLifetime = 2f;

        private readonly Queue<GameObject> m_pool = new();
        private readonly Dictionary<int, GameObject> m_activeBullets = new();

        public BulletFactory(GameObject bulletPrefab, Transform parent, int prewarm = 20)
        {
            m_bullet = bulletPrefab;
            m_parent = parent;

            PrewarmPool(m_pool, m_bullet, prewarm);
        }

        private void PrewarmPool(Queue<GameObject> pool, GameObject prefab, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var go = Object.Instantiate(prefab, m_parent);
                go.SetActive(false);
                pool.Enqueue(go);
            }
        }

        public ProtoEntity Create(ProtoWorld world)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Создаёт пулю из позиции и угла игрока + привязывает визуал
        /// </summary>
        public ProtoEntity Create(ProtoWorld world, ref PositionComponent playerPos, ref RotationComponent playerRot)
        {
            var bulletAspect = (BulletAspect)world.Aspect(typeof(BulletAspect));

            ref var tag = ref bulletAspect.BulletTag.NewEntity(out var entity);
            var entityId = entity.GetHashCode();

            var radians = playerRot.Angle * Mathf.Deg2Rad;
            var forward = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            ref var pos = ref bulletAspect.Move.Position.Add(entity);
            pos.Position = playerPos.Position + forward * BulletOffset;

            ref var vel = ref bulletAspect.Move.Velocity.Add(entity);
            vel.Velocity = forward * BulletSpeed;

            ref var life = ref bulletAspect.Lifetime.Add(entity);
            life.Value = BulletLifetime;

            ref var rad = ref bulletAspect.Radius.Add(entity);
            rad.Value = 1f;

            // спавним и связываем по ID
            var bulletGo = m_pool.Count > 0 ? TakeFromPool(pos.Position) : SpawnNew(pos.Position);
            bulletGo.transform.position = pos.Position;
            m_activeBullets[entityId] = bulletGo;

            var tr = bulletGo.transform;

            ref var trRef = ref bulletAspect.Move.Transform.Add(entity);
            trRef.Transform = tr;

            tr.position = pos.Position;
            var angles = tr.eulerAngles;
            angles.z = playerRot.Angle;
            tr.eulerAngles = angles;

            return entity;
        }


        /// <summary>
        /// Вызывается из DestroySystem при удалении пули
        /// </summary>
        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            int entityId = entity.GetHashCode();

            if (!m_activeBullets.TryGetValue(entityId, out GameObject bulletGo))
            {
                // Если по какой-то причине не нашли — просто удаляем сущность
                UnityEngine.Debug.LogError(entity.GetHashCode());

                world.DelEntity(entity);
                return;
            }

            m_activeBullets.Remove(entityId);

            bulletGo.SetActive(false);
            m_pool.Enqueue(bulletGo);

            UnityEngine.Debug.LogError(entity.GetHashCode());
            world.DelEntity(entity);
        }

        private GameObject SpawnNew(Vector3 position)
        {
            return Object.Instantiate(m_bullet, position, Quaternion.identity, m_parent.transform);
        }

        private GameObject TakeFromPool(Vector3 position)
        {
            var gameObject = m_pool.Dequeue();
            gameObject.transform.position = position;
            gameObject.SetActive(true);
            return gameObject;
        }
    }
}