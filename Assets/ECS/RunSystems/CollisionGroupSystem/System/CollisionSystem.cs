using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.CollisionGroupSystem.System
{
    public class CollisionSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;

        private readonly AsteroidFactory m_asteroidFactory;

        public CollisionSystem(AsteroidFactory asteroidFactory)
        {
            m_asteroidFactory = asteroidFactory;
        }

        public void Run()
        {
            foreach (var bulletE in m_aspect.BulletAspect.BulletTag)
            {
                var bullet = m_aspect.BulletAspect;

                ref var bulletPos = ref bullet.Move.Position.Get(bulletE);
                ref var bulletRad = ref bullet.Radius.Get(bulletE);

                foreach (var astE in m_aspect.AsteroidAspect.AsteroidsTag)
                {
                    var asteroid = m_aspect.AsteroidAspect;

                    ref var astPos = ref asteroid.Move.Position.Get(astE);
                    ref var astRad = ref asteroid.Radius.Get(astE);

                    // Проверка: расстояние < сумма радиусов
                    var distSq = (bulletPos.Position - astPos.Position).sqrMagnitude;
                    var radSum = bulletRad.Value + astRad.Value;

                    if (distSq < radSum * radSum)
                    {
                        // Столкновение! Добавляем события
                        ref var collision = ref bullet.Collision.Add(bulletE);
                        collision.OtherEntity = astE;

                        // Помечаем на удаление
                        bullet.Destroy.Add(bulletE);

                        m_asteroidFactory.Split(m_protoWorld, astE, astPos.Position);
                    }
                }
            }
        }
    }
}