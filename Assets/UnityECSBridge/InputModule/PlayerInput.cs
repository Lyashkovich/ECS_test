using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule;
using Leopotam.EcsProto;
using UnityEngine;

namespace UnityECSBridge.InputModule
{
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private KeyCode leftKey = KeyCode.A;
        [SerializeField] private KeyCode rightKey = KeyCode.D;
        [SerializeField] private KeyCode thrustKey = KeyCode.W;
        [SerializeField] private KeyCode fireKey = KeyCode.Mouse0;
        [SerializeField] private KeyCode beamFireKey = KeyCode.Space;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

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

            foreach (var entity in playerAspect.Tag)
            {
                ref var input = ref playerAspect.Input.Input.Get(entity);

                input.Horizontal = (Input.GetKey(leftKey) ? -1f : 0f) + (Input.GetKey(rightKey) ? 1f : 0f);
                input.Vertical = Input.GetKey(thrustKey) ? 1f : 0f;
                input.FireHold = Input.GetKey(fireKey);
                input.FirePressed = Input.GetKeyDown(fireKey);
                input.SuperBeamFirePressed = Input.GetKeyDown(beamFireKey);
                break;
            }

            foreach (var entity in gameFlowAspect.GameState)
            {
                if (Input.GetKeyDown(pauseKey))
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