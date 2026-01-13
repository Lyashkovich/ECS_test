using ECS.RunSystems.MovementModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;

namespace ECS.RunSystems.MovementModule.Aspect
{
    /// <summary>
    /// Аспект простого равномерного, прямолинейного движения сущности
    /// </summary>
    public class MoveSubAspect : ProtoAspectInject
    {
        public ProtoPool<TransformRef> Transform;
        public ProtoPool<PositionComponent> Position;
        public ProtoPool<VelocityComponent> Velocity;
        public ProtoPool<BoundsSizeComponent> Bounds;
    }
}