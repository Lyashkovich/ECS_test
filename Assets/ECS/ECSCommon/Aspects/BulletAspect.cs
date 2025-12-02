using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class BulletAspect : ProtoAspectInject
    {
        public ProtoPool<BulletTag> BulletTag;
        public MoveAspect Move;
    }
}