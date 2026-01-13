using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule;
using ECS.RunSystems.GameFlowModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace GameUI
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
                m_score.ApplyScore(playerAspect.CurrentScore.Get(playerE).CurrentScore);

                m_allStats.HealthPanel.StatText.text = playerAspect.CurrentHealth.Get(playerE).CurrentHealth.ToString();
                m_allStats.PositionPanel.StatText.text =
                    playerAspect.Move.MoveSub.Position.Get(playerE).Position.ToString("F2");
                m_allStats.RotationPanel.StatText.text = playerAspect.Move.Rotation.Get(playerE).Angle.ToString("F2");
                m_allStats.VelocityPanel.StatText.text =
                    playerAspect.Move.MoveSub.Velocity.Get(playerE).Velocity.ToString("F2");
                m_allStats.ScorePanel.StatText.text = playerAspect.CurrentScore.Get(playerE).CurrentScore.ToString();


                if (playerAspect.BeamCooldown.Has(playerE))
                {
                    m_allStats.RefilCooldownPanel.StatText.text =
                        playerAspect.BeamCooldown.Get(playerE).Cooldown.ToString("F2");
                }
                else
                {
                    m_allStats.RefilCooldownPanel.StatText.text = 0.ToString();
                }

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