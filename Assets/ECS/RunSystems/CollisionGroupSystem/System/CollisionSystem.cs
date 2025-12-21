using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.CollisionGroupSystem.System
{
    public class CollisionSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;
        [DI] private AsteroidsService m_asteroidsService;

        public void Run()
        {
            //пуля - астероид
            foreach (var bulletE in m_aspect.BulletAspect.BulletTag)
            {
                var bullet = m_aspect.BulletAspect;

                ref var bulletPos = ref bullet.Move.Position.Get(bulletE);
                ref var bulletRad = ref bullet.Radius.Get(bulletE);

                foreach (var asteroidE in m_aspect.AsteroidAspect.AsteroidsTag)
                {
                    var asteroid = m_aspect.AsteroidAspect;

                    ref var astPos = ref asteroid.Move.Position.Get(asteroidE);
                    ref var astRad = ref asteroid.Radius.Get(asteroidE);

                    var distSq = (bulletPos.Position - astPos.Position).sqrMagnitude;
                    var radSum = bulletRad.Value + astRad.Value;

                    if (distSq < radSum * radSum)
                    {
                        ref var collision = ref bullet.Collision.Add(bulletE);
                        collision.OtherEntity = asteroidE;

                        bullet.Destroy.Add(bulletE);

                        m_asteroidsService.AsteroidFactory.Split(m_protoWorld, asteroidE, astPos.Position);
                    }
                }
            }

            //Игрок - астероид
            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                var playerAspect = m_aspect.PlayerAspect;

                ref var playerPos = ref playerAspect.Move.Move.Position.Get(playerE);
                var playerRadius = playerAspect.Radius.Get(playerE).Value;

                foreach (var asteroidE in m_aspect.AsteroidAspect.AsteroidsTag)
                {
                    var asteroidAspect = m_aspect.AsteroidAspect;

                    ref var astPos = ref asteroidAspect.Move.Position.Get(asteroidE);
                    var astRadius = asteroidAspect.Radius.Get(asteroidE).Value;

                    var distSq = (playerPos.Position - astPos.Position).sqrMagnitude;

                    if (distSq < (playerRadius + astRadius) * (playerRadius + astRadius))
                    {
                        m_asteroidsService.AsteroidFactory.Split(m_protoWorld, asteroidE, astPos.Position);

                        ref var collision = ref playerAspect.Collision.Add(playerE);
                        collision.OtherEntity = asteroidE;

                        playerAspect.Destroy.Add(playerE);

                        break;
                    }
                }
            }
        }
    }
}