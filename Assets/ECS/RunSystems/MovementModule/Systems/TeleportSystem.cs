using System.Numerics;
using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using ECS.RunSystems.MovementModule.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.MovementModule.Systems
{
    public class TeleportSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;
        [DI] private ProtoWorld m_protoWorld;

        [DI] private readonly ProtoItExc m_moveIt = new(It.Inc<BoundsSizeComponent>(), It.Exc<BulletTag, RocketTag>());

        public void Run()
        {
            foreach (var e in m_moveIt)
            {
                ref var pos = ref m_aspect.MoveSubAspect.Position.Get(e);

                m_aspect.MoveSubAspect.Velocity.Get(e);

                ref var bounds = ref m_aspect.MoveSubAspect.Bounds.Get(e);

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