using Configs.ECSWorldConfig;

namespace ECS.Services
{
    public class WorldInfoService
    {
        public readonly System.Numerics.Vector2 Min;
        public readonly System.Numerics.Vector2 Max;

        public WorldInfoService(WorldInfo worldInfo)
        {
            Min = new System.Numerics.Vector2(worldInfo.BoundsMin.x, worldInfo.BoundsMin.y);
            Max = new System.Numerics.Vector2(worldInfo.BoundsMax.x, worldInfo.BoundsMax.y);
        }
    }
}