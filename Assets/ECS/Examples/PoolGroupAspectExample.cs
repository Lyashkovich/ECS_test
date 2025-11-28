using Leopotam.EcsProto;

namespace ECS.Examples
{
    //Аспекты могут выступать в качестве группировки уже существующих пулов:
    public class PoolGroupAspectExample : IProtoAspect
    {
        public ProtoPool<Component1> C1Pool;

        public void Init(ProtoWorld world)
        {
            world.AddAspect(this);
            if (!world.HasPool(typeof(Component1)))
            {
                // Создаем новый пул если не существует.
                C1Pool = new();
                world.AddPool(C1Pool);
            }
            else
            {
                // Получаем существующий пул.
                C1Pool = (ProtoPool<Component1>)world.Pool(typeof(Component1));
            }
        }

        public void PostInit()
        {
            throw new System.NotImplementedException();
        }

        public ProtoWorld World()
        {
            throw new System.NotImplementedException();
        }
    }
}