using ECS.ECSCommon.Aspects;
using ECS.RunSystems.MovementGroupSystem.Components;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamActivationSystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;
        [DI] PlayerInfoService m_infoService;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;
            var beamAspect = m_aspect.SuperBeam;

            foreach (var playerE in playerAspect.Input.BeamFireRequest)
            {
                // Удаляем событие
                playerAspect.Input.BeamFireRequest.Del(playerE);

                // Получаем данные корабля
                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);

                CreateAndInitBeam(beamAspect, ref playerRot);
            }
        }

        private void CreateAndInitBeam(SuperBeamAspect beamAspect, ref RotationComponent playerRot)
        {
            //Создаем сущность луча
            beamAspect.Tag.NewEntity(out var beamE);

            //Задаем настройки
            beamAspect.Direction.Add(beamE);
            ref var dir = ref beamAspect.Direction.Get(beamE);
            dir.Angle = playerRot.Angle;
            dir.Length = m_infoService.PlayerInfo.BeamLength.Value;

            ref var duration = ref beamAspect.Duration.Add(beamE);
            duration.Duration = m_infoService.PlayerInfo.BeamActiveDuration.Value;

            // Активируем луч
            beamAspect.IsActive.Add(beamE);

            // Запускаем кулдаун
            ref var cooldown = ref beamAspect.Cooldown.Add(beamE);
            cooldown.Cooldown = m_infoService.PlayerInfo.BeamCooldown.Value;
        }
    }
}