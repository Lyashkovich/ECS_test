using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.ECSCommon.EntityFactory
{
    /// <summary>
    /// Создает сущность игрока и добавляет на сущность компоненты
    /// </summary>
    public class PlayerFactory : IEntityFactory
    {
        private readonly GameObject m_playerPrefab;
        private readonly Transform m_parent;

        //TODO: Убрать хардкод
        private readonly System.Numerics.Vector2 min = new(-35, -20);
        private readonly System.Numerics.Vector2 max = new(35, 20);

        private GameObject m_playerGo;

        public PlayerFactory(GameObject playerPrefabView, Transform parent)
        {
            m_playerPrefab = playerPrefabView;
            m_parent = parent;
        }

        public ProtoEntity Create(ProtoWorld world)
        {
            var playerAspect = (PlayerAspect)world.Aspect(typeof(PlayerAspect));
            ref var playerTag = ref playerAspect.Tag.NewEntity(out ProtoEntity entity);
            ref var input = ref playerAspect.Input.Input.Add(entity);
            ref var position = ref playerAspect.Move.Move.Position.Add(entity);
            ref var rotation = ref playerAspect.Move.Rotation.Add(entity);
            ref var velocity = ref playerAspect.Move.Move.Velocity.Add(entity);
            ref var trRef = ref playerAspect.Move.Move.Transform.Add(entity);
            ref var radius = ref playerAspect.Radius.Add(entity);
            radius.Value = 2f;

            //TODO: ак будто бы нужно что-то более общее
            ref var bounds = ref playerAspect.Move.Move.Bounds.Add(entity);
            bounds.Min = min;
            bounds.Max = max;

            var unityVector2 = new Vector3(position.Position.X, position.Position.Y);

            m_playerGo = SpawnNew(unityVector2);
            m_playerGo.transform.position = unityVector2;

            trRef.Transform = m_playerGo.transform;

            return entity;
        }

        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            m_playerGo.SetActive(false);

            world.DelEntity(entity);
        }

        private GameObject SpawnNew(Vector2 position)
        {
            return Object.Instantiate(m_playerPrefab, position, Quaternion.identity, m_parent.transform);
        }
    }
}