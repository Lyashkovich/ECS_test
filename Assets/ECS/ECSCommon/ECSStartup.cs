using System;
using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.Debug;
using ECS.InitSystems;
using ECS.RunSystems.InputGroupSystem.System;
using ECS.RunSystems.MovementGroupSystem.Systems;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge;
using UnityECSBridge.SyncSystems;
using UnityEngine;
using UnityEngine.Serialization;

namespace ECS.ECSCommon
{
    /// Класс-мост между ECS и Unity
    /// - Инициализация (Awake/Start):
    ///    Создает Мир (ProtoWorld) — контейнер для всех сущностей.
    ///    Создает Системы (ProtoSystems) — контейнер для логики.
    ///    Подключает системы: Добавляет в список нужные системы (движение, стрельба, инпут).
    ///    Внедряет сервисы: Передает в системы внешние данные, о которых ECS не знает.
    ///    Вызывает Init() у систем.
    /// - Цикл обновления (Update / FixedUpdate):
    ///    Каждый кадр Unity вызывает Update.
    ///    Внутри этого метода мы вызываем _systems.Run(). Это запускает цепочку выполнения всех активных ECS-систем.
    /// - Очистка (OnDestroy):
    ///    Крайне важно правильно уничтожить мир и системы при закрытии игры или смене сцены, чтобы не было утечек памяти.
    public class ECSStartup : MonoBehaviour
    {
        [SerializeField] private ECSWorldConfig m_ecsWorldConfig;
        [SerializeField] private GameObject m_player;
        [SerializeField] private UnityWorldConfig m_unityWorldConfig;

        [SerializeField] private PlayerInput m_input;
        private ProtoWorld m_world;

        private IProtoSystems m_runSystems;
        private IProtoSystems m_initSystems;

        private void Awake()
        {
            var cfg = new ProtoWorld.Config
            {
                Entities = m_ecsWorldConfig.Entities,
                RecycledEntities = m_ecsWorldConfig.RecycledEntities,
                Aspects = m_ecsWorldConfig.Aspects,
                Pools = m_ecsWorldConfig.Pools,
            };

            m_world = new ProtoWorld(new GameRootAspect(), cfg);

            m_initSystems = new ProtoSystems(m_world);

            m_initSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new PlayerInitSystem(m_player))
                .AddSystem(new AsteroidsInitSystem(m_unityWorldConfig, transform))
                .AddSystem(new ECSWorldDebugSystem(), -1)
                .Init();


            m_runSystems = new ProtoSystems(m_world);
            //TODO: разбить на модули
            m_runSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new PlayerInputSystem())
                .AddSystem(new MoveSystem())
                .AddSystem(new TransformSyncSystem())
                .AddSystem(new ECSWorldDebugSystem(), -1)
                .Init();

            m_input.Init(m_world);
        }

        private void Update()
        {
            m_runSystems?.Run();
        }

        private void OnDestroy()
        {
            m_initSystems?.Destroy();
            m_runSystems?.Destroy();
            m_world?.Destroy();
        }
    }
}