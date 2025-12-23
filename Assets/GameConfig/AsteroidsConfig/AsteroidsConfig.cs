using System;
using ECS.ECSCommon.CommonComponents.TagComponents;
using UnityEngine;

// ReSharper disable InconsistentNaming
namespace GameConfig.AsteroidsConfig
{
    [CreateAssetMenu(menuName = "Configs/AsteroidsConfig")]
    public class AsteroidsConfig : ScriptableObject
    {
        public AsteroidInfo LargeAsteroidInfo;
        public AsteroidInfo MediumAsteroidInfo;
        public AsteroidInfo SmallAsteroidInfo;

        public GameObject SmallAsteroidViewPrefab;
        public GameObject MediumAsteroidViewPrefab;
        public GameObject LargeAsteroidViewPrefab;

        public AsteroidsSpawnInfo AsteroidsSpawnInfo;
    }

    [Serializable]
    public class AsteroidInfo
    {
        public AsteroidSize Size;
        public int Health;
        public float Speed;
        public float Radius;
        public float Score;
    }

    [Serializable]
    public class AsteroidsSpawnInfo
    {
        public int InitialAsteroidsCount = 4;

        public int MinAsteroids = 4;
        public int MaxAsteroids = 10;

        public float SpawnDelay = 1.5f;
    }
}