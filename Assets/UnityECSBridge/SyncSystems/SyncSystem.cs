using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityECSBridge.RefComponents;
using UnityEngine;

namespace UnityECSBridge.SyncSystems
{
    public class SyncSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private readonly ProtoIt m_moveIt = new(It.Inc<TransformRef>());


        public void Run()
        {
            foreach (var e in m_moveIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(e);
                ref var trRef = ref m_aspect.MoveAspect.Transform.Get(e);

                trRef.Transform.localPosition = new Vector2(pos.Position.X, pos.Position.Y);

                if (m_aspect.PlayerAspect.Move.Rotation.Has(e))
                {
                    ref var rot = ref m_aspect.PlayerAspect.Move.Rotation.Get(e);
                    trRef.Transform.eulerAngles = new Vector3(0, 0, rot.Angle);
                }
            }

            //придумать как включать и выключать луч
            foreach (var beamE in m_aspect.SuperBeam.Tag)
            {
                if (!m_aspect.SuperBeam.IsActive.Has(beamE))
                {
                    continue;
                }

                //ref var dir = ref m_aspect.SuperBeam.Direction.Get(beamE);
                //Vector2 start = /* нос корабля */;
                //Vector2 end = start + GetForwardVector(dir.Angle) * dir.Length;
//
                //ref var lineRendererRef = ref m_aspect.SuperBeam.LineRendererRef.Get(beamE);  // добавь компонент с LineRenderer
                //var lr = lineRendererRef.Value;
                //lr.SetPosition(0, start);
                //lr.SetPosition(1, end);
                //lr.enabled = true;
            }
        }
    }
}