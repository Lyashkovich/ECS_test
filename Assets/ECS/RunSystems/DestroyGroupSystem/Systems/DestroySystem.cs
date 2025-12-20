using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.EntityFactory;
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
        [DI] GameRootAspect m_aspect;
        [DI] ProtoWorld m_protoWorld;

        private readonly BulletFactory m_bulletFactory;
        private readonly AsteroidFactory m_asteroidFactory;

        public DestroySystem(BulletFactory bulletFactory, AsteroidFactory asteroidFactory)
        {
            m_bulletFactory = bulletFactory;
            m_asteroidFactory = asteroidFactory;
        }

        public void Run()
        {
            var bullet = m_aspect.BulletAspect;

            foreach (var e in bullet.Destroy)
            {
                Debug.Log("Entity Destroy ID: " + e);

                bullet.Destroy.Del(e);

                if (bullet.Collision.Has(e))
                {
                    bullet.Collision.Del(e);
                }

                m_bulletFactory.Destroy(e, m_protoWorld);
            }

            // Астероиды
            var asteroid = m_aspect.AsteroidAspect;

            foreach (var e in asteroid.Destroy)
            {
                m_asteroidFactory.Destroy(e, asteroid, m_protoWorld);
            }
        }
    }
}