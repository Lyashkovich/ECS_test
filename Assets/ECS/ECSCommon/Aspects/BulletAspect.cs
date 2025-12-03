using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.CollisionGroupSystem.Component;
using ECS.RunSystems.CollisionSystem.Component;
using ECS.RunSystems.DestroyGroupSystem.Component;
using ECS.RunSystems.LifetimeGroupSystem.Components;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class BulletAspect : ProtoAspectInject
    {
        public ProtoPool<BulletTag> BulletTag;
        public MoveAspect Move;
        public readonly ProtoPool<LifetimeComponent> Lifetime;
        public readonly ProtoPool<CollisionEvent> Collision;
        public readonly ProtoPool<DestroyEvent> Destroy;

        public readonly ProtoPool<RadiusComponent> Radius;
    }
}