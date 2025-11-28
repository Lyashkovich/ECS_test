using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.Scripts
{
    public class ESCStartup : MonoBehaviour
    {
        private ProtoWorld _world;
        private ProtoSystems _systems;

        private void Start()
        {


        }

        private void Update()
        {
            _systems.Run();
        }

        private void OnDestroy()
        {
            _systems?.Destroy();
            _world?.Destroy();
        }
    }
}