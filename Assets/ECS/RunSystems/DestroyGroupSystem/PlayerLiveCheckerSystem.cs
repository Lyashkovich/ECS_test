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
            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                // Столкновение произошло
                if (m_aspect.PlayerAspect.Collision.Has(playerE))
                {
                    m_currentLives--;

                    if (m_currentLives > 0)
                    {
                        //TODO: добавить обработку
                        Debug.LogError($" Столкновение! -1 жизнь. Осталось: {m_currentLives}");
                    }
                    else
                    {
                        Debug.LogError(" Жизней больше нет! Игрок уничтожен.");
                        m_aspect.PlayerAspect.Destroy.Add(playerE);
                    }

                    m_aspect.PlayerAspect.Collision.Del(playerE);
                }
            }
        }
    }
}