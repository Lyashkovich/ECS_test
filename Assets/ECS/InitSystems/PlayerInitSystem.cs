using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;

namespace ECS.InitSystems
{
    public class PlayerInitSystem : IProtoInitSystem
    {
        public void Init(IProtoSystems systems)
        {
            var playerFactory = new PlayerFactory();
            playerFactory.Create(systems.World());
        }
    }
}