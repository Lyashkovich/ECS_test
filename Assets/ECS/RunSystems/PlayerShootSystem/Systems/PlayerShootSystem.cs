using ECS.ECSCommon.Aspects;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class PlayerShootSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        private const float BulletSpeed = 800f;
        private const float BulletOffset = 1.5f;
        private const float BulletLifetime = 2f;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;

            foreach (var playerE in playerAspect.Input.FireRequest)
            {
                ref var playerPos = ref playerAspect.Move.Move.Position.Get(playerE);
                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);

                CreateBulletEntity(ref playerPos, ref playerRot);
                playerAspect.Input.FireRequest.Del(playerE);
            }
        }


        private void CreateBulletEntity(ref PositionComponent playerPos, ref RotationComponent playerRot)
        {
            var bullet = m_aspect.BulletAspect;

            ref var tag = ref bullet.BulletTag.NewEntity(out var bulletE);

            var radians = playerRot.Angle * Mathf.Deg2Rad;

            var forward = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            ref var pos = ref bullet.Move.Position.Add(bulletE);

            pos.Position = playerPos.Position + forward * BulletOffset;

            ref var vel = ref bullet.Move.Velocity.Add(bulletE);
            vel.Velocity = forward * BulletSpeed;

            ref var life = ref bullet.Lifetime.Add(bulletE);
            life.Value = BulletLifetime;
        }
    }
}