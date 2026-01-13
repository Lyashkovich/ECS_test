using System;
using ECS.RunSystems.DebugModule;
using ECS.RunSystems.GameFlowModule.Systems;
using Leopotam.EcsProto;

namespace ECS.RunSystems.GameFlowModule
{
    public class GameFlowModule : IProtoModule
    {
        private readonly int m_debugSystemWeight;

        public GameFlowModule(int debugSystemWeight)
        {
            m_debugSystemWeight = debugSystemWeight;
        }

        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new GameFlowSystem())
                .AddSystem(new ECSWorldDebugSystem(), m_debugSystemWeight);
        }

        public IProtoAspect[] Aspects() => null;
        public Type[] Dependencies() => null;
    }
}