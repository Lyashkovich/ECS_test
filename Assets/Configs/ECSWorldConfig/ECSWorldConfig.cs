using System;
using UnityEngine;

namespace Configs.ECSWorldConfig
{
    [CreateAssetMenu(fileName = "ECSWorldConfig", menuName = "Scriptable Objects/ECSWorldConfig")]
    public class ECSWorldConfig : ScriptableObject
    {
        public string WorldName = "default";

        public int Entities = 256;
        public int RecycledEntities = 256;
        public int Aspects = 4;
        public int Pools = 256;

        internal const int EntitiesDefault = 256;
        internal const int RecycledEntitiesDefault = 256;
        internal const int AspectsDefault = 4;
        internal const int PoolsDefault = 256;

        public WorldInfo WorldInfo;

    }

    [Serializable]
    public class WorldInfo
    {
        public Vector2 BoundsMin = new(-35, -20);
        public Vector2 BoundsMax = new(35, 20);
    }
}