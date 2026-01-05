using System;
using System.Collections.Generic;
using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECS.ECSCommon.EntityFactory
{
    public class RocketFactory: IEntityFactory
    {
        private readonly GameObject m_missilePrefab;
        private readonly Transform m_parent;

        private readonly Queue<GameObject> m_pool = new();
        private readonly Dictionary<int, GameObject> m_activeRockets = new();

        private const float MISSILE_SPEED = 100f;
        private const float MISSILE_TURN_SPEED = 120f;
        private const float MISSILE_RADIUS = 1f;

        public RocketFactory(GameObject missilePrefab, Transform parent, int prewarm = 10)
        {
            m_missilePrefab = missilePrefab;
            m_parent = parent;

            for (int i = 0; i < prewarm; i++)
            {
                GameObject go = Object.Instantiate(m_missilePrefab, m_parent);
                go.SetActive(false);
                m_pool.Enqueue(go);
            }
        }

        public ProtoEntity Create(ProtoWorld world, Vector2 position, float initialAngle, ProtoEntity targetPlayer)
        {
            var aspect = (RocketAspect)world.Aspect(typeof(RocketAspect));

            // GO из пула
            var go = m_pool.Count > 0 ? m_pool.Dequeue() : Object.Instantiate(m_missilePrefab, m_parent);
            go.SetActive(true);
            go.transform.position = new Vector3(position.x, position.y, 0f);

            // Сущность
            ref var tag = ref aspect.Tag.NewEntity(out var entity);
            var entityId = entity.GetHashCode();

            // Позиция
            ref var pos = ref aspect.Move.Position.Add(entity);
            pos.Position = new System.Numerics.Vector2(position.x, position.y);


            // Начальная скорость
            var forward = new Vector2((float)Math.Cos(initialAngle * Math.PI / 180f),
                (float)Math.Sin(initialAngle * Math.PI / 180f));
            ref var vel = ref aspect.Move.Velocity.Add(entity);

            vel.Velocity = new System.Numerics.Vector2(forward.x * MISSILE_SPEED, forward.y * MISSILE_SPEED);

            // Угол
            ref var rot = ref aspect.Rotate.Add(entity);
            rot.Angle = initialAngle;

            // Наведение
            ref var homing = ref aspect.Rocket.Add(entity);
            homing.TargetEntity = targetPlayer;
            homing.TurnSpeed = MISSILE_TURN_SPEED;
            homing.Speed = MISSILE_SPEED;

            // Радиус для коллизий
            ref var radius = ref aspect.Radius.Add(entity);
            radius.Value = MISSILE_RADIUS;


            // TransformRef
            ref var trRef = ref aspect.Transform.Add(entity);
            trRef.Transform = go.transform;

            // Сохраняем для пулинга
            m_activeRockets[entityId] = go;

            return entity;
        }

        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            var entityId = entity.GetHashCode();

            if (!m_activeRockets.TryGetValue(entityId, out GameObject go))
            {
                world.DelEntity(entity);
                return;
            }

            m_activeRockets.Remove(entityId);

            go.SetActive(false);
            m_pool.Enqueue(go);

            world.DelEntity(entity);
        }

        public ProtoEntity Create(ProtoWorld world)
        {
            throw new NotImplementedException();
        }
    }
}