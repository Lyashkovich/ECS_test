using ECS.ECSCommon.Aspects;
using ECS.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.ECSCommon.EntityFactory
{
    /// <summary>
    /// Создает сущность игрока и добавляет на сущность компоненты
    /// </summary>
    public class PlayerFactory : IEntityFactory
    {
        public ProtoEntity Create(ProtoWorld world)
        {
            var playerAspect = (PlayerAspect)world.Aspect(typeof(PlayerAspect));

            ref var playerTag = ref playerAspect.PlayerTag.NewEntity(out ProtoEntity entity);

            ref var rotation = ref playerAspect.PlayerMove.Rotation.Add(entity);
            rotation.Rotation = Vector3.zero;
            ref var position = ref playerAspect.PlayerMove.Move.Position.Add(entity);
            position.Position = Vector3.zero;
            ref var velocity = ref playerAspect.PlayerMove.Move.Velocity.Add(entity);
            velocity.Velocity = Vector3.zero;


            return entity;
        }
    }
}