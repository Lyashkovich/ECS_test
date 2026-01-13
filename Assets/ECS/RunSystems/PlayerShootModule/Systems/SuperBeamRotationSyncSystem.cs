using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.PlayerShootModule.Systems
{
    public class SuperBeamRotationSyncSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;
        [DI] private ProtoIt m_playerIt = new(new[] { typeof(PlayerTag) });

        //TODO: отказаться от этого
        public void Init(IProtoSystems systems)
        {
            m_playerIt.Init(m_protoWorld);
        }

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;
            var beamAspect = m_aspect.SuperBeam;
            var entitiesCount = m_playerIt.LenSlow();

            foreach (var beamE in beamAspect.Tag)
            {
                if (!beamAspect.IsActive.Has(beamE))
                {
                    continue;
                }

                ref var owner = ref beamAspect.Owner.Get(beamE);
                var playerE = owner.Owner;

                if (entitiesCount != 1)
                {
                    beamAspect.IsActive.Del(beamE);
                    beamAspect.DestroyRequest.Add(beamE);

                    continue;
                }

                if (!playerAspect.Move.Rotation.Has(playerE))
                {
                    continue;
                }

                ref var playerRot = ref playerAspect.Move.Rotation.Get(playerE);
                ref var beamDir = ref beamAspect.Direction.Get(beamE);
                beamDir.Angle = playerRot.Angle;
            }
        }
    }
}