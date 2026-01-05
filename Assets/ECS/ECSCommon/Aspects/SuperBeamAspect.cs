using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.PlayerShootSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class SuperBeamAspect : ProtoAspectInject
    {
        public ProtoPool<SuperBeamTag> Tag;
        public ProtoPool<BeamOwnerComponent> Owner;
        public ProtoPool<BeamDirectionComponent> Direction;
        public ProtoPool<BeamIsActiveComponent> IsActive;
        public ProtoPool<BeamCooldownComponent> Cooldown;
        public ProtoPool<BeamDurationComponent> Duration;
        public ProtoPool<BeamDestroyComponent> DestroyRequest;
    }
}