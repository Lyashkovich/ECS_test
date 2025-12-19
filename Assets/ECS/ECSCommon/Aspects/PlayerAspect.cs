using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.InputGroupSystem.Aspects;
using ECS.RunSystems.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class PlayerAspect : ProtoAspectInject
    {
        public readonly ProtoPool<PlayerTag> Tag;
        public readonly PlayerMoveAspect Move;
        public readonly PlayerInputAspect Input;
    }
}