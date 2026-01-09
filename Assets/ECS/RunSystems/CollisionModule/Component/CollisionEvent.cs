using Leopotam.EcsProto;

namespace ECS.RunSystems.CollisionModule.Component
{
    /// <summary>
    /// Компонент маркер столкновения сущностей
    /// </summary>
    public struct CollisionEvent
    {
        public ProtoEntity OtherEntity;
    }
}