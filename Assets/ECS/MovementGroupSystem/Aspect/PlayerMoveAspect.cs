using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.MovementGroupSystem.Components;
using Leopotam.EcsProto;

namespace ECS.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Аспект сложного не равномерного, не прямолинейного движения сущности
    /// Использкет вложенную инициализацию аспекта MoveAspect
    /// (ПОКА ЧТО ТОЛЬКО ДЛЯ КОРАБЛЯ ИГРОКА)
    /// </summary>
    public class PlayerMoveAspect : IProtoAspect
    {
        private ProtoWorld m_world;

        public MoveAspect MoveAspect;

        public ProtoPool<RotationComponent> RotationPool;
        public ProtoPool<PlayerTag> PlayerTagPool;

        public void Init(ProtoWorld world)
        {
            m_world = world;
            world.AddAspect(this);

            var moveAspect = (MoveAspect)world.Aspect(typeof(MoveAspect));
            MoveAspect = moveAspect;

            var moduleAspect = (MovementModuleAspect)world.Aspect(typeof(MovementModuleAspect));
            RotationPool = moduleAspect.PlayerAspect.RotationPool;
            PlayerTagPool = moduleAspect.PlayerAspect.PlayerTagPool;
        }

        public void PostInit()
        {
            MoveAspect.PostInit();
        }

        public ProtoWorld World()
        {
            return m_world;
        }
    }
}