using ECS.RunSystems.InputModule.Components;
using ECS.RunSystems.PlayerShootModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.InputModule.Aspects
{
    public class PlayerInputSubAspect : ProtoAspectInject
    {
        public ProtoPool<PlayerInputComponent> Input;
        public ProtoPool<FireRequestEvent> FireRequest;
        public ProtoPool<FireBeamRequestEvent> BeamFireRequest;
    }
}