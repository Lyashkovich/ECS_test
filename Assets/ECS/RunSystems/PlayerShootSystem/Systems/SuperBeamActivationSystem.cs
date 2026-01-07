using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamActivationSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private PlayerInfoService m_infoService;
        [DI] private BeamService m_beamService;
        [DI] private ProtoWorld m_world;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Tag)
            {
                // создавать луч только когда прошел кулдаун
                if (playerAspect.Input.BeamFireRequest.Has(playerE))
                {
                    playerAspect.Input.BeamFireRequest.Del(playerE);

                    if (!playerAspect.BeamCooldown.Has(playerE))
                    {
                        m_beamService.BeamFactory.CreateBeam(m_world, playerE,
                            m_infoService.PlayerInfo.BeamLength.Value,
                            m_infoService.PlayerInfo.BeamActiveDuration.Value
                        );

                        ref var cooldown = ref m_aspect.PlayerAspect.BeamCooldown.Add(playerE);
                        cooldown.Cooldown = m_infoService.PlayerInfo.BeamCooldown.Value;
                    }
                }
            }
        }
    }
}