using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.LifetimeModule.Components;
using ECS.RunSystems.MovementModule.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class BulletAspect : ProtoAspectInject
    {
        public ProtoPool<BulletTag> BulletTag;

        public readonly ProtoPool<LifetimeComponent> Lifetime;
        public readonly ProtoPool<CollisionEvent> Collision;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<DestroyEvent> Destroy;
        public MoveSubAspect MoveSub;
    }
}