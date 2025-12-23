using ECS.ECSCommon.EntityFactory;
using GameConfig.AsteroidsConfig;

namespace ECS.RunSystems.Services
{
    /// <summary>
    /// Хранит инфу для спавна астероидов
    /// </summary>
    public class AsteroidsService
    {
        public readonly AsteroidFactory AsteroidFactory;

        public AsteroidInfo LargeAsteroidInfo;
        public AsteroidInfo MediumAsteroidInfo;
        public AsteroidInfo SmallAsteroidInfo;

        public readonly int InitialAsteroidsCount;
        public readonly int MinAsteroids;
        public readonly int MaxAsteroids;
        public readonly int MaxSpawnAttempts = 20;
        public readonly float MinSafeDistanceFromPlayer = 25f;
        public readonly float MaxSpawnRadius = 40f;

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