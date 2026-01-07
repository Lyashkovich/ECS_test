using System.Numerics;
using ECS.ECSCommon.Aspects;
using ECS.ECSCommon.Components.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;


namespace ECS.RunSystems.MovementGroupSystem.Systems
{
    public class TeleportSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;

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

                pos.Position = WrapPosition(pos.Position.X, pos.Position.Y, bounds.Min, bounds.Max);
            }

            foreach (var e in m_asteroidsIt)
            {
                ref var pos = ref m_aspect.MoveAspect.Position.Get(e);

                ref var vel = ref m_aspect.MoveAspect.Velocity.Get(e);

                ref var bounds = ref m_aspect.AsteroidAspect.Move.Bounds.Get(e);

                pos.Position = WrapPosition(pos.Position.X, pos.Position.Y, bounds.Min, bounds.Max);
            }
        }

        private Vector2 WrapPosition(float x, float y, Vector2 min, Vector2 max)
        {
            var width = max.X - min.X;
            var height = max.Y - min.Y;

            if (x > max.X)
            {
                x -= width;
            }
            else if (x < min.X)
            {
                x += width;
            }

            if (y > max.Y)
            {
                y -= height;
            }
            else if (y < min.Y)
            {
                y += height;
            }

            var pos = new Vector2(x, y);

            return pos;
        }
    }
}