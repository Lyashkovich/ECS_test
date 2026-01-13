using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.MovementModule.Components;
using ECS.RunSystems.RocketModule.Components;
using ECS.RunSystems.ScoreModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class RocketAspect : ProtoAspectInject
    {
        public ProtoPool<RocketTag> Tag;

        public readonly ProtoPool<RotationComponent> Rotate;
        public readonly ProtoPool<RocketComponent> Rocket;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
        public readonly ProtoPool<ScoreComponent> Score;

        public readonly MoveSubAspect MoveSub;
    }
}