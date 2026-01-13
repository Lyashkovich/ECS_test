using System;
using ECS.RunSystems.InputModule.System;
using Leopotam.EcsProto;

namespace ECS.RunSystems.InputModule
{
    public class PlayerInputModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems.AddSystem(new PlayerInputSystem());
        }

        public IProtoAspect[] Aspects() => null;

        public Type[] Dependencies() => null;
    }
}