using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.Components.TagComponents;
using ECS.RunSystems.MovementGroupSystem.Components;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamActivationSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private PlayerInfoService m_infoService;
        [DI] private BeamService m_beamService;
        [DI] private ProtoWorld m_world;


        [DI] private ProtoIt m_beamIt = new(new[] { typeof(SuperBeamTag) });


        public void Init(IProtoSystems systems)
        {
            m_beamIt.Init(m_world);
        }

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;
            var entitiesCount = m_beamIt.LenSlow();
            var superBeamIsAlreadyActive = entitiesCount > 0;

            foreach (var playerE in playerAspect.Input.BeamFireRequest)
            {
                playerAspect.Input.BeamFireRequest.Del(playerE);

                // создавать луч только когда прошел кулдаун
                if (superBeamIsAlreadyActive)
                {
                    continue;
                }

                m_beamService.BeamFactory.CreateBeam(m_world, playerE,
                    m_infoService.PlayerInfo.BeamLength.Value,
                    m_infoService.PlayerInfo.BeamActiveDuration.Value,
                    m_infoService.PlayerInfo.BeamCooldown.Value
                );
            }
        }
    }
}