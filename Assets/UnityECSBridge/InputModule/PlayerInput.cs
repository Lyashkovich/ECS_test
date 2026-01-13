using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule;
using Leopotam.EcsProto;
using UnityEngine;

namespace UnityECSBridge.InputModule
{
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private KeyCode m_leftKey = KeyCode.A;
        [SerializeField] private KeyCode m_rightKey = KeyCode.D;
        [SerializeField] private KeyCode m_thrustKey = KeyCode.W;
        [SerializeField] private KeyCode m_fireKey = KeyCode.Mouse0;
        [SerializeField] private KeyCode m_beamFireKey = KeyCode.Space;
        [SerializeField] private KeyCode m_pauseKey = KeyCode.Escape;

        private ProtoWorld m_world;

        public void Init(ProtoWorld world)
        {
            m_world = world;
        }

        private void Update()
        {
            if (m_world == null)
            {
                return;
            }

            var gameFlowAspect = (GameFlowAspect)m_world.Aspect(typeof(GameFlowAspect));
            var playerAspect = (PlayerAspect)m_world.Aspect(typeof(PlayerAspect));

            //Note: упаврление кораблем
            foreach (var entity in playerAspect.Tag)
            {
                ref var input = ref playerAspect.Input.Input.Get(entity);

                input.Horizontal = (Input.GetKey(m_leftKey) ? -1f : 0f) + (Input.GetKey(m_rightKey) ? 1f : 0f);
                input.Vertical = Input.GetKey(m_thrustKey) ? 1f : 0f;
                input.FireHold = Input.GetKey(m_fireKey);
                input.FirePressed = Input.GetKeyDown(m_fireKey);
                input.SuperBeamFirePressed = Input.GetKeyDown(m_beamFireKey);
                break;
            }

            //Note: упаврление игрой
            foreach (var entity in gameFlowAspect.GameState)
            {
                if (Input.GetKeyDown(m_pauseKey))
                {
                    if (gameFlowAspect.GameState.Get(entity).CurrentGameStateEnum == GameStateEnum.Paused)
                    {
                        gameFlowAspect.Resume.Add(entity);
                        break;
                    }

                    gameFlowAspect.Pause.Add(entity);
                    break;
                }
            }
        }
    }
}