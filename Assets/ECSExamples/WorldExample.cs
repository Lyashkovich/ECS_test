using Leopotam.EcsProto;

namespace ECS.Examples
{
    //Является контейнером для всех сущностей, данные каждого экземпляра уникальны и изолированы от других миров.

    // ВАЖНО! Необходимо вызывать ProtoWorld.Destroy() у экземпляра мира если он больше не нужен.
    public class WorldExample : ProtoWorld
    {
        public WorldExample(IProtoAspect aspect, Config cfg = new Config()) : base(aspect, cfg)
        {
            // ВАЖНО! Мир не может существовать хотя бы без одного аспекта.
        }
    }
}