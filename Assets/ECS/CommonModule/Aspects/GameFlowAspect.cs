using ECS.RunSystems.GameFlowModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.CommonModule.Aspects
{
    public class GameFlowAspect : ProtoAspectInject
    {
        public ProtoPool<GameStateComponent> GameState;
        public ProtoPool<GameOverEvent> GameOver;
        public ProtoPool<StartGameEvent> Start;
        public ProtoPool<ResumeEvent> Resume;
        public ProtoPool<PauseEvent> Pause;
    }
}