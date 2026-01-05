using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.ECSCommon.EntityFactory
{
    public class BeamFactory : IEntityFactory
    {
        private readonly GameObject m_beamPrefab;
        private GameObject m_beamGo;


        public BeamFactory(GameObject beamPrefab)
        {
            m_beamPrefab = beamPrefab;
        }


        public ProtoEntity Create(ProtoWorld world)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Создаёт луч и привязывает его к игроку
        /// </summary>
        public ProtoEntity CreateBeam(ProtoWorld world, ProtoEntity playerEntity,
            float length, float duration, float cooldown)
        {
            var beamAspect = (SuperBeamAspect)world.Aspect(typeof(SuperBeamAspect));

            beamAspect.Tag.NewEntity(out var beamEntity);

            // Прикрепляем к кораблю
            var playerAspect = world.Aspect<PlayerAspect>();
            ref var playerTrRef = ref playerAspect.Move.Move.Transform.Get(playerEntity);
            ref var owner = ref beamAspect.Owner.Add(beamEntity);
            owner.Owner = playerEntity;

            // Компоненты луча
            ref var dir = ref beamAspect.Direction.Add(beamEntity);
            ref var playerRot = ref playerAspect.Move.Rotation.Get(playerEntity);

            dir.Angle = playerRot.Angle;
            dir.Length = length;

            ref var dur = ref beamAspect.Duration.Add(beamEntity);
            dur.Duration = duration;

            beamAspect.IsActive.Add(beamEntity);

            ref var cd = ref beamAspect.Cooldown.Add(beamEntity);
            cd.Cooldown = cooldown;

            //TODO: вращение за кораблем не работает
            if (m_beamGo == null)
            {
                m_beamGo = SpawnNewBeam(playerTrRef.Transform);
                var lr = m_beamGo.GetComponent<LineRenderer>();
                ConfigureLineRenderer(lr);

                var startPos = Vector2.zero;
                var forward = AngleToVector2(dir.Angle);
                var endPos = startPos + forward * dir.Length;

                lr.SetPosition(0, new Vector3(startPos.x, startPos.y, 0f));
                lr.SetPosition(1, new Vector3(endPos.x, endPos.y, 0f));
            }


            m_beamGo.SetActive(true);
            m_beamGo.transform.SetParent(playerTrRef.Transform, false);
            m_beamGo.transform.localPosition = Vector3.zero;

            return beamEntity;
        }


        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            m_beamGo.SetActive(false);

            world.DelEntity(entity);
        }

        private GameObject SpawnNewBeam(Transform parent)
        {
            return Object.Instantiate(m_beamPrefab, Vector3.zero, Quaternion.identity, parent.transform);
        }


        private void ConfigureLineRenderer(LineRenderer lr)
        {
            lr.positionCount = 2;
            lr.startWidth = 0.6f;
            lr.endWidth = 0.3f;
            lr.startColor = new Color(0f, 1f, 1f, 0.8f);
            lr.endColor = new Color(0f, 0.8f, 1f, 0f);
            lr.alignment = LineAlignment.View;
            lr.useWorldSpace = false;
            lr.enabled = true;
        }

        private Vector2 AngleToVector2(float angle)
        {
            var rad = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        }
    }
}