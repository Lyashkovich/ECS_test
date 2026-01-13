using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.LifetimeModule.Systems
{
    public class LifetimeSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private TimeService timeService;

        public void Run()
        {
            foreach (var e in m_aspect.BulletAspect.Lifetime)
            {
                ref var life = ref m_aspect.BulletAspect.Lifetime.Get(e);
                life.Value -= timeService.DeltaTime;

                if (life.Value <= 0f)
                {
                    m_aspect.BulletAspect.Destroy.Add(e);
                    m_aspect.BulletAspect.Lifetime.Del(e);
                }
            }
        }
    }
}