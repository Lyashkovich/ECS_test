using System;
using UnityEngine;

namespace Configs.BulletConfig
{
    [CreateAssetMenu(menuName = "Configs/BulletConfig")]
    public class BulletConfig : ScriptableObject
    {
        public BulletInfo BulletInfo;
    }

    [Serializable]
    public class BulletInfo
    {
        public float BulletSpeed = 50f;
        public float BulletOffset = 3f;
        public float BulletLifetime = 2f;
    }
}