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

        public PlayerInfoService(PlayerInfo playerInfo, PlayerFactory playerFactory)
        {
            PlayerFactory = playerFactory;
            PlayerInfo = playerInfo;
        }
    }
}