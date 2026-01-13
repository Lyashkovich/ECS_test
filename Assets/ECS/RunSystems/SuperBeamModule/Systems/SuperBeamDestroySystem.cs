using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.SuperBeamModule.Systems
{
    public class SuperBeamDestroySystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private BeamService m_beamService;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeamAspect.DestroyRequest)
            {
                m_beamService.BeamFactory.Destroy(beamE, m_world);
            }
        }
    }
}