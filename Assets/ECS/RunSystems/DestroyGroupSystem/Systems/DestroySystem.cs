using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.DestroyGroupSystem.Systems
{
    public class DestroySystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;

        public void Run()
        {
            foreach (var bulletEntity in m_aspect.BulletAspect.Destroy)
            {
                //TODO: разобраться с удалением сущностей + Замену OneFrame
                m_aspect.World.DelEntity(bulletEntity);

            }
        }
    }
}