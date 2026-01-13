using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.RocketModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.RocketModule
{
    public class RocketModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new RocketSpawnSystem())
                .AddSystem(new RocketAimingSystem());
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new RocketAspect() };
        public Type[] Dependencies() => new[] { typeof(AsteroidModule.AsteroidModule) };
    }
}