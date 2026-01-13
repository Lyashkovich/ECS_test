using System;
using Configs.ECSWorldConfig;
using ECS.CommonModule.Aspects;
using ECS.InitSystems;
using ECS.InitSystems.PlayerInitModule.Systems;
using ECS.RunSystems.AsteroidModule;
using ECS.RunSystems.CollisionModule.System;
using ECS.RunSystems.DebugModule;
using ECS.RunSystems.DestroyModule.Systems;
using ECS.RunSystems.GameFlowModule.Systems;
using ECS.RunSystems.InputModule.System;
using ECS.RunSystems.LifetimeModule.Systems;
using ECS.RunSystems.MovementModule.Systems;
using ECS.RunSystems.PlayerShootModule.Systems;
using ECS.RunSystems.RocketModule;
using ECS.RunSystems.RocketModule.Systems;
using ECS.RunSystems.ScoreModule.Systems;
using ECS.Services;
using GameUI;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge;
using UnityECSBridge.EntityFactory;
using UnityECSBridge.InputModule;
using UnityECSBridge.SyncModule;
using UnityEngine;

namespace ECS.CommonModule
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
        [SerializeField] private GameUIController m_uiController;

        [SerializeField] private float m_rocketSpawnDelay;

        private ProtoWorld m_world;
        private IProtoSystems m_runSystems;
        private IProtoSystems m_initSystems;

        private PlayerInfoService m_playerInfoService;
        private AsteroidsService m_asteroidsService;
        private RocketService m_rocketService;
        private BeamService m_beamService;
        private BulletService m_bulletService;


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
            m_playerInfoService = new PlayerInfoService(m_unityWorldConfig.PlayerStats.Value,
                new PlayerFactory(m_unityWorldConfig.PlayerViewPrefab, m_map.transform));

            m_bulletService =
                new BulletService(new BulletFactory(m_unityWorldConfig.BulletViewPrefab, m_map.transform));

            m_asteroidsService = new AsteroidsService(
                m_unityWorldConfig.AsteroidsConfig.AsteroidsSpawnInfo,
                m_unityWorldConfig.AsteroidsConfig.LargeAsteroidInfo,
                m_unityWorldConfig.AsteroidsConfig.MediumAsteroidInfo,
                m_unityWorldConfig.AsteroidsConfig.SmallAsteroidInfo,
                new AsteroidFactory(m_unityWorldConfig.AsteroidsConfig, m_map.transform));

            m_beamService = new BeamService(new BeamFactory(m_unityWorldConfig.BeamPrefab));

            m_rocketService = new RocketService(
                new RocketFactory(m_unityWorldConfig.RocketConfig.RocketPrefab, m_map.transform),
                m_unityWorldConfig.RocketConfig.RocketSpawnDelay, m_unityWorldConfig.RocketConfig.RocketInfo);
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
                .AddSystem(new PlayerInitSystem())
                .AddSystem(new SuperBeamRotationSyncSystem())
                .AddSystem(new GameFlowSystem())
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .AddService(m_beamService)
                .AddService(m_rocketService)
                .Init();
        }

        private void InitRunSystems()
        {
            m_runSystems = new ProtoSystems(m_world);

            //TODO: разбить на модули
            m_runSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new GameFlowSystem())
                //модуль ввода
                .AddSystem(new PlayerInputSystem())
                .AddSystem(new PlayerShootInputBulletSystem())
                //супероружие
                .AddSystem(new SuperBeamActivationSystem())
                .AddSystem(new SuperBeamCollisionSystem())
                .AddSystem(new SuperBeamCooldownSystem())
                .AddSystem(new SuperBeamDeactivationSystem())
                .AddSystem(new SuperBeamRotationSyncSystem())
                .AddSystem(new SuperBeamDestroySystem())
                // модуль передвижений
                .AddSystem(new MoveSystem())
                .AddSystem(new TeleportSystem())
                //Модуль коллизий
                .AddSystem(new CollisionSystem())
                .AddSystem(new LifetimeSystem())
                .AddSystem(new PlayerLiveCheckerSystem())
                //Модуль зачисления очков
                .AddSystem(new ScoreAwardSystem())
                .AddSystem(new DestroySystem())
                //Модуль астероидов
                .AddSystem(new AsteroidSpawnSystem())
                //модуль ракет
                .AddSystem(new RocketSpawnSystem())
                .AddSystem(new RocketAimingSystem())
                //модуль взаимодействия с визуалом
                .AddSystem(new TransformSyncSystem(), -1)
                .AddSystem(new ECSWorldDebugSystem(), -99)
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .AddService(m_bulletService)
                .AddService(m_beamService)
                .AddService(m_rocketService)
                .Init();
        }

        [Obsolete("Отказатсья от Bridge в таком виде")]
        private void InitUnityToECSBridgeComponent()
        {
            m_input.Init(m_world);
            m_uiController.Init(m_world);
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