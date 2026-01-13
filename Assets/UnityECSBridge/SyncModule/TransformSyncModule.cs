using System;
using Leopotam.EcsProto;

namespace UnityECSBridge.SyncModule
{
    public class TransformSyncModule : IProtoModule
    {
        private readonly int m_systemWeight;

        public TransformSyncModule(int weight)
        {
            m_systemWeight = weight;
        }

        public void Init(IProtoSystems systems)
        {
            systems.AddSystem(new TransformSyncSystem(), m_systemWeight);
        }

        public IProtoAspect[] Aspects() => null;

        public Type[] Dependencies() => new[]
        {
            typeof(ECS.RunSystems.MovementModule.MovementModule)
        };
    }
}