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
        private readonly GameObject m_player;
        private readonly Transform m_parent;

        //TODO: Убрать хардкод
        private readonly Vector2 min = new Vector2(-35, -20);
        private readonly Vector2 max = new Vector2(35, 20);

        public PlayerFactory(GameObject playerView, Transform parent)
        {
            m_player = playerView;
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

            var playerGo = SpawnNew(position.Position);
            playerGo.transform.position = position.Position;

            trRef.Transform = playerGo.transform;

            return entity;
        }

        private GameObject SpawnNew(Vector3 position)
        {
            return Object.Instantiate(m_player, position, Quaternion.identity, m_parent.transform);
        }
    }
}