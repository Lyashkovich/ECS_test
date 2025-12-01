using ECS.ECSCommon.CommonComponents;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.ECSCommon
{
    public class ssss : MonoBehaviour
    {
        private ProtoWorld _world;
        private ProtoSystems _systems;

        void Start()
        {
            _world = new ProtoWorld(new MoveAspectTest());

            _systems = new ProtoSystems(_world);
            _systems.AddSystem(new MoveSystem()).Init();


            MoveAspectTest proto1 = (MoveAspectTest) _world.Aspect (typeof (MoveAspectTest));
            var pool = proto1.MovePool;

            ref MoveCompTest c1 = ref pool.NewEntity (out ProtoEntity entity);
        }

        void Update()
        {
            _systems?.Run();
        }

        void OnDestroy()
        {
            _systems.Destroy();
            _world.Destroy();
        }
    }
}