using Leopotam.EcsProto;

namespace ECS.ECSCommon.EntityFactory
{
    public interface IEntityFactory
    {
        ProtoEntity Create(ProtoWorld world);
    }
}