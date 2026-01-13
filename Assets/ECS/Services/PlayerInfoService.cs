using Configs.PlayerConfig;
using UnityECSBridge.EntityFactory;

namespace ECS.Services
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