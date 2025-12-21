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
        [DI] private AsteroidsService asteroidsService;

        public void Run()
        {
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

                    // Проверка: расстояние < сумма радиусов
                    var distSq = (bulletPos.Position - astPos.Position).sqrMagnitude;
                    var radSum = bulletRad.Value + astRad.Value;

                    if (distSq < radSum * radSum)
                    {
                        // Столкновение! Добавляем события
                        ref var collision = ref bullet.Collision.Add(bulletE);
                        collision.OtherEntity = asteroidE;

                        // Помечаем на удаление
                        bullet.Destroy.Add(bulletE);

                        asteroidsService.AsteroidFactory.Split(m_protoWorld, asteroidE, astPos.Position);
                    }
                }
            }
        }
    }
}