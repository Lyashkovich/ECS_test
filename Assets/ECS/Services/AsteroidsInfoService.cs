using Configs.AsteroidsConfig;
using UnityECSBridge.EntityFactory;

namespace ECS.Services
{
    /// <summary>
    /// Хранит инфу для спавна астероидов
    /// </summary>
    public class AsteroidsService
    {
        public readonly AsteroidFactory AsteroidFactory;
        public readonly AsteroidInfo LargeAsteroidInfo;
        public readonly AsteroidInfo MediumAsteroidInfo;
        public readonly AsteroidInfo SmallAsteroidInfo;
        public readonly int InitialAsteroidsCount;
        public readonly int MinAsteroids;
        public readonly int MaxAsteroids;

        public readonly float SpawnDelay;

        public AsteroidsService(AsteroidsSpawnInfo spawnInfo, AsteroidInfo largeAsteroidInfo,
            AsteroidInfo mediumAsteroidInfo,
            AsteroidInfo smallAsteroidInfo, AsteroidFactory asteroidFactory)
        {
            LargeAsteroidInfo = largeAsteroidInfo;
            MediumAsteroidInfo = mediumAsteroidInfo;
            SmallAsteroidInfo = smallAsteroidInfo;
            AsteroidFactory = asteroidFactory;

            InitialAsteroidsCount = spawnInfo.InitialAsteroidsCount;
            MinAsteroids = spawnInfo.MinAsteroids;
            MaxAsteroids = spawnInfo.MaxAsteroids;
            SpawnDelay = spawnInfo.SpawnDelay;
        }
    }
}