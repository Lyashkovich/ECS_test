using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;

namespace ECS.RunSystems.MovementModule.Systems
{
    /// <summary>
    /// Система движения
    /// </summary>
    public class MoveSystem : IProtoRunSystem
    {
        private const int ASTEROID_TURN_SPEED_MODIFICATOR = 90;

        [DI] private GameRootAspect m_aspect;
        [DI] private DeltaTimeService m_deltaTimeService;

        [DI] private readonly ProtoIt m_moveIt = new(It.Inc<TransformRef>());

        [DI] private readonly ProtoIt m_asteroidIt = new(It.Inc<AsteroidTag>());

        public void Run()
        {
            var dt = m_deltaTimeService.DeltaTime;

            foreach (var entity in m_moveIt)
            {
                ref var pos = ref m_aspect.MoveSubAspect.Position.Get(entity);
                ref var vel = ref m_aspect.MoveSubAspect.Velocity.Get(entity);

                pos.Position += vel.Velocity * dt;
            }

            //Note: астероиды отдельно, так как они имеют свою логику вращения
            foreach (var entity in m_asteroidIt)
            {
                ref var rot = ref m_aspect.AsteroidAspect.Rotation.Get(entity);

                rot.Angle += ASTEROID_TURN_SPEED_MODIFICATOR * m_deltaTimeService.DeltaTime;
            }
        }
    }
}