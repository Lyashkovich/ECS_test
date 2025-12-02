using ECS.MovementGroupSystem.Aspect;
using ECS.RunSystems.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.MovementGroupSystem.Aspect
{
    /// <summary>
    /// Аспект сложного не равномерного, не прямолинейного движения сущности
    /// Использкет вложенную инициализацию аспекта MoveAspect
    /// (ПОКА ЧТО ТОЛЬКО ДЛЯ КОРАБЛЯ ИГРОКА)
    /// </summary>
    public class PlayerMoveAspect : ProtoAspectInject
    {
        public ProtoPool<RotationComponent> Rotation;
        public readonly MoveAspect Move;
    }
}