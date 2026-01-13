using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.DestroyModule.Systems
{
    public class PlayerLiveCheckerSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        [DI] private ProtoWorld m_world;

        private int m_currentLives;


        private ProtoIt m_gameFlowIt = new(It.Inc<GameStateComponent>());

        public void Init(IProtoSystems systems)
        {
            m_gameFlowIt = new(new[] { typeof(GameStateComponent) });
            m_gameFlowIt.Init(m_world);
        }

        public void Run()
        {
            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                // Столкновение произошло
                if (m_aspect.PlayerAspect.Collision.Has(playerE))
                {
                    ref var currentLives = ref m_aspect.PlayerAspect.CurrentHealth.Get(playerE);
                    currentLives.CurrentHealth -= 1;

                    if (currentLives.CurrentHealth > 0)
                    {
                        //TODO: добавить обработку
                        Debug.LogError($" Столкновение! -1 жизнь. Осталось: {currentLives}");
                    }
                    else
                    {
                        Debug.LogError(" Жизней больше нет! Игрок уничтожен.");
                        m_aspect.PlayerAspect.Destroy.Add(playerE);

                        (var entity, var ok) = m_gameFlowIt.FirstSlow();

                        if (ok)
                        {
                            m_aspect.GameFlowAspect.GameOver.Add(entity);
                        }
                    }

                    m_aspect.PlayerAspect.Collision.Del(playerE);
                }
            }
        }
    }
}