using ECS.ECSCommon.Aspects;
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

            // === Супер-луч (отдельные сущности) ===
            foreach (var beamE in m_aspect.SuperBeam.Tag)
            {
                var isActive = m_aspect.SuperBeam.IsActive.Has(beamE);

                ref var lrRef = ref m_aspect.SuperBeam.LineRenderer.Get(beamE);
                var lr = lrRef.LineRenderer;
                lr.enabled = isActive;

                if (!isActive)
                {
                    continue;
                }

                var startPos = Vector2.zero;
                ref var dir = ref m_aspect.SuperBeam.Direction.Get(beamE);

                var forward = AngleToVector2(dir.Angle);
                var endPos = startPos + forward * dir.Length;

                lr.SetPosition(0, new Vector3(startPos.x, startPos.y, 0f));
                lr.SetPosition(1, new Vector3(endPos.x, endPos.y, 0f));
            }
        }

        private Vector2 AngleToVector2(float angle)
        {
            var rad = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        }
    }
}