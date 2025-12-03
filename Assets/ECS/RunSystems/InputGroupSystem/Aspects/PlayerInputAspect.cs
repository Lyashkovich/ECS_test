using ECS.RunSystems.InputGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.InputGroupSystem.Aspects
{
    public class PlayerInputAspect : ProtoAspectInject
    {
        public ProtoPool<PlayerInputComponent> Input;
        public readonly ProtoPool<FireRequestEvent> FireRequest;
    }
}