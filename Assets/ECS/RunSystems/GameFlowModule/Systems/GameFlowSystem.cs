using ECS.CommonModule.Aspects;
using ECS.RunSystems.GameFlowModule.Components;
using ECS.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.GameFlowModule.Systems
{
    public class GameFlowSystem : IProtoInitSystem, IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private TimeService m_timeService;

        [DI] private readonly ProtoIt m_gameFlowIt = new(It.Inc<GameStateComponent>());

        public void Init(IProtoSystems systems)
        {
            ref var gameState = ref m_aspect.GameFlowAspect.GameState.NewEntity(out _);
            gameState.CurrentGameStateEnum = GameStateEnum.Playing;
        }

        public void Run()
        {
            foreach (var e in m_gameFlowIt)
            {
                var gameFlow = m_aspect.GameFlowAspect;
                ref var gameState = ref gameFlow.GameState.Get(e);

                if (gameFlow.Start.Has(e))
                {
                    gameFlow.Start.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Playing;
                    OnGameStartedOrResumed();
                }

                if (gameFlow.Pause.Has(e))
                {
                    gameFlow.Pause.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Paused;
                    OnGamePaused();
                }

                if (gameFlow.Resume.Has(e))
                {
                    gameFlow.Resume.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.Playing;

                    OnGameStartedOrResumed();
                }

                if (gameFlow.GameOver.Has(e))
                {
                    gameFlow.GameOver.Del(e);
                    gameState.CurrentGameStateEnum = GameStateEnum.GameOver;

                    ClearWorld();
                }
            }
        }

        private void OnGameStartedOrResumed()
        {
            m_timeService.TimeScale = 1f;
        }

        private void OnGamePaused()
        {
            m_timeService.TimeScale = 0f;
        }

        private void ClearWorld()
        {
            m_timeService.TimeScale = 0f;
            ClearAllEntities();
        }

        private void ClearAllEntities()
        {
            foreach (var e in m_aspect.PlayerAspect.Tag)
            {
                m_world.DelEntity(e);
            }

            foreach (var e in m_aspect.BulletAspect.BulletTag)
            {
                m_world.DelEntity(e);
            }

            foreach (var e in m_aspect.AsteroidAspect.Tag)
            {
                m_world.DelEntity(e);
            }
        }
    }
}