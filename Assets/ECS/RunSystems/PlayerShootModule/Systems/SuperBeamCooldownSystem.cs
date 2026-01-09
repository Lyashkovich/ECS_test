using ECS.CommonModule.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.PlayerShootModule.Systems
{
    public class SuperBeamCooldownSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        public void Run()
        {
            foreach (var playerE in m_aspect.PlayerAspect.BeamCooldown)
            {
                ref var cooldown = ref m_aspect.PlayerAspect.BeamCooldown.Get(playerE);
                cooldown.Cooldown -= Time.deltaTime;

                if (cooldown.Cooldown <= 0f)
                {
                    m_aspect.PlayerAspect.BeamCooldown.Del(playerE);
                }
            }
        }
    }
}