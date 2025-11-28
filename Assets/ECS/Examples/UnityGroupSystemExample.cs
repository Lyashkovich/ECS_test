using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.Examples
{
    public class UnityGroupSystemExample : MonoBehaviour
    {
        private ProtoWorld _world;
        private IProtoSystems _systems;

        void Start()
        {
            // Создаем окружение, подключаем системы.
            _world = new(new AspectExample());
            _systems = new ProtoSystems(_world);
            _systems
                .AddSystem(new SystemExample())
                // Можно подключить дополнительные миры.
                // .AddWorld (new ProtoWorld (new Aspect2 ()), "events")
                .Init();
        }

        void Update()
        {
            // Выполняем все подключенные системы.
            _systems?.Run();
        }

        void OnDestroy()
        {
            // Уничтожаем подключенные системы.
            _systems?.Destroy();
            _systems = null;
            // Очищаем окружение.
            _world?.Destroy();
            _world = null;
        }
    }
}