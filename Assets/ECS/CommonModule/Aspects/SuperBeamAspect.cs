using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.SuperBeamModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class SuperBeamAspect : ProtoAspectInject
    {
        public ProtoPool<SuperBeamTag> Tag;

        public ProtoPool<BeamDestroyComponent> DestroyRequest;
        public ProtoPool<BeamDirectionComponent> Direction;
        public ProtoPool<BeamIsActiveComponent> IsActive;
        public ProtoPool<BeamDurationComponent> Duration;
        public ProtoPool<BeamOwnerComponent> Owner;
    }
}