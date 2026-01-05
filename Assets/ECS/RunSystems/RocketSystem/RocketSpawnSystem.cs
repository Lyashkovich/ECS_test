using System;
using ECS.ECSCommon.Aspects;
using ECS.RunSystems.Services;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;
using Random = System.Random;
using Vector2 = System.Numerics.Vector2;

namespace ECS.RunSystems.RocketSystem
{
    public class RocketSpawnSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_world;
        [DI] private RocketService m_rocketService;

        private float m_spawnTimer;
        private readonly Random m_random = new();

        public void Run()
        {
            m_spawnTimer -= Time.deltaTime;

            if (m_spawnTimer > 0f)
            {
                return;
            }

            var safePosition = new UnityEngine.Vector2();

            foreach (var playerE in m_aspect.PlayerAspect.Tag)
            {
                m_rocketService.RocketFactory.Create(m_world, safePosition, 0, playerE);
            }


            m_spawnTimer = m_rocketService.SpawnDelay;
        }
    }
}