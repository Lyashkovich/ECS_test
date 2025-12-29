using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.PlayerShootSystem.Systems
{
    public class SuperBeamDeactivationSystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;

        public void Run()
        {
            foreach (var beamE in m_aspect.SuperBeam.IsActive)
            {
                ref var duration = ref m_aspect.SuperBeam.Duration.Get(beamE);
                duration.Duration -= Time.deltaTime;

                if (duration.Duration <= 0f)
                {
                    m_aspect.SuperBeam.IsActive.Del(beamE);
                }
            }
        }
    }
}