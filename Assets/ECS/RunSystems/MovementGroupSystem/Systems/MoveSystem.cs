using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.CommonComponents.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.MovementGroupSystem.Systems
{
    /// <summary>
    /// Система движения
    /// </summary>
    public class MoveSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private readonly ProtoIt moveIt = new(It.Inc<PlayerTag, BulletTag, AsteroidTag>());

        public void Run()
        {
            float dt = Time.deltaTime;

            foreach (var variable in moveIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(variable);
                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(variable);

                pos.Position += vel.Velocity * dt;
            }
        }
    }
}