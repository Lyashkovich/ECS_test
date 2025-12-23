using ECS.ECSCommon.EntityFactory;

namespace ECS.RunSystems.Services
{
    public class BulletService
    {
        public readonly BulletFactory BulletFactory;

        public BulletService(BulletFactory bulletFactory)
        {
            BulletFactory = bulletFactory;
        }
    }
}