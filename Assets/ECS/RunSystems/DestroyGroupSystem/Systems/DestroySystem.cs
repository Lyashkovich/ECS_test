using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.DestroyGroupSystem.Systems
{
    public class DestroySystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;
        [DI] ProtoWorld m_protoWorld;

        public void Run()
        {
            var bullet = m_aspect.BulletAspect;

            foreach (var e in bullet.Destroy)
            {
                m_aspect.BulletAspect.Destroy.Del(e);
                m_protoWorld.DelEntity(e);
            }
        }
    }
}