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
            foreach (var e in m_aspect.BulletAspect.BulletTag)
            {
                var bulletAspect = m_aspect.BulletAspect;

                if (!bulletAspect.Lifetime.Has(e))
                {
                    continue;
                }

                ref var life = ref bulletAspect.Lifetime.Get(e);

                life.Value -= Time.deltaTime;

                if (life.Value <= 0f && !bulletAspect.Destroy.Has(e))
                {
                    Debug.LogError("destroy " + e);
                    bulletAspect.Destroy.Add(e);
                }
            }
        }
    }
}