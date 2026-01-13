using Configs.BulletConfig;
using UnityECSBridge.EntityFactory;

namespace ECS.Services
{
    public class BulletService
    {
        public readonly BulletFactory BulletFactory;
        public readonly BulletInfo BulletInfo;

        public BulletService(BulletFactory bulletFactory, BulletInfo bulletInfo)
        {
            BulletFactory = bulletFactory;
            BulletInfo = bulletInfo;
        }
    }
}