using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.CollisionModule.System;
using ECS.RunSystems.DestroyModule.Systems;
using ECS.RunSystems.LifetimeModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.CollisionModule
{
    public class CollisionModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new CollisionSystem())
                .AddSystem(new LifetimeSystem())
                .AddSystem(new PlayerLiveCheckerSystem());
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new PlayerAspect() };

        public Type[] Dependencies() => new[] { typeof(MovementModule.MovementModule) };
    }
}