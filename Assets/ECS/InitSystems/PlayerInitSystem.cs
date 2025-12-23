using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.InitSystems
{
    public class PlayerInitSystem : IProtoInitSystem
    {
        [DI] private PlayerInfoService m_playerInfoService;

        public void Init(IProtoSystems systems)
        {
            m_playerInfoService.PlayerFactory.Create(systems.World());
        }
    }
}