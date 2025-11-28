using Leopotam.EcsProto;

namespace ECS.Examples
{
    //Является контейнером для компонентов,
    //предоставляет апи для добавления / запроса / удаления компонентов на сущности:
    public class PoolExample : ProtoPool<Component1>
    {
        // Правильный способ доступа к пулу.
        // Aspect1 proto1 = (Aspect1) world.Aspect (typeof (Aspect1));
        // pool = proto1.C1Pool;
    }
}