using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Vector2 = System.Numerics.Vector2;

namespace ECS.RunSystems.InputModule.System
{
    public class PlayerInputSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private PlayerInfoService m_info;
        [DI] private TimeService timeService;

        public void Init(IProtoSystems systems)
        {
            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                rot.Angle = 90f;
            }
        }

        public void Run()
        {
            foreach (var entity in m_aspect.GameFlowAspect.GameState)
            {
                ref var gameState = ref m_aspect.GameFlowAspect.GameState.Get(entity);

                if (gameState.CurrentGameStateEnum == GameStateEnum.Paused ||
                    gameState.CurrentGameStateEnum == GameStateEnum.GameOver ||
                    gameState.CurrentGameStateEnum == GameStateEnum.Menu)
                {
                    return;
                }
            }

            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                ref var vel = ref m_aspect.PlayerAspect.Move.MoveSub.Velocity.Get(e);
                ref var input = ref m_aspect.PlayerAspect.Input.Input.Get(e);

                if (input.Horizontal != 0f)
                {
                    rot.Angle += -input.Horizontal * m_info.PlayerInfo.PlayerTurnSpeed.Value *
                                 timeService.DeltaTime;
                    rot.Angle = (rot.Angle % 360f + 360f) % 360f;
                }

                if (input.Vertical > 0f)
                {
                    var radians = rot.Angle * (Math.PI / 180.0);
                    var forward = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));
                    vel.Velocity += forward * m_info.PlayerInfo.ThrustPower.Value * timeService.DeltaTime;
                }
                else
                {
                    vel.Velocity *= m_info.PlayerInfo.AttenuationPower.Value;
                }

                if (input.FirePressed)
                {
                    m_aspect.PlayerAspect.Input.FireRequest.Add(e);
                }

                if (input.SuperBeamFirePressed)
                {
                    m_aspect.PlayerAspect.Input.BeamFireRequest.Add(e);
                }
            }
        }
    }
}