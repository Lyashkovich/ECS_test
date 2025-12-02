using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.CommonComponents.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.InputGroupSystem.System
{
    public class PlayerInputSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private readonly ProtoIt playerIt = new(It.Inc<PlayerTag>());

        public void Run()
        {
            foreach (var variable in playerIt)
            {
                ref var playerTag = ref m_aspect.PlayerAspect.PlayerMove.Rotation.Get(variable);

                Debug.LogError(playerTag.Rotation);
            }
        }
    }
}