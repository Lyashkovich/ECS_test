using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;

namespace ECS.InitSystems
{
    public class PlayerInitSystem : IProtoInitSystem
    {
        private readonly PlayerFactory m_playerFactory;

        //TODO: отказаться от конструктора в пользу DI сервисов
        public PlayerInitSystem(PlayerFactory playerFactory)
        {
            m_playerFactory = playerFactory;
        }

        public void Init(IProtoSystems systems)
        {
            m_playerFactory.Create(systems.World());
        }
    }
}