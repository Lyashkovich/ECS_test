using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.DestroyGroupSystem
{
    public class PlayerLiveCheckerSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        private const int START_LIVES = 3;

        private int m_currentLives;

        public void Init(IProtoSystems systems)
        {
            m_currentLives = START_LIVES;
        }

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Collision)
            {
                // Столкновение произошло

                m_currentLives--;

                if (m_currentLives > 0)
                {
                    //TODO: добавить обработку
                    Debug.LogError($" Столкновение! -1 жизнь. Осталось: {m_currentLives}");
                }
                else
                {
                    Debug.LogError(" Жизней больше нет! Игрок уничтожен.");
                    playerAspect.Destroy.Add(playerE);
                }

                playerAspect.Collision.Del(playerE);
            }
        }
    }
}