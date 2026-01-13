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
        [DI] private TimeService timeService;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeamAspect.IsActive)
            {
                ref var duration = ref m_aspect.SuperBeamAspect.Duration.Get(beamE);
                duration.Duration -= timeService.DeltaTime;

                if (duration.Duration <= 0f)
                {
                    m_aspect.SuperBeamAspect.IsActive.Del(beamE);
                    m_aspect.SuperBeamAspect.DestroyRequest.Add(beamE);
                }
            }
        }
    }
}