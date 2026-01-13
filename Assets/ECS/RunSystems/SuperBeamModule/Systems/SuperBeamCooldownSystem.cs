using ECS.CommonModule.Aspects;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.SuperBeamModule.Systems
{
    public class SuperBeamCooldownSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private TimeService timeService;

        public void Run()
        {
            foreach (var playerE in m_aspect.PlayerAspect.BeamCooldown)
            {
                ref var cooldown = ref m_aspect.PlayerAspect.BeamCooldown.Get(playerE);
                cooldown.Cooldown -= timeService.DeltaTime;

                if (cooldown.Cooldown <= 0f)
                {
                    m_aspect.PlayerAspect.BeamCooldown.Del(playerE);
                }
            }
        }
    }
}