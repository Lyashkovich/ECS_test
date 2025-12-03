using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.CommonComponents
{
    /// <summary>
    /// Контейнер Аспектов
    /// </summary>
    public class GameRootAspect : ProtoAspectInject
    {
        public readonly ProtoWorld World;
        public readonly ProtoPool<BulletTag> BulletTag;
        public readonly ProtoPool<AsteroidTag> AsteroidTag;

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