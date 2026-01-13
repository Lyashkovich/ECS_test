using System;
using ECS.CommonModule.Aspects;
using ECS.RunSystems.CollisionModule.System;
using ECS.RunSystems.InputModule;
using ECS.RunSystems.InputModule.System;
using ECS.RunSystems.SuperBeamModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.SuperBeamModule
{
    public class SuperBeamModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new PlayerShootInputBulletSystem())
                .AddSystem(new SuperBeamActivationSystem())
                .AddSystem(new SuperBeamCooldownSystem())
                .AddSystem(new SuperBeamRotationSyncSystem())
                .AddSystem(new SuperBeamCollisionSystem())
                .AddSystem(new SuperBeamDeactivationSystem())
                .AddSystem(new SuperBeamDestroySystem());
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[]
        {
            /*new PlayerAspect(),*/ new SuperBeamAspect()
        };

        public Type[] Dependencies() => new[] { typeof(PlayerInputModule) };
    }
}