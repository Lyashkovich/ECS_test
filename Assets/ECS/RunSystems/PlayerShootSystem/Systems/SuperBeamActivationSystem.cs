using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamActivationSystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;
        [DI] PlayerInfoService m_infoService;
        [DI] BeamService m_beamService;
        [DI] ProtoWorld m_world;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Input.BeamFireRequest)
            {
                // Удаляем событие
                playerAspect.Input.BeamFireRequest.Del(playerE);

                // Получаем данные корабля
                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);

                ref var playerTransform = ref playerAspect.Move.Move.Transform.Get(playerE);

                m_beamService.BeamFactory.CreateBeam(playerTransform.Transform,
                    m_world, playerE, playerRot.Angle,
                    m_infoService.PlayerInfo.BeamLength.Value,
                    m_infoService.PlayerInfo.BeamActiveDuration.Value,
                    m_infoService.PlayerInfo.BeamCooldown.Value
                );
            }
        }
    }
}