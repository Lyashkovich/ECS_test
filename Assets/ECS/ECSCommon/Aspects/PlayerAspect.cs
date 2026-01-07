using ECS.ECSCommon.Components.TagComponents;
using ECS.RunSystems.CollisionGroupSystem.Component;
using ECS.RunSystems.CollisionSystem.Component;
using ECS.RunSystems.DestroyGroupSystem.Component;
using ECS.RunSystems.InputGroupSystem.Aspects;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using ECS.RunSystems.PlayerShootSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class PlayerAspect : ProtoAspectInject
    {
        public readonly ProtoPool<PlayerTag> Tag;
        public readonly PlayerMoveAspect Move;
        public readonly PlayerInputAspect Input;
        public readonly ProtoPool<CollisionEvent> Collision;
        public readonly ProtoPool<RadiusComponent> Radius;

        public readonly ProtoPool<BeamCooldownComponent> BeamCooldown;

        //заменить на потерю жизни и проигрыш
        public readonly ProtoPool<DestroyEvent> Destroy;
    }
}