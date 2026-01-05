using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamDestroySystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private BeamService m_beamService;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeam.DestroyRequest)
            {
                m_beamService.BeamFactory.Destroy(beamE, m_world);
            }
        }
    }
}