using ECS.RunSystems.MovementModule.Aspect;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    // TODO: применить DI
    // TODO: перераспределить компоненты в аспектах
    public class GameRootAspect : ProtoAspectInject
    {
        //General
        public readonly GameFlowAspect GameFlowAspect;

        //Player
        public readonly PlayerAspect PlayerAspect;

        //Obstacles
        public readonly AsteroidAspect AsteroidAspect;

        public readonly RocketAspect RocketAspect;

        //Common
        public readonly MoveSubAspect MoveSubAspect;

        //Weapons
        public readonly BulletAspect BulletAspect;

        public readonly SuperBeamAspect SuperBeam;
    }
}