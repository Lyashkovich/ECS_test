using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.Components.GameState;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.ECSCommon.Systems
{
    public class GameFlowSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;

        [DI] private readonly ProtoIt m_gameFlow = new(It.Inc<GameStateComponent>());

        public void Init(IProtoSystems systems)
        {
            ref var gameState = ref m_aspect.GameFlowAspect.GameState.NewEntity(out _);
            gameState.CurrentGameStateEnum = GameStateEnum.Playing;
        }

        public void Run()
        {
            foreach (var e in m_gameFlow)
            {
                var gameFlow = m_aspect.GameFlowAspect;
                ref var gameState = ref gameFlow.GameState.Get(e);

                if (gameFlow.Start.Has(e))
                {
                    UnityEngine.Debug.LogError("Start");
                    gameFlow.Start.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Playing;
                    OnGameStartedOrResumed();
                }

                if (gameFlow.Pause.Has(e))
                {
                    UnityEngine.Debug.LogError("Pause system");
                    gameFlow.Pause.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Paused;

                    OnGamePaused();
                }

                if (gameFlow.Resume.Has(e))
                {
                    UnityEngine.Debug.LogError("Resume");
                    gameFlow.Resume.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Playing;

                    OnGameStartedOrResumed();
                }

                if (gameFlow.Restart.Has(e))
                {
                    UnityEngine.Debug.LogError("Restart");
                    gameFlow.Restart.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Menu;

                    RestartGame();
                }

                if (gameFlow.Quit.Has(e))
                {
                    UnityEngine.Debug.LogError("Quit");
                    gameFlow.Quit.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Menu;

                    QuitGame();
                }

                if (gameFlow.GameState.Has(e))
                {
                    if (gameState.CurrentGameStateEnum == GameStateEnum.GameOver)
                    {
                        UnityEngine.Debug.LogError("GameOver");

                        RestartGame();
                    }
                }
            }
        }

        private void OnGameStartedOrResumed()
        {
            Time.timeScale = 1f;
        }

        private void OnGamePaused()
        {
            Time.timeScale = 0f;
        }

        private void QuitGame()
        {
            //Time.timeScale = 0f;
        }

        private void RestartGame()
        {
            Time.timeScale = 1f;
            ClearAllEntities();
            OnGameStartedOrResumed(); // спавн всего заново
        }

        private void ClearAllEntities()
        {
            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                m_world.DelEntity(e);
            }

            foreach (var e in m_aspect.BulletAspect.BulletTag)
            {
                m_world.DelEntity(e);
            }

            foreach (var e in m_aspect.AsteroidAspect.Tag)
            {
                m_world.DelEntity(e);
            }
        }
    }
}