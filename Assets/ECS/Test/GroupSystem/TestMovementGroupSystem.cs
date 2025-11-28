using ECS.Test.Aspect;
using ECS.Test.Systems;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.Test.GroupSystem
{
    public class TestMovementGroupSystem : MonoBehaviour
    {
        private ProtoWorld world;
        private ProtoSystems runSystems;


        void Awake()
        {
            world = new ProtoWorld(new TestMovementAspect());
        }

        void Start()
        {
            runSystems = new ProtoSystems(world);
            runSystems.AddSystem(new TestMovementSystemType()).Init();
        }

        void Update()
        {
            runSystems?.Run();
        }

        void OnDestroy()
        {
            runSystems?.Destroy();
            world?.Destroy();
        }
    }
}