using ECS.RunSystems.MovementModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.MovementModule.Aspect
{
    /// <summary>
    /// Аспект сложного не равномерного, не прямолинейного движения сущности
    /// Использует вложенную инициализацию аспекта MoveAspect
    /// </summary>
    public class PlayerMoveSubAspect : ProtoAspectInject
    {
        public ProtoPool<RotationComponent> Rotation;
        public readonly MoveSubAspect MoveSub;
    }
}