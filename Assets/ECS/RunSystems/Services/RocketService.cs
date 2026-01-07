using Configs.RocketConfig;
using ECS.ECSCommon.EntityFactory;

namespace ECS.RunSystems.Services
{
    public class RocketService
    {
        public readonly RocketFactory RocketFactory;
        public readonly RocketInfo RocketInfo;
        public readonly float SpawnDelay;

        public RocketService(RocketFactory rocketFactory, float spawnDelay, RocketInfo rocketInfo)
        {
            RocketFactory = rocketFactory;
            SpawnDelay = spawnDelay;
            RocketInfo = rocketInfo;
        }
    }
}