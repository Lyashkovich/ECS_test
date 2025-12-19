using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class PlayerShootSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;

        private readonly BulletFactory m_bulletFactory;

        public PlayerShootSystem(BulletFactory bulletFactory)
        {
            m_bulletFactory = bulletFactory;
        }

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Input.FireRequest)
            {
                ref var playerPos = ref playerAspect.Move.Move.Position.Get(playerE);
                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);

                var bullet = m_bulletFactory.Create(m_protoWorld, ref playerPos, ref playerRot);
                playerAspect.Input.FireRequest.Del(playerE);
            }
        }
    }
}