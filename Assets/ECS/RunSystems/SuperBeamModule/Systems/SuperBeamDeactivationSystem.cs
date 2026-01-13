using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.SuperBeamModule.Systems
{
    public class SuperBeamDeactivationSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private BeamService m_beamService;
        [DI] private DeltaTimeService m_deltaTimeService;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeam.IsActive)
            {
                ref var duration = ref m_aspect.SuperBeam.Duration.Get(beamE);
                duration.Duration -= m_deltaTimeService.DeltaTime;

                if (duration.Duration <= 0f)
                {
                    m_aspect.SuperBeam.IsActive.Del(beamE);
                    m_aspect.SuperBeam.DestroyRequest.Add(beamE);
                }
            }
        }
    }
}