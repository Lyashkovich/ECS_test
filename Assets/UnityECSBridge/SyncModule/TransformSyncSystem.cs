using ECS.CommonModule.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;
using UnityEngine;

namespace UnityECSBridge.SyncModule
{
    public class TransformSyncSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private readonly ProtoIt m_moveIt = new(It.Inc<TransformRef>());

        public void Run()
        {
            foreach (var e in m_moveIt)
            {
                ref var pos = ref m_aspect.MoveSubAspect.Position.Get(e);
                ref var trRef = ref m_aspect.MoveSubAspect.Transform.Get(e);

                trRef.Transform.localPosition = new Vector2(pos.Position.X, pos.Position.Y);

                if (m_aspect.PlayerAspect.Move.Rotation.Has(e))
                {
                    ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                    trRef.Transform.eulerAngles = new Vector3(0, 0, rot.Angle);
                }

                if (m_aspect.RocketAspect.Rotate.Has(e))
                {
                    ref var rot = ref m_aspect.RocketAspect.Rotate.Get(e);
                    trRef.Transform.eulerAngles = new Vector3(0, 0, rot.Angle);
                }
            }
        }
    }
}