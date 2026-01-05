using ECS.ECSCommon.EntityFactory;

namespace ECS.RunSystems.Services
{
    public class RocketService
    {
        public readonly RocketFactory RocketFactory;
        public readonly float SpawnDelay;


        public RocketService(RocketFactory rocketFactory, float spawnDelay)
        {
            RocketFactory = rocketFactory;
            SpawnDelay = spawnDelay;
        }
    }
}