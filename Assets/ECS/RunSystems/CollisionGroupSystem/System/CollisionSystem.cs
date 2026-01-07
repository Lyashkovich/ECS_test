using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.CollisionGroupSystem.System
{
    public class CollisionSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;
        [DI] private AsteroidsService m_asteroidsService;
        [DI] private RocketService m_rocketService;

        //[DI] private readonly ProtoItExc m_moveIt = new(It.Inc<MoveAspect>(), It.Exc<PlayerAspect>());


        public void Run()
        {
            //пуля - астероид
            foreach (var bulletE in m_aspect.BulletAspect.BulletTag)
            {
                var bullet = m_aspect.BulletAspect;

                ref var bulletPos = ref bullet.Move.Position.Get(bulletE);
                ref var bulletRad = ref bullet.Radius.Get(bulletE);

                foreach (var asteroidE in m_aspect.AsteroidAspect.Tag)
                {
                    var asteroid = m_aspect.AsteroidAspect;

                    ref var astPos = ref asteroid.Move.Position.Get(asteroidE);
                    ref var astRad = ref asteroid.Radius.Get(asteroidE);

                    var distSq = (bulletPos.Position - astPos.Position).LengthSquared();
                    var radSum = bulletRad.Value + astRad.Value;

                    if (distSq < radSum * radSum)
                    {
                        ref var collision = ref bullet.Collision.Add(bulletE);
                        collision.OtherEntity = asteroidE;

                        bullet.Destroy.Add(bulletE);
                        Debug.LogError("пуля - астероид");

                        m_asteroidsService.AsteroidFactory.Split(m_protoWorld, asteroidE, astPos.Position.X,
                            astPos.Position.Y);
                    }
                }

                foreach (var rocketE in m_aspect.RocketAspect.Tag)
                {
                    var rocketAspect = m_aspect.RocketAspect;

                    ref var rocPos = ref rocketAspect.Move.Position.Get(rocketE);
                    ref var rocRad = ref rocketAspect.Radius.Get(rocketE);

                    var distSq = (bulletPos.Position - rocPos.Position).LengthSquared();
                    var radSum = bulletRad.Value + rocRad.Value;

                    if (distSq < radSum * radSum)
                    {
                        ref var collision = ref bullet.Collision.Add(bulletE);
                        collision.OtherEntity = rocketE;

                        bullet.Destroy.Add(bulletE);
                        Debug.LogError("пуля - ракета");

                        m_rocketService.RocketFactory.Destroy(rocketE, m_protoWorld);
                    }
                }
            }

            //Игрок - астероид
            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                var playerAspect = m_aspect.PlayerAspect;

                ref var playerPos = ref playerAspect.Move.Move.Position.Get(playerE);
                var playerRadius = playerAspect.Radius.Get(playerE).Value;

                foreach (var asteroidE in m_aspect.AsteroidAspect.Tag)
                {
                    var asteroidAspect = m_aspect.AsteroidAspect;

                    ref var astPos = ref asteroidAspect.Move.Position.Get(asteroidE);
                    var astRadius = asteroidAspect.Radius.Get(asteroidE).Value;

                    var distSq = (playerPos.Position - astPos.Position).LengthSquared();

                    if (distSq < (playerRadius + astRadius) * (playerRadius + astRadius))
                    {
                        m_asteroidsService.AsteroidFactory.Destroy(asteroidE, asteroidAspect, m_protoWorld);

                        Debug.LogError("Игрок - астероид");
                        ref var collision = ref playerAspect.Collision.Add(playerE);
                        collision.OtherEntity = asteroidE;
                        break;
                    }
                }
            }

            // Ракета - игрок
            foreach (var rocketE in m_aspect.RocketAspect.Tag)
            {
                var rocketAspect = m_aspect.RocketAspect;

                ref var missilePos = ref rocketAspect.Move.Position.Get(rocketE);
                var missileRadius = rocketAspect.Radius.Get(rocketE).Value;

                foreach (var playerE in m_aspect.PlayerAspect.Tag)
                {
                    var playerAspect = m_aspect.PlayerAspect;

                    ref var playerPos = ref playerAspect.Move.Move.Position.Get(playerE);
                    var playerRadius = playerAspect.Radius.Get(playerE).Value;

                    var distSq = (missilePos.Position - playerPos.Position).LengthSquared();
                    if (distSq < (missileRadius + playerRadius) * (missileRadius + playerRadius))
                    {
                        // Разрушаем ракету
                        rocketAspect.Destroy.Add(rocketE);

                        ref var collision = ref playerAspect.Collision.Add(playerE);
                        collision.OtherEntity = rocketE;
                    }
                }
            }
        }
    }
}