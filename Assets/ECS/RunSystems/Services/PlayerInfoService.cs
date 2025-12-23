using ECS.ECSCommon.EntityFactory;
using GameConfig.PlayerConfig;

namespace ECS.RunSystems.Services
{
    /// <summary>
    /// Сервис для проброса ссылок статов игрока
    /// </summary>
    public class PlayerInfoService
    {
        public readonly PlayerInfo PlayerInfo;
        public readonly PlayerFactory PlayerFactory;

        public PlayerInfoService(PlayerFactory playerFactory, PlayerInfo playerInfo)
        {
            PlayerFactory = playerFactory;
            PlayerInfo = playerInfo;
        }
    }
}