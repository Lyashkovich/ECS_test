using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.MovementModule.Aspect;
using ECS.RunSystems.MovementModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.MovementModule
{
    public class MovementModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new MoveSystem())
                .AddSystem(new TeleportSystem());
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new MoveSubAspect(), new BulletAspect() };
        public Type[] Dependencies() => null;
    }
}