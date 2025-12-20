using UnityEngine;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.CommonComponents.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;


namespace ECS.RunSystems.MovementGroupSystem.Systems
{
    public class TeleportSystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;
        [DI] ProtoWorld m_protoWorld;

        [DI] private readonly ProtoIt m_playerIt = new(It.Inc<PlayerTag>());
        [DI] private readonly ProtoIt m_asteroidsIt = new(It.Inc<AsteroidTag>());


        public void Run()
        {
            // Игрок
            foreach (var e in m_playerIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(e);

                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(e);

                ref var bounds = ref m_aspect.MoveAspect.Bounds.Get(e);

                pos.Position = WrapPosition(pos.Position, bounds.Min, bounds.Max);
            }

            foreach (var e in m_asteroidsIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(e);

                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(e);

                ref var bounds = ref m_aspect.AsteroidAspect.Move.Bounds.Get(e);

                pos.Position = WrapPosition(pos.Position, bounds.Min, bounds.Max);
            }
        }

        private Vector2 WrapPosition(Vector2 pos, Vector2 min, Vector2 max)
        {
            var width = max.x - min.x;
            var height = max.y - min.y;

            if (pos.x > max.x)
            {
                pos.x -= width;
            }
            else if (pos.x < min.x)
            {
                pos.x += width;
            }

            if (pos.y > max.y)
            {
                pos.y -= height;
            }
            else if (pos.y < min.y)
            {
                pos.y += height;
            }

            return pos;
        }
    }
}