using ECS.Test.Pool;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.Test.Aspect
{
    public class TestMovementAspect : IProtoAspect
    {
        private ProtoWorld world;

        public void Init(ProtoWorld w)
        {
            world = w;
            world.AddAspect(this);
            // Создание экземпляра пула с кешированием в поле аспекта.
            TestPositionPool pool = new();
            // Обязательная регистрация этого пула в мире.
            world.AddPool(pool);
        }

        public void PostInit()
        {
            Debug.LogError("PostInit");
        }

        public ProtoWorld World()
        {
            return world;
        }
    }
}