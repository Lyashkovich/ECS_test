using ECS.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Аспект простого равномерного, прямолинейного движения сущности
    /// </summary>
    public class MoveAspect : IProtoAspect
    {
        public ProtoPool<PositionComponent> PositionPool;
        public ProtoPool<VelocityComponent> VelocityPool;

        private ProtoWorld m_world;

        public void Init(ProtoWorld world)
        {
            m_world = world;
            world.AddAspect(this);

            var moduleAspect = (MovementModuleAspect)world.Aspect(typeof(MovementModuleAspect));

            PositionPool = moduleAspect.MoveAspect.PositionPool;
            VelocityPool = moduleAspect.MoveAspect.VelocityPool;
        }

        public void PostInit()
        {
        }

        public ProtoWorld World()
        {
            return m_world;
        }
    }
}