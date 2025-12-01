using Leopotam.EcsProto;

namespace ECS.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Модульный аспект передвижений
    /// </summary>
    public class MovementModuleAspect : IProtoAspect
    {
        private ProtoWorld m_world;

        public readonly MoveAspect MoveAspect = new();
        public readonly PlayerMoveAspect PlayerAspect = new();

        public void Init(ProtoWorld world)
        {
            m_world = world;
            world.AddAspect(this);

            MoveAspect.Init(world);
            PlayerAspect.Init(world);
        }

        public void PostInit()
        {
            MoveAspect.PostInit();
            PlayerAspect.PostInit();
        }

        public ProtoWorld World()
        {
            return m_world;
        }
    }
}