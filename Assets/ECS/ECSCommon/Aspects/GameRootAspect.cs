using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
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
        public readonly MoveAspect MoveAspect;

        //Weapons
        public readonly BulletAspect BulletAspect;

        public readonly SuperBeamAspect SuperBeam;
    }
}