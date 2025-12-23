using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    // TODO: применить DI
    // TODO: перераспределить компоненты в аспектах
    public class GameRootAspect : ProtoAspectInject
    {
        public readonly GameFlowAspect GameFlowAspect;

        //Player
        public readonly PlayerAspect PlayerAspect;

        //Bullets
        public readonly BulletAspect BulletAspect;

        //Asteroids
        public readonly AsteroidAspect AsteroidAspect;

        //Common
        public readonly MoveAspect MoveAspect;
    }
}