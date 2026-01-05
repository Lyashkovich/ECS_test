using ECS.ECSCommon.Components.TagComponents;
using ECS.RunSystems.CollisionGroupSystem.Component;
using ECS.RunSystems.DestroyGroupSystem.Component;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class AsteroidAspect : ProtoAspectInject
    {
        public MoveAspect Move;

        public ProtoPool<AsteroidTag> AsteroidsTag;
        public ProtoPool<RotationComponent> Rotation;

        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
    }
}