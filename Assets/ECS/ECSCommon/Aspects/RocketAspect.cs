using ECS.ECSCommon.Components.TagComponents;
using ECS.RunSystems.CollisionGroupSystem.Component;
using ECS.RunSystems.DestroyGroupSystem.Component;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;

namespace ECS.ECSCommon.Aspects
{
    public class RocketAspect : ProtoAspectInject
    {
        public ProtoPool<RocketTag> Tag;

        public readonly ProtoPool<RocketComponent> Rocket;
        public readonly MoveAspect Move;
        public readonly ProtoPool<RotationComponent> Rotate;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
        public readonly ProtoPool<TransformRef> Transform;
    }

    public struct RocketComponent
    {
        public ProtoEntity TargetEntity;
        public float TurnSpeed;
        public float Speed;
    }
}