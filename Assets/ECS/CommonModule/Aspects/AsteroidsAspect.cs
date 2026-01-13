using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.MovementModule.Components;
using ECS.RunSystems.ScoreModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class AsteroidAspect : ProtoAspectInject
    {
        public readonly ProtoPool<AsteroidTag> Tag;

        public readonly ProtoPool<RotationComponent> Rotation;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
        public readonly ProtoPool<ScoreComponent> Score;

        public readonly MoveSubAspect MoveSub;
    }
}