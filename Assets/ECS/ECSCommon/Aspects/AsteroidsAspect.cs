using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class AsteroidAspect : ProtoAspectInject
    {
        public ProtoPool<AsteroidTag> AsteroidsTag;
        public MoveAspect Move;
    }
}