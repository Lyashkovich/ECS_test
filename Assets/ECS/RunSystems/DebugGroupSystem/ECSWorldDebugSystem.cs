using System;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEditor;
using UnityEngine;
using Vector3 = System.Numerics.Vector3;

namespace ECS.ECSCommon.Debug
{
    public class ECSWorldDebugSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect aspect;

        private ProtoWorld m_world;

        private string m_previousDebugInfo = "";

        public void Run()
        {
            var currentDebugInfo = GetWorldDebugInfo(m_world);

            if (currentDebugInfo != m_previousDebugInfo)
            {
                UnityEngine.Debug.Log(currentDebugInfo);
                m_previousDebugInfo = currentDebugInfo;
            }
        }


        public void Init(IProtoSystems systems)
        {
            m_world = systems.World();
        }

        private string GetWorldDebugInfo(ProtoWorld world)
        {
            var entityMasks = world.EntityMasks();
            var entityGens = world.EntityGens();

            var pools = world.Pools();
            var aspects = world.Aspects();


            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== ProtoWorld Debug Info ===");

            Slice<ProtoEntity> entities = new();
            world.AliveEntities(entities);

            for (int i = 0; i < entities.Len(); i++)
            {
                ProtoEntity entity = entities.Get(i);
                sb.AppendLine($"Entity {entity.ToString()}");

                Slice<object> components = new();
                world.EntityComponents(entity, components);

                for (int y = 0; y < components.Len(); y++)
                {
                    object component = components.Get(y);

                    if (component != null)
                    {
                        Type componentType = component.GetType();

                        sb.AppendLine(
                            $"   - Component[{y}] → {componentType.Name}"
                        );
                    }
                    else
                    {
                        sb.AppendLine(
                            $"   - Component[{y}] → <null>"
                        );
                    }
                }
            }

            sb.AppendLine($"Component pools: {pools.Len()}");

            for (var i = 0; i < pools.Len(); i++)
            {
                object pool = pools.Get(i);

                if (pool == null)
                {
                    continue;
                }

                Type poolType = pool.GetType();
                string componentName = "Unknown";

                if (poolType.IsGenericType)
                {
                    Type[] genericArgs = poolType.GetGenericArguments();

                    if (genericArgs.Length > 0)
                    {
                        componentName = genericArgs[0].Name;
                    }
                }

                sb.AppendLine($" - Pool[{i}] → {componentName}");
            }

            sb.AppendLine($"Aspects: {aspects.Count}");
            foreach (var kv in aspects)
            {
                sb.AppendLine($" - {kv.Key.Name}");
            }

            sb.AppendLine("=== END ===");

            return sb.ToString();
        }
    }
}