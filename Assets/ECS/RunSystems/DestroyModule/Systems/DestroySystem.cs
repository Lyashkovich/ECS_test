using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.DestroyModule.Component;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.DestroyModule.Systems
{
    /// <summary>
    /// Система обрабатывает удаление сущностей с компонентом Destroy
    /// </summary>
    public class DestroySystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;

        [DI] private AsteroidsService m_asteroidsService;
        [DI] private RocketService m_rocketService;
        [DI] private BulletService m_bulletService;
        [DI] private PlayerInfoService m_playerInfoService;

        //Note: можно объединить в один итератор по DestoyEvent
        [DI] private readonly ProtoIt m_bullets = new(It.Inc<BulletTag, DestroyEvent>());
        [DI] private readonly ProtoIt m_asteroids = new(It.Inc<AsteroidTag, DestroyEvent>());
        [DI] private readonly ProtoIt m_rockets = new(It.Inc<RocketTag, DestroyEvent>());
        [DI] private readonly ProtoIt m_player = new(It.Inc<PlayerTag, DestroyEvent>());

        public void Run()
        {
            foreach (var bulletE in m_bullets)
            {
                var bullet = m_aspect.BulletAspect;

                bullet.Destroy.Del(bulletE);

                if (bullet.Collision.Has(bulletE))
                {
                    bullet.Collision.Del(bulletE);
                }

                m_bulletService.BulletFactory.Destroy(bulletE, m_protoWorld);
            }

            foreach (var asteroidE in m_asteroids)
            {
                m_asteroidsService.AsteroidFactory.Destroy(asteroidE, m_aspect.AsteroidAspect, m_protoWorld);
            }

            foreach (var rocketE in m_rockets)
            {
                m_rocketService.RocketFactory.Destroy(rocketE, m_protoWorld);
            }

            foreach (var playerE in m_player)
            {
                m_playerInfoService.PlayerFactory.Destroy(playerE, m_protoWorld);
            }
        }
    }
}