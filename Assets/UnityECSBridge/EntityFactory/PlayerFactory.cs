using System;
using ECS.CommonModule.Aspects;
using Leopotam.EcsProto;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityECSBridge.EntityFactory
{
    /// <summary>
    /// Создает сущность игрока и добавляет на сущность компоненты
    /// </summary>
    public class PlayerFactory : IEntityFactory
    {
        private const int START_LIVES = 3;

        private readonly GameObject m_playerPrefab;
        private readonly Transform m_parent;

        //TODO: Убрать хардкод
        private readonly System.Numerics.Vector2 min = new(-35, -20);
        private readonly System.Numerics.Vector2 max = new(35, 20);

        private GameObject m_playerGo;

        public PlayerFactory(GameObject playerPrefabView, Transform parent)
        {
            m_playerPrefab = playerPrefabView;
            m_parent = parent;
        }

        [Obsolete("Убрать хардкод")]
        public ProtoEntity Create(ProtoWorld world)
        {
            var playerAspect = (PlayerAspect)world.Aspect(typeof(PlayerAspect));
            playerAspect.Tag.NewEntity(out var entity);
            playerAspect.Input.Input.Add(entity);
            ref var position = ref playerAspect.Move.MoveSub.Position.Add(entity);
            playerAspect.Move.Rotation.Add(entity);
            playerAspect.Move.MoveSub.Velocity.Add(entity);
            ref var trRef = ref playerAspect.Move.MoveSub.Transform.Add(entity);
            ref var radius = ref playerAspect.Radius.Add(entity);
            radius.Value = 2f;

            ref var playerScore = ref playerAspect.CurrentScore.Add(entity);
            playerScore.CurrentScore = 0;

            ref var playerHealth = ref playerAspect.CurrentHealth.Add(entity);
            playerHealth.CurrentHealth = START_LIVES;

            //TODO: как будто бы нужно что-то более общее
            ref var bounds = ref playerAspect.Move.MoveSub.Bounds.Add(entity);
            bounds.Min = min;
            bounds.Max = max;

            var unityVector2 = new Vector3(position.Position.X, position.Position.Y);

            m_playerGo = SpawnNew(unityVector2);
            m_playerGo.transform.position = unityVector2;

            trRef.Transform = m_playerGo.transform;

            return entity;
        }

        public void Destroy(ProtoEntity entity, ProtoWorld world)
        {
            m_playerGo.SetActive(false);

            world.DelEntity(entity);
        }

        private GameObject SpawnNew(Vector2 position)
        {
            return Object.Instantiate(m_playerPrefab, position, Quaternion.identity, m_parent.transform);
        }
    }
}