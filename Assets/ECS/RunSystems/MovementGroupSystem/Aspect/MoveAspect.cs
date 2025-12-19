using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;

namespace ECS.RunSystems.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Аспект простого равномерного, прямолинейного движения сущности
    /// </summary>
    public class MoveAspect : ProtoAspectInject
    {
        public ProtoPool<TransformRef> Transform;
        public ProtoPool<PositionComponent> Position;
        public ProtoPool<VelocityComponent> Velocity;
        public ProtoPool<BoundsSizeComponent> Bounds;
    }
}