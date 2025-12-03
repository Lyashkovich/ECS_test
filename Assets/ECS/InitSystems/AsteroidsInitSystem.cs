using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using UnityECSBridge;
using UnityEngine;

namespace ECS.InitSystems
{
    public class AsteroidsInitSystem : IProtoInitSystem
    {
        private UnityWorldConfig m_unityWorldConfig;
        private readonly Transform parent;

        public AsteroidsInitSystem(UnityWorldConfig unityWorldConfig, Transform transform)
        {
            m_unityWorldConfig = unityWorldConfig;
            parent = transform;
        }

        public void Init(IProtoSystems systems)
        {
            var asteroidFactory = new AsteroidFactory();
            asteroidFactory.Create(systems.World());
        }
    }
}