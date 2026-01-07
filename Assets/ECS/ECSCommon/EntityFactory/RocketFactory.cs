using System;
using System.Collections.Generic;
using Configs.RocketConfig;
using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;
using Vector2 = System.Numerics.Vector2;


namespace ECS.ECSCommon.EntityFactory
{
    public class RocketFactory : IEntityFactory
    {
        private readonly GameObject m_missilePrefab;
        private readonly Transform m_parent;

        private readonly Queue<GameObject> m_pool = new();
        private readonly Dictionary<int, GameObject> m_activeRockets = new();


        public RocketFactory(GameObject missilePrefab, Transform parent, int prewarm = 10)
        {
            m_missilePrefab = missilePrefab;
            m_parent = parent;

            for (var i = 0; i < prewarm; i++)
            {
                var go = Object.Instantiate(m_missilePrefab, m_parent);
                go.SetActive(false);
                m_pool.Enqueue(go);
            }
        }

        public ProtoEntity Create(ProtoWorld world, Vector2 position, float initialAngle, ProtoEntity targetPlayer,
            RocketInfo rocketInfo)
        {
            var aspect = (RocketAspect)world.Aspect(typeof(RocketAspect));

            // GO из пула
            var go = m_pool.Count > 0 ? m_pool.Dequeue() : Object.Instantiate(m_missilePrefab, m_parent);
            go.SetActive(true);
            go.transform.position = new Vector3(position.X, position.Y, 0f);

            // Сущность
            ref var tag = ref aspect.Tag.NewEntity(out var entity);
            var entityId = entity.GetHashCode();

            // Позиция
            ref var pos = ref aspect.Move.Position.Add(entity);
            pos.Position = new Vector2(position.X, position.Y);


            // Начальная скорость
            var forward = new Vector2((float)Math.Cos(initialAngle * Math.PI / 180f),
                (float)Math.Sin(initialAngle * Math.PI / 180f));
            ref var vel = ref aspect.Move.Velocity.Add(entity);

            vel.Velocity = new Vector2(forward.X * rocketInfo.Speed,
                forward.Y * rocketInfo.Speed);

            // Угол
            ref var rot = ref aspect.Rotate.Add(entity);
            rot.Angle = initialAngle;

            // Наведение
            ref var rocket = ref aspect.Rocket.Add(entity);
            rocket.TargetEntity = targetPlayer;
            rocket.TurnSpeed = rocketInfo.TurnSpeed;
            rocket.Speed = rocketInfo.Speed;

            // Радиус для коллизий
            ref var radius = ref aspect.Radius.Add(entity);
            radius.Value = rocketInfo.Radius;

            // TransformRef
            ref var trRef = ref aspect.Move.Transform.Add(entity);
            trRef.Transform = go.transform;

            // Сохраняем для пулинга
            m_activeRockets[entityId] = go;

            return entity;
        }

        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            var entityId = entity.GetHashCode();

            if (!m_activeRockets.TryGetValue(entityId, out var go))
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