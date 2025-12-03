using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.CommonComponents.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.InputGroupSystem.System
{
    public class PlayerInputSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        ///В данном случае можно использовать m_aspect.PlayerAspect.Tag
        /// и не делать итератор: [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerTag>());

        private const float TURN_SPEED = 300f;
        private const float THRUST_POWER = 400f;

        public void Run()
        {
            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                ref var vel = ref m_aspect.PlayerAspect.Move.Move.Velocity.Get(e);
                ref var input = ref m_aspect.PlayerAspect.Input.Input.Get(e);

                if (input.Horizontal != 0f)
                {
                    rot.Angle += -input.Horizontal * TURN_SPEED * Time.deltaTime;
                    rot.Angle = (rot.Angle % 360f + 360f) % 360f;
                }

                if (input.Vertical > 0f)
                {
                    float radians = rot.Angle * Mathf.Deg2Rad;
                    Vector2 forward = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                    vel.Velocity += forward * THRUST_POWER * Time.deltaTime;
                }
                else
                {
                    vel.Velocity *= 0.95f;
                }

                Debug.Log($"Angle: {rot.Angle:F1}° | Vel: {vel.Velocity}");
            }
        }
    }
}