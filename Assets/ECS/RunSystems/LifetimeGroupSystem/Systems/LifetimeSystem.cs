using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.LifetimeGroupSystem.Systems
{
    public class LifetimeSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        public void Run()
        {
            foreach (var e in m_aspect.BulletAspect.Lifetime)
            {
                ref var life = ref m_aspect.BulletAspect.Lifetime.Get(e);
                life.Value -= Time.deltaTime;

                if (life.Value <= 0f)
                {
                    m_aspect.BulletAspect.Destroy.Add(e);
                    m_aspect.BulletAspect.Lifetime.Del(e);
                }
            }
        }
    }
}