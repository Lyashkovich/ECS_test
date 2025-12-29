using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamCooldownSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeam.Cooldown)
            {
                ref var cooldown = ref m_aspect.SuperBeam.Cooldown.Get(beamE);
                cooldown.Cooldown -= Time.deltaTime;

                if (cooldown.Cooldown <= 0f)
                {
                    m_aspect.SuperBeam.Cooldown.Del(beamE);
                }
            }
        }
    }
}