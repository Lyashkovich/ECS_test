using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.ECSCommon.Components;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    /// <summary>
    /// Контейнер Аспектов
    /// </summary>

    // TODO: применить DI
    // TODO: перераспределить компоненты в аспектах
    public class GameRootAspect : ProtoAspectInject
    {
        public readonly ProtoWorld World;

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