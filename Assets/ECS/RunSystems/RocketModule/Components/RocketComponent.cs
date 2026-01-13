using Leopotam.EcsProto;

namespace ECS.RunSystems.RocketModule.Components
{
    public struct RocketComponent
    {
        public ProtoEntity TargetEntity;
        public float TurnSpeed;
        public float Speed;
    }
}