using System;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.Debug;
using ECS.ECSCommon.EntityFactory;
using ECS.ECSCommon.Systems;
using ECS.InitSystems;
using ECS.RunSystems.AsteroidSpawnSystem;
using ECS.RunSystems.CollisionGroupSystem.System;
using ECS.RunSystems.DestroyGroupSystem;
using ECS.RunSystems.DestroyGroupSystem.Systems;
using ECS.RunSystems.InputGroupSystem.System;
using ECS.RunSystems.LifetimeGroupSystem.Systems;
using ECS.RunSystems.MovementGroupSystem.Systems;
using ECS.RunSystems.PlayerShootSystem.Systems;
using ECS.RunSystems.Services;
using GameConfig.AsteroidsConfig;
using GameConfig.PlayerConfig;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge;
using UnityECSBridge.SyncSystems;
using UnityEngine;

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
        [SerializeField] private GameObject m_map;

        [SerializeField] private UnityWorldConfig m_unityWorldConfig;
        [SerializeField] private PlayerInput m_input;

        private ProtoWorld m_world;
        private IProtoSystems m_runSystems;
        private IProtoSystems m_initSystems;

        private PlayerInfoService m_playerInfoService;
        private AsteroidsService m_asteroidsService;
        private BulletFactory m_bulletFactory;
        private PlayerFactory m_playerFactory;

        private void Awake()
        {
            InitServices();
            InitWorld();
            InitInitSystems();
            InitRunSystems();

            //TODO: отказаться
            InitUnityToECSBridgeComponent();
        }

        private void InitServices()
        {
            m_playerInfoService = new PlayerInfoService
            {
                PlayerInfo = new PlayerInfo()
                {
                    Health = m_unityWorldConfig.PlayerStats.Value.Health,
                    PlayerTurnSpeed = m_unityWorldConfig.PlayerStats.Value.PlayerTurnSpeed,
                    ThrustPower = m_unityWorldConfig.PlayerStats.Value.ThrustPower,
                    AttenuationPower = m_unityWorldConfig.PlayerStats.Value.AttenuationPower,
                    GunsCount = m_unityWorldConfig.PlayerStats.Value.GunsCount
                }
            };


            m_bulletFactory = new BulletFactory(m_unityWorldConfig.BulletViewPrefab, m_map.transform);

            var asteroidFactory =
                new AsteroidFactory(m_unityWorldConfig.LargeAsteroidViewPrefab,
                    m_unityWorldConfig.MediumAsteroidViewPrefab,
                    m_unityWorldConfig.SmallAsteroidViewPrefab,
                    m_map.transform);

            m_asteroidsService = new AsteroidsService(
                m_unityWorldConfig.AsteroidsConfig.AsteroidsSpawnInfo,
                m_unityWorldConfig.AsteroidsConfig.LargeAsteroidInfo,
                m_unityWorldConfig.AsteroidsConfig.MediumAsteroidInfo,
                m_unityWorldConfig.AsteroidsConfig.SmallAsteroidInfo, asteroidFactory);

            m_playerFactory = new PlayerFactory(m_unityWorldConfig.PlayerViewPrefab, m_map.transform);
        }

        private void InitWorld()
        {
            var cfg = new ProtoWorld.Config
            {
                Entities = m_ecsWorldConfig.Entities,
                RecycledEntities = m_ecsWorldConfig.RecycledEntities,
                Aspects = m_ecsWorldConfig.Aspects,
                Pools = m_ecsWorldConfig.Pools,
            };

            m_world = new ProtoWorld(new GameRootAspect(), cfg);
        }

        private void InitInitSystems()
        {
            m_initSystems = new ProtoSystems(m_world);

            m_initSystems
                .AddModule(new AutoInjectModule())
                //.AddSystem(new PlayerInputSystem())
                .AddSystem(new PlayerInitSystem(m_playerFactory))
                .AddSystem(new AsteroidsInitSystem())
                //.AddSystem(new ECSWorldDebugSystem(), -1)
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .Init();
        }

        private void InitRunSystems()
        {
            m_runSystems = new ProtoSystems(m_world);

            //TODO: разбить на модули
            m_runSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new GameFlowSystem())
                .AddSystem(new PlayerInputSystem())
                .AddSystem(new PlayerShootSystem(m_bulletFactory))
                .AddSystem(new MoveSystem())
                .AddSystem(new TeleportSystem())
                .AddSystem(new CollisionSystem())
                .AddSystem(new LifetimeSystem())
                .AddSystem(new PlayerLiveCheckerSystem())
                .AddSystem(new DestroySystem(m_bulletFactory, m_playerFactory))
                .AddSystem(new AsteroidSpawnSystem())
                .AddSystem(new TransformSyncSystem(), -1)
                .AddSystem(new ECSWorldDebugSystem(), -99)
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .Init();
        }

        [Obsolete("Отказатсья от Bridge в таком виде")]
        private void InitUnityToECSBridgeComponent()
        {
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