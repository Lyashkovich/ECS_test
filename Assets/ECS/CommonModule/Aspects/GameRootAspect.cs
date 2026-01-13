using ECS.RunSystems.MovementModule.Aspect;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class GameRootAspect : ProtoAspectInject
    {
        public readonly SuperBeamAspect SuperBeamAspect;
        public readonly GameFlowAspect GameFlowAspect;
        public readonly AsteroidAspect AsteroidAspect;
        public readonly MoveSubAspect MoveSubAspect;
        public readonly PlayerAspect PlayerAspect;
        public readonly RocketAspect RocketAspect;
        public readonly BulletAspect BulletAspect;
    }
}