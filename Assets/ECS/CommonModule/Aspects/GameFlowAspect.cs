using ECS.RunSystems.GameFlowModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class GameFlowAspect : ProtoAspectInject
    {
        public ProtoPool<GameStateComponent> GameState;

        public ProtoPool<StartGameEvent> Start;
        public ProtoPool<PauseEvent> Pause;
        public ProtoPool<GameOverEvent> GameOver;
        public ProtoPool<ResumeEvent> Resume;
    }
}