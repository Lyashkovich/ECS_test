using System;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.GameState;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace UI
{
    public class GameUIController : MonoBehaviour
    {
        [SerializeField] private UIStats m_allStats;
        [SerializeField] private UIMenuControls m_controls;
        [SerializeField] private UIHighScore m_score;


        private bool m_hasReqToResumeGame;

        private GameStateEnum m_currentGameState = GameStateEnum.Playing;
        private ProtoWorld m_world;

        private ProtoIt m_gameFlowIt = new(It.Inc<GameStateComponent>());

        public void Init(ProtoWorld world)
        {
            m_world = world;
            m_gameFlowIt = new(new[] { typeof(GameStateComponent) });
            m_gameFlowIt.Init(world);
        }

        private void Start()
        {
            Resume();
        }

        private void Update()
        {
            if (m_world == null)
            {
                return;
            }

            var gameFlowAspect = (GameFlowAspect)m_world.Aspect(typeof(GameFlowAspect));

            (ProtoEntity entity, bool ok) = m_gameFlowIt.FirstSlow();

            if (ok)
            {
                ref var gameState = ref gameFlowAspect.GameState.Get(entity);

                if (m_currentGameState != gameState.CurrentGameStateEnum)
                {
                    m_currentGameState = gameState.CurrentGameStateEnum;

                    switch (m_currentGameState)
                    {
                        case GameStateEnum.Menu:
                            Debug.LogError("Menu");

                            Pause();
                            break;
                        case GameStateEnum.Playing:
                            Debug.LogError("Playing");

                            Resume();
                            break;
                        case GameStateEnum.Paused:
                            Debug.LogError("Paused");

                            Pause();
                            break;
                        case GameStateEnum.GameOver:
                            Debug.LogError("GameOver");

                            GameOver();
                            break;
                    }
                }
            }

            if (m_hasReqToResumeGame)
            {
                if (gameFlowAspect.GameState.Get(entity).CurrentGameStateEnum == GameStateEnum.Paused)
                {
                    gameFlowAspect.Resume.Add(entity);
                }

                m_hasReqToResumeGame = false;
            }
        }

        public void ResumeGame()
        {
            m_hasReqToResumeGame = true;
        }

        private void GameOver()
        {
            m_allStats.gameObject.SetActive(false);
            m_controls.gameObject.SetActive(true);
            m_score.gameObject.SetActive(true);
        }

        private void Pause()
        {
            m_allStats.gameObject.SetActive(false);
            m_controls.gameObject.SetActive(true);
            m_score.gameObject.SetActive(true);
        }


        private void Resume()
        {
            m_allStats.gameObject.SetActive(true);
            m_controls.gameObject.SetActive(false);
            m_score.gameObject.SetActive(false);
        }
    }
}