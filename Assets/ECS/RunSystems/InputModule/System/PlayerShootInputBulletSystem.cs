using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.InputModule.System
{
    /// <summary>
    /// Система создает пули по fire еквесту от игрока
    /// </summary>
    public class PlayerShootInputBulletSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;
        [DI] private BulletService m_bulletService;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Input.FireRequest)
            {
                ref var playerPos = ref playerAspect.Move.MoveSub.Position.Get(playerE);
                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);

                m_bulletService.BulletFactory.Create(m_protoWorld, ref playerPos, ref playerRot);
                playerAspect.Input.FireRequest.Del(playerE);
            }
        }
    }
}