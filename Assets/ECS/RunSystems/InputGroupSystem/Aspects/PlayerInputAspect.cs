using ECS.RunSystems.InputGroupSystem.Components;
using ECS.RunSystems.PlayerShootSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.InputGroupSystem.Aspects
{
    public class PlayerInputAspect : ProtoAspectInject
    {
        public ProtoPool<PlayerInputComponent> Input;
        public ProtoPool<FireRequestEvent> FireRequest;
        public ProtoPool<FireBeamRequestEvent> BeamFireRequest;
    }
}