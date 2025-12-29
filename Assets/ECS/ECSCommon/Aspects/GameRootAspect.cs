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

        //Asteroids
        public readonly AsteroidAspect AsteroidAspect;

        //Common
        public readonly MoveAspect MoveAspect;

        //Weapons
        public readonly BulletAspect BulletAspect;
        public readonly SuperBeamAspect SuperBeam;
    }
}