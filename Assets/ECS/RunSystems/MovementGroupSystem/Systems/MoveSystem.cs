using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.MovementGroupSystem.Components;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;
using UnityEngine;

namespace ECS.RunSystems.MovementGroupSystem.Systems
{
    /// <summary>
    /// Система движения
    /// </summary>
    public class MoveSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private readonly ProtoIt m_moveIt = new(It.Inc<TransformRef>());

        [DI] private readonly ProtoIt m_bulletIt = new(It.Inc<BulletTag>());
        [DI] private readonly ProtoIt m_asteroidIt = new(It.Inc<AsteroidTag>());

        public void Run()
        {
            float dt = Time.deltaTime;

            foreach (var entity in m_moveIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(entity);
                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(entity);

                pos.Position += vel.Velocity * dt;
            }

            //объединить с m_moveIt
            foreach (var entity in m_bulletIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(entity);
                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(entity);

                pos.Position += vel.Velocity * dt;
            }

            foreach (var entity in m_asteroidIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(entity);
                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(entity);
                ref var rot = ref m_aspect.AsteroidAspect.Rotation.Get(entity);

                pos.Position += vel.Velocity * dt;
                rot.Angle += 90 * Time.deltaTime;
            }
        }
    }
}