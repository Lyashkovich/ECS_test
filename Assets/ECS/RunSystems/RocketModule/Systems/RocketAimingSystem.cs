using System;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.RocketModule.Systems
{
    public class RocketAimingSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private RocketAspect m_rocket;
        [DI] private PlayerAspect m_player;
        [DI] private ProtoWorld m_protoWorld;

        [DI] private ProtoIt m_playerIt = new(new[] { typeof(PlayerTag) });

        public void Init(IProtoSystems systems)
        {
            m_playerIt.Init(m_protoWorld);
        }

        public void Run()
        {
            var entitiesCount = m_playerIt.LenSlow();

            var dt = Time.deltaTime;

            foreach (var missileE in m_rocket.Tag)
            {
                ref var rocket = ref m_rocket.Rocket.Get(missileE);

                var targetE = rocket.TargetEntity;

                if (entitiesCount == 0)
                {
                    continue;
                }

                ref var missilePos = ref m_rocket.MoveSub.Position.Get(missileE);
                ref var missileVel = ref m_rocket.MoveSub.Velocity.Get(missileE);
                ref var missileRot = ref m_rocket.Rotate.Get(missileE);

                ref var targetPos = ref m_player.Move.MoveSub.Position.Get(targetE);

                // Рассчитываем желаемый угол к цели
                var directionToTarget = targetPos.Position - missilePos.Position;
                var desiredAngle = (float)Math.Atan2(directionToTarget.Y, directionToTarget.X) *
                                   (180f / (float)Math.PI);

                // Текущий угол
                var currentAngle = missileRot.Angle;

                // Разница углов
                var angleDiff = NormalizeAngle(desiredAngle - currentAngle);

                // Ограничиваем поворот
                var turnAmount = Math.Clamp(angleDiff, -rocket.TurnSpeed * dt, rocket.TurnSpeed * dt);

                // Обновляем угол
                missileRot.Angle = NormalizeAngle(currentAngle + turnAmount);

                // Обновляем скорость по новому углу
                var rad = missileRot.Angle * (float)Math.PI / 180f;
                var forward = new Vector2((float)Math.Cos(rad), (float)Math.Sin(rad));
                missileVel.Velocity = new System.Numerics.Vector2(forward.x * rocket.Speed, forward.y * rocket.Speed);
            }
        }

        private float NormalizeAngle(float angle)
        {
            angle = (angle % 360f + 360f) % 360f;
            if (angle > 180f) angle -= 360f;
            return angle;
        }
    }
}