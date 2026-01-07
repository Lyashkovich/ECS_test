using System;
using UnityEngine;

namespace Configs.RocketConfig
{
    [CreateAssetMenu(menuName = "Configs/RocketConfig")]
    public class RocketConfig : ScriptableObject
    {
        public RocketInfo RocketInfo;
        public GameObject RocketPrefab;
        public float RocketSpawnDelay;
    }

    [Serializable]
    public class RocketInfo
    {
        public float Speed = 10f;
        public float TurnSpeed = 100f;
        public float Radius = 1.5f;
        public short Score = 20;
    }
}