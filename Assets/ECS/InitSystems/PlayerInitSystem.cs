using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using UnityECSBridge;
using UnityEngine;

namespace ECS.InitSystems
{
    public class PlayerInitSystem : IProtoInitSystem
    {
        private readonly GameObject player;

        //TODO: отказаться от конструктора в пользу DI
        public PlayerInitSystem(GameObject transform)
        {
            player = transform;
        }

        public void Init(IProtoSystems systems)
        {
            var playerFactory = new PlayerFactory(player);
            playerFactory.Create(systems.World());
        }
    }
}