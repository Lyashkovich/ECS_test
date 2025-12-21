using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.EntityFactory;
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

        public DestroySystem(BulletFactory bulletFactory)
        {
            m_bulletFactory = bulletFactory;
        }

        //УБивается entity игрока
        public void Run()
        {
            var bullet = m_aspect.BulletAspect;

            foreach (var e in bullet.Destroy)
            {
                bullet.Destroy.Del(e);

                if (bullet.Collision.Has(e))
                {
                    bullet.Collision.Del(e);
                }

                m_bulletFactory.Destroy(e, m_protoWorld);
            }

            var asteroid = m_aspect.AsteroidAspect;

            foreach (var e in asteroid.Destroy)
            {
                m_service.AsteroidFactory.Destroy(e, asteroid, m_protoWorld);
            }

            var player = m_aspect.PlayerAspect;

            foreach (var e in player.Destroy)
            {
                Debug.LogError("-1 жизнь");
            }
        }
    }
}