using System;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.Components.GameState;
using Leopotam.EcsProto;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private KeyCode leftKey = KeyCode.A;
    [SerializeField] private KeyCode rightKey = KeyCode.D;
    [SerializeField] private KeyCode thrustKey = KeyCode.W;
    [SerializeField] private KeyCode fireKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode beamFireKey = KeyCode.Space;
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    private ProtoWorld m_world;


    public Action Pause;
    public Action Resume;
    public Action Quit;
    public Action GameOver;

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
                    Debug.LogError("Unpause");
                    gameFlowAspect.Resume.Add(entity);
                    Resume?.Invoke();
                    break;
                }
                else
                {
                    Debug.LogError("Pause input");
                    gameFlowAspect.Pause.Add(entity);
                    Pause?.Invoke();
                    break;
                }
            }


            if (gameFlowAspect.GameState.Get(entity).CurrentGameStateEnum == GameStateEnum.Paused)
            {
                return;
            }
        }
    }
}