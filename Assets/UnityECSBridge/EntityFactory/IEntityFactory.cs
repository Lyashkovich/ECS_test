using Leopotam.EcsProto;

namespace UnityECSBridge.EntityFactory
{
    public interface IEntityFactory
    {
        ProtoEntity Create(ProtoWorld world);
    }
}