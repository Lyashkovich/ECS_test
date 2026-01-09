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

            (var entity, var ok) = m_gameFlowIt.FirstSlow();

            if (ok)
            {
                ref var gameState = ref gameFlowAspect.GameState.Get(entity);

                if (m_currentGameState != gameState.CurrentGameStateEnum)
                {
                    m_currentGameState = gameState.CurrentGameStateEnum;

                    switch (m_currentGameState)
                    {
                        case GameStateEnum.Menu:
                            Pause();
                            break;
                        case GameStateEnum.Playing:
                            Resume();
                            break;
                        case GameStateEnum.Paused:
                            Pause();
                            break;
                        case GameStateEnum.GameOver:
                            GameOver();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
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

            var playerAspect = (PlayerAspect)m_world.Aspect(typeof(PlayerAspect));

            foreach (var playerE in playerAspect.Tag)
            {
                ref var currentScore = ref playerAspect.CurrentScore.Get(playerE);
                m_score.ApplyScore(currentScore.CurrentScore);
                break;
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