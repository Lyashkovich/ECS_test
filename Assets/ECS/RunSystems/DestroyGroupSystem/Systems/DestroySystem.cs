using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.ECSCommon.EntityFactory;
using ECS.RunSystems.DestroyGroupSystem.Component;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.DestroyGroupSystem.Systems
{
    /// <summary>
    /// ПОКА ТОЛЬКО С ПУЛЯМИ РАБОТАЕТ
    /// </summary>
    public class DestroySystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;
        [DI] private AsteroidsService m_service;

        private readonly BulletFactory m_bulletFactory;
        private readonly PlayerFactory m_playerFactory;

        [DI] private readonly ProtoIt m_bulletIt = new(It.Inc<BulletTag, DestroyEvent>());
        [DI] private readonly ProtoIt m_asteroidIt = new(It.Inc<AsteroidTag, DestroyEvent>());
        [DI] private readonly ProtoIt m_playerIt = new(It.Inc<PlayerTag, DestroyEvent>());

        public DestroySystem(BulletFactory bulletFactory, PlayerFactory playerFactory)
        {
            m_bulletFactory = bulletFactory;
            m_playerFactory = playerFactory;
        }

        //УБивается entity игрока
        public void Run()
        {
            foreach (var e in m_bulletIt)
            {
                var bullet = m_aspect.BulletAspect;

                bullet.Destroy.Del(e);

                if (bullet.Collision.Has(e))
                {
                    bullet.Collision.Del(e);
                }

                m_bulletFactory.Destroy(e, m_protoWorld);
            }

            foreach (var e in m_asteroidIt)
            {
                m_service.AsteroidFactory.Destroy(e, m_aspect.AsteroidAspect, m_protoWorld);
            }

            foreach (var e in m_playerIt)
            {
                m_playerFactory.Destroy(e, m_protoWorld);

                Debug.LogError("DELETE");
            }
        }
    }
}