using ECS.CommonModule.EntityFactory;

namespace ECS.Services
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