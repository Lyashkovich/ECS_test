using System;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.Debug;
using ECS.ECSCommon.EntityFactory;
using ECS.InitSystems;
using ECS.RunSystems.AsteroidSpawnSystem;
using ECS.RunSystems.CollisionGroupSystem.System;
using ECS.RunSystems.DestroyGroupSystem.Systems;
using ECS.RunSystems.InputGroupSystem.System;
using ECS.RunSystems.LifetimeGroupSystem.Systems;
using ECS.RunSystems.MovementGroupSystem.Systems;
using ECS.RunSystems.PlayerShootSystem.Systems;
using ECS.RunSystems.Services;
using GameConfig.PlayerConfig;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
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
        [SerializeField] private PlayerStatsConfig m_playerStats;
        [SerializeField] private GameObject m_map;
        [SerializeField] private GameObject m_player;

        [SerializeField] private GameObject m_bullet;

        //ASTEROIDs
        [SerializeField] private GameObject m_smallAsteroid;
        [SerializeField] private GameObject m_mediumAsteroid;
        [SerializeField] private GameObject m_largeAsteroid;
        [SerializeField] private UnityWorldConfig m_unityWorldConfig;

        [SerializeField] private PlayerInput m_input;
        private ProtoWorld m_world;

        private IProtoSystems m_runSystems;
        private IProtoSystems m_initSystems;

        private PlayerInfoService m_playerInfoService;


        private BulletFactory m_bulletFactory;
        private AsteroidFactory m_asteroidFactory;


        private void Awake()
        {
            InitServices();
            InitWorld();
            InitInitSystems();
            InitRunSystems();

            //TODO: отказаться
            InitUnityToECSBridgeComponent();
        }


        //TODO: создавать сразу Config?
        private void InitServices()
        {
            m_playerInfoService = new PlayerInfoService
            {
                PlayerInfo = new PlayerInfo()
                {
                    Health = m_playerStats.Value.Health,
                    PlayerTurnSpeed = m_playerStats.Value.PlayerTurnSpeed,
                    ThrustPower = m_playerStats.Value.ThrustPower,
                    AttenuationPower = m_playerStats.Value.AttenuationPower,
                    GunsCount = m_playerStats.Value.GunsCount
                }
            };

            m_bulletFactory = new BulletFactory(m_bullet, m_map.transform);
            m_asteroidFactory =
                new AsteroidFactory(m_largeAsteroid, m_mediumAsteroid, m_smallAsteroid, m_map.transform);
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
                .AddSystem(new PlayerInputSystem())
                .AddSystem(new PlayerInitSystem(m_player))
                .AddSystem(new AsteroidsInitSystem(m_asteroidFactory))
                .AddSystem(new ECSWorldDebugSystem(), -1)
                .AddService(m_playerInfoService)
                .Init();
        }

        private void InitRunSystems()
        {
            m_runSystems = new ProtoSystems(m_world);
            //TODO: разбить на модули
            m_runSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new PlayerInputSystem())
                .AddSystem(new PlayerShootSystem(m_bulletFactory))
                .AddSystem(new MoveSystem())
                .AddSystem(new TeleportSystem())
                .AddSystem(new CollisionSystem(m_asteroidFactory))
                .AddSystem(new LifetimeSystem())
                .AddSystem(new DestroySystem(m_bulletFactory, m_asteroidFactory))
                .AddSystem(new AsteroidSpawnSystem(m_asteroidFactory))
                .AddSystem(new TransformSyncSystem(), -1)
                .AddSystem(new ECSWorldDebugSystem(), -99)
                .AddService(m_playerInfoService)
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