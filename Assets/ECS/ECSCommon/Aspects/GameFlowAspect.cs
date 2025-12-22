using ECS.ECSCommon.Components;
using ECS.ECSCommon.Components.GameState;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.ECSCommon.Aspects
{
    public class GameFlowAspect : ProtoAspectInject
    {
        public ProtoPool<GameStateComponent> GameState;

        public ProtoPool<StartGameEvent> Start;
        public ProtoPool<PauseEvent> Pause;
        public ProtoPool<ResumeEvent> Resume;
        public ProtoPool<RestartEvent> Restart;
        public ProtoPool<QuitToMenuEvent> Quit;
    }
}