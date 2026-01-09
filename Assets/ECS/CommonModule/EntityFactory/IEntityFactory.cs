using Leopotam.EcsProto;

namespace ECS.CommonModule.EntityFactory
{
    public interface IEntityFactory
    {
        ProtoEntity Create(ProtoWorld world);
    }
}