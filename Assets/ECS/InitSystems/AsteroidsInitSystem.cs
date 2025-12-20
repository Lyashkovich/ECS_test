using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;
using UnityECSBridge;
using UnityEngine;

namespace ECS.InitSystems
{
    public class AsteroidsInitSystem : IProtoInitSystem
    {
        private readonly AsteroidFactory m_asteroidFactory;

        //TODO
        private const int InitialCount = 8;

        public AsteroidsInitSystem(AsteroidFactory asteroidFactory)
        {
            m_asteroidFactory = asteroidFactory;
        }


        public void Init(IProtoSystems systems)
        {
            var world = systems.World();

            for (var i = 0; i < InitialCount; i++)
            {
                var pos = Random.insideUnitCircle.normalized * 12f;
                m_asteroidFactory.Create(world, pos, AsteroidSize.Large);
            }
        }
    }
}