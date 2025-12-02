using ECS.MovementGroupSystem.Components;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Аспект простого равномерного, прямолинейного движения сущности
    /// </summary>
    public class MoveAspect : ProtoAspectInject
    {
        public ProtoPool<PositionComponent> Position;
        public ProtoPool<VelocityComponent> Velocity;
    }
}