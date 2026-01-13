using Configs.AsteroidsConfig;
using Configs.BulletConfig;
using Configs.ECSWorldConfig;
using Configs.PlayerConfig;
using Configs.RocketConfig;
using UnityEngine;

// ReSharper disable InconsistentNaming
namespace UnityECSBridge
{
    [CreateAssetMenu(fileName = "UnityWorldConfig", menuName = "Scriptable Objects/UnityWorldConfig")]
    public class UnityWorldConfig : ScriptableObject
    {
        public AsteroidsConfig AsteroidsConfig;
        public ECSWorldConfig EcsWorldConfig;
        public PlayerStatsConfig PlayerStats;
        public RocketConfig RocketConfig;
        public BulletConfig BulletConfig;

        public GameObject PlayerViewPrefab;
        public GameObject BulletViewPrefab;
        public GameObject BeamPrefab;
    }
}