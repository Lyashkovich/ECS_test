using System;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.InitSystems
{
    public class AsteroidsInitSystem : IProtoInitSystem
    {
        [DI] private AsteroidsService m_info;
        private const float SPAWN_MIN_RADIUS = 20f;

        public void Init(IProtoSystems systems)
        {
            var world = systems.World();
            var random = new Random();

            for (var i = 0; i < m_info.InitialAsteroidsCount; i++)
            {
                var angle = random.NextDouble() * Math.PI * 2.0;

                m_info.AsteroidFactory.Create(world,
                    x: (float)Math.Cos(angle) * SPAWN_MIN_RADIUS,
                    y: (float)Math.Sin(angle) * SPAWN_MIN_RADIUS,
                    m_info.LargeAsteroidInfo);
            }
        }
    }
}