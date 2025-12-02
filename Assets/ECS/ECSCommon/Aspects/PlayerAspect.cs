using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class PlayerAspect : ProtoAspectInject
    {
        public readonly ProtoPool<PlayerTag> PlayerTag;
        public readonly PlayerMoveAspect PlayerMove;
    }
}