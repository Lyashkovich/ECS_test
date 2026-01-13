using Configs.AsteroidsConfig;
using Configs.PlayerConfig;
using Configs.RocketConfig;
using UnityEngine;

namespace UnityECSBridge
{
    [CreateAssetMenu(fileName = "UnityWorldConfig", menuName = "Scriptable Objects/UnityWorldConfig")]
    public class UnityWorldConfig : ScriptableObject
    {
        //Data
        public PlayerStatsConfig PlayerStats;
        public AsteroidsConfig AsteroidsConfig;
        public RocketConfig RocketConfig;

        //View
        public GameObject PlayerViewPrefab;
        public GameObject BulletViewPrefab;

        public GameObject BeamPrefab;

    }
}