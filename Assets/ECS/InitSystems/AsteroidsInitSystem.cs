using ECS.ECSCommon.EntityFactory;
using Leopotam.EcsProto;

namespace ECS.InitSystems
{
    public class AsteroidsInitSystem : IProtoInitSystem
    {
        public void Init(IProtoSystems systems)
        {
            var asteroidFactory = new AsteroidFactory();
            asteroidFactory.Create(systems.World());
        }
    }
}