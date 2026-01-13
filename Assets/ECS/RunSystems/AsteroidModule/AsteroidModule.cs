using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.ScoreModule;
using Leopotam.EcsProto;

namespace ECS.RunSystems.AsteroidModule
{
    public class AsteroidModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems.AddSystem(new AsteroidSpawnSystem());
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new AsteroidAspect() };
        public Type[] Dependencies() => new[] { typeof(ScoringModule) };
    }
}