using UnityEngine;

namespace UnityECSBridge
{
    [CreateAssetMenu(fileName = "UnityWorldConfig", menuName = "Scriptable Objects/UnityWorldConfig")]
    public class UnityWorldConfig : ScriptableObject
    {
        public GameObject PlayerViewPrefab;
        public GameObject AsteroidViewPrefab;
    }
}