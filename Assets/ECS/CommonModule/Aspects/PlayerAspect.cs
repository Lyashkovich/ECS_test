using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.CollisionModule.Component;
using ECS.RunSystems.DestroyModule.Component;
using ECS.RunSystems.InputModule.Aspects;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.PlayerShootModule.Components;
using ECS.RunSystems.ScoreModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class PlayerAspect : ProtoAspectInject
    {
        public readonly ProtoPool<PlayerTag> Tag;

        public readonly PlayerMoveSubAspect Move;
        public readonly PlayerInputSubAspect Input;

        public readonly ProtoPool<CollisionEvent> Collision;
        public readonly ProtoPool<RadiusComponent> Radius;
        public readonly ProtoPool<BeamCooldownComponent> BeamCooldown;
        public readonly ProtoPool<DestroyEvent> Destroy;

        public readonly ProtoPool<PlayerLifeCountComponent> CurrentHealth;
        public readonly ProtoPool<PlayerCurrentScore> CurrentScore;
    }
}