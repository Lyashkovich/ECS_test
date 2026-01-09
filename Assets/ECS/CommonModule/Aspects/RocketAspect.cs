using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.MovementModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class RocketAspect : ProtoAspectInject
    {
        public ProtoPool<RocketTag> Tag;

        public readonly ProtoPool<RocketComponent> Rocket;
        public readonly MoveAspect Move;
        public readonly ProtoPool<RotationComponent> Rotate;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
    }

    public struct RocketComponent
    {
        public ProtoEntity TargetEntity;
        public float TurnSpeed;
        public float Speed;
    }
}