using System;
using ECS.RunSystems.DestroyModule.Systems;
using ECS.RunSystems.ScoreModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.ScoreModule
{
    public class ScoringModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new ScoreAwardSystem())
                .AddSystem(new DestroySystem());
        }

        public IProtoAspect[] Aspects() => null;

        public Type[] Dependencies() => new[] { typeof(CollisionModule.CollisionModule) };
    }
}