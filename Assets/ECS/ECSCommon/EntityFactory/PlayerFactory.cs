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
        private GameObject m_player;

        public PlayerFactory(GameObject playerView)
        {
            m_player = playerView;
        }

        public ProtoEntity Create(ProtoWorld world)
        {
            //Навешивание компонентов
            var playerAspect = (PlayerAspect)world.Aspect(typeof(PlayerAspect));
            ref var playerTag = ref playerAspect.Tag.NewEntity(out ProtoEntity entity);
            ref var input = ref playerAspect.Input.Input.Add(entity);
            ref var position = ref playerAspect.Move.Move.Position.Add(entity);
            ref var rotation = ref playerAspect.Move.Rotation.Add(entity);
            ref var velocity = ref playerAspect.Move.Move.Velocity.Add(entity);
            ref var trRef = ref playerAspect.Move.Move.Transform.Add(entity);

            //Инициализация компонентов
            trRef.Transform = m_player.transform;

            return entity;
        }
    }
}