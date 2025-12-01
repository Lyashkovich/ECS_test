using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.MovementGroupSystem.Aspect;
using ECS.MovementGroupSystem.Components;
using Leopotam.EcsProto;

namespace ECS.ECSCommon.CommonComponents
{
    /// <summary>
    /// Контейнер Аспектов
    /// </summary>
    public class GameRootAspect : IProtoAspect
    {
        private ProtoWorld m_world;

        public readonly MovementModuleAspect MovementModule = new MovementModuleAspect();

        public readonly ProtoPool<PositionComponent> PositionPool = new();
        public readonly ProtoPool<VelocityComponent> VelocityPool = new();
        public readonly ProtoPool<RotationComponent> RotationPool = new();
        public readonly ProtoPool<PlayerTag> PlayerTagPool = new();



        public void Init(ProtoWorld world)
        {
            m_world = world;
            world.AddAspect(this);

            world.AddPool(PositionPool);
            world.AddPool(VelocityPool);
            world.AddPool(RotationPool);
            world.AddPool(PlayerTagPool);

            MovementModule.Init(world);
        }

        public void PostInit()
        {
            MovementModule.PostInit();
        }

        public ProtoWorld World()
        {
            return m_world;
        }
    }
}