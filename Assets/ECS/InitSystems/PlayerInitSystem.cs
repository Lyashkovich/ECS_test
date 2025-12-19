using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using UnityECSBridge;
using UnityEngine;

namespace ECS.InitSystems
{
    public class PlayerInitSystem : IProtoInitSystem
    {
        private readonly GameObject m_player;

        //TODO: отказаться от конструктора в пользу DI сервисов
        public PlayerInitSystem(GameObject transform)
        {
            m_player = transform;
        }

        public void Init(IProtoSystems systems)
        {
            var playerFactory = new PlayerFactory(m_player);
            playerFactory.Create(systems.World());
        }
    }
}