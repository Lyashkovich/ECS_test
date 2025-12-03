using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.InputGroupSystem.System
{
    public class PlayerInputSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private PlayerInfoService m_info;

        ///В данном случае можно использовать m_aspect.PlayerAspect.Tag
        /// и не делать итератор: [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerTag>());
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
            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                ref var vel = ref m_aspect.PlayerAspect.Move.Move.Velocity.Get(e);
                ref var input = ref m_aspect.PlayerAspect.Input.Input.Get(e);

                if (input.Horizontal != 0f)
                {
                    rot.Angle += -input.Horizontal * m_info.PlayerInfo.PlayerTurnSpeed.Value * Time.deltaTime;
                    rot.Angle = (rot.Angle % 360f + 360f) % 360f;
                }

                if (input.Vertical > 0f)
                {
                    var radians = rot.Angle * Mathf.Deg2Rad;
                    var forward = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                    vel.Velocity += forward * m_info.PlayerInfo.ThrustPower.Value * Time.deltaTime;
                }
                else
                {
                    vel.Velocity *= m_info.PlayerInfo.AttenuationPower.Value;
                }

                if (input.FirePressed)
                {
                    Debug.Log("FirePressed");

                    ref var fire = ref m_aspect.PlayerAspect.Input.FireRequest.Add(e);
                }
            }
        }
    }
}