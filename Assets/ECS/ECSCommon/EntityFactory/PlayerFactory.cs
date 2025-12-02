using ECS.ECSCommon.Aspects;
using ECS.MovementGroupSystem.Aspect;
using ECS.UnityIntegration.Component;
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

            ref var playerTag = ref playerAspect.Tag.NewEntity(out ProtoEntity entity);
            ref var input = ref playerAspect.Input.Input.Add(entity);

            ref var position = ref playerAspect.Move.Move.Position.Add(entity);
            ref var rotation = ref playerAspect.Move.Rotation.Add(entity);
            ref var velocity = ref playerAspect.Move.Move.Velocity.Add(entity);


            return entity;
        }
    }
}