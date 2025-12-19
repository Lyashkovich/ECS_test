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

        public DestroySystem(BulletFactory bulletFactory)
        {
            m_bulletFactory = bulletFactory;
        }

        public void Run()
        {
            var bullet = m_aspect.BulletAspect;

            foreach (var e in bullet.Destroy)
            {
                Debug.Log("Entity Destroy ID: " + e);

                m_aspect.BulletAspect.Destroy.Del(e);
                m_bulletFactory.Destroy(e, m_protoWorld);
            }
        }
    }
}