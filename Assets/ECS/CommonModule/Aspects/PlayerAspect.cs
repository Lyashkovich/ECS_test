using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.InputModule.Aspects;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.PlayerShootModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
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