using ECS.CommonModule.Aspects;
using ECS.InitSystems.PlayerInitModule.Systems;
using ECS.RunSystems.AsteroidModule;
using ECS.RunSystems.CollisionModule;
using ECS.RunSystems.GameFlowModule;
using ECS.RunSystems.GameFlowModule.Systems;
using ECS.RunSystems.InputModule;
using ECS.RunSystems.MovementModule;
using ECS.RunSystems.RocketModule;
using ECS.RunSystems.ScoreModule;
using ECS.RunSystems.SuperBeamModule;
using ECS.RunSystems.SuperBeamModule.Systems;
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
    public class EcsStartup : MonoBehaviour
    {
        [SerializeField] private GameObject m_map;
        [SerializeField] private UnityWorldConfig m_unityWorldConfig;
        [SerializeField] private PlayerInput m_input;
        [SerializeField] private GameUIController m_uiController;

        private ProtoWorld m_world;
        private IProtoSystems m_runSystems;
        private IProtoSystems m_initSystems;

        private PlayerInfoService m_playerInfoService;
        private AsteroidsService m_asteroidsService;
        private RocketService m_rocketService;
        private BeamService m_beamService;
        private BulletService m_bulletService;
        private WorldInfoService m_worldInfoService;

        private TimeService timeService;


        private void Awake()
        {
            InitServices();
            InitWorld();
            InitInitSystems();
            InitRunSystems();

            InitUnityBridge();
        }


        private void InitServices()
        {
            timeService = new TimeService
            {
                DeltaTime = 1f
            };

            m_worldInfoService = new WorldInfoService(m_unityWorldConfig.EcsWorldConfig.WorldInfo);

            m_playerInfoService = new PlayerInfoService(m_unityWorldConfig.PlayerStats.Value,
                new PlayerFactory(m_unityWorldConfig.PlayerViewPrefab, m_map.transform, m_worldInfoService));

            m_bulletService =
                new BulletService(
                    new BulletFactory(m_unityWorldConfig.BulletViewPrefab, m_map.transform,
                        m_unityWorldConfig.BulletConfig.BulletInfo), m_unityWorldConfig.BulletConfig.BulletInfo);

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
                Entities = m_unityWorldConfig.EcsWorldConfig.Entities,
                RecycledEntities = m_unityWorldConfig.EcsWorldConfig.RecycledEntities,
                Aspects = m_unityWorldConfig.EcsWorldConfig.Aspects,
                Pools = m_unityWorldConfig.EcsWorldConfig.Pools,
            };

            m_world = new ProtoWorld(new GameRootAspect(), cfg);
        }

        private void InitInitSystems()
        {
            m_initSystems = new ProtoSystems(m_world);

            m_initSystems
                .AddModule(new AutoInjectModule())
                .AddSystem(new PlayerInitSystem())
                .AddSystem(new GameFlowSystem())
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .AddService(m_beamService)
                .AddService(m_rocketService)
                .AddService(timeService)
                .Init();
        }

        private void InitRunSystems()
        {
            m_runSystems = new ProtoSystems(m_world);

            m_runSystems
                .AddModule(new AutoInjectModule())
                .AddModule(new GameFlowModule(-99))
                .AddModule(new PlayerInputModule())
                .AddModule(new SuperBeamModule())
                .AddModule(new MovementModule())
                .AddModule(new CollisionModule())
                .AddModule(new ScoringModule())
                .AddModule(new AsteroidModule())
                .AddModule(new RocketModule())
                .AddModule(new TransformSyncModule(-1))
                .AddService(m_worldInfoService)
                .AddService(m_playerInfoService)
                .AddService(m_asteroidsService)
                .AddService(m_bulletService)
                .AddService(m_beamService)
                .AddService(m_rocketService)
                .AddService(timeService)
                .Init();
        }

        private void InitUnityBridge()
        {
            m_input.Init(m_world);
            m_uiController.Init(m_world);
        }

        private void Update()
        {
            m_runSystems?.Run();
            timeService.DeltaTime = Time.deltaTime;
            Time.timeScale = timeService.TimeScale;
        }

        private void OnDestroy()
        {
            m_initSystems?.Destroy();
            m_runSystems?.Destroy();
            m_world?.Destroy();
        }
    }
}