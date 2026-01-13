using ECS.CommonModule.Aspects;
using ECS.CommonModule.Components.TagComponents;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace ECS.RunSystems.ScoreModule.Systems
{
    /// <summary>
    /// Система начисления очков
    /// </summary>
    public class ScoreAwardSystem : IProtoRunSystem
    {
        [DI] private readonly GameRootAspect m_aspect;
        [DI] private readonly ProtoIt m_playerIt = new(new[] { typeof(PlayerTag) });

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;
            var asteroidAspect = m_aspect.AsteroidAspect;
            var rocketAspect = m_aspect.RocketAspect;
            var bulletAspect = m_aspect.BulletAspect;

            var result = m_playerIt.FirstSlow();

            if (result.Ok)
            {
                foreach (var bulletE in bulletAspect.Collision)
                {
                    ref var collision = ref bulletAspect.Collision.Get(bulletE);
                    ProtoEntity targetE = collision.OtherEntity;

                    ref var playerScore = ref playerAspect.CurrentScore.Get(result.Entity);

                    if (asteroidAspect.Tag.Has(targetE) && asteroidAspect.Score.Has(targetE))
                    {
                        int points = asteroidAspect.Score.Get(targetE).Score;
                        playerScore.CurrentScore += points;
                    }

                    if (rocketAspect.Tag.Has(targetE) && rocketAspect.Score.Has(targetE))
                    {
                        int points = rocketAspect.Score.Get(targetE).Score;
                        playerScore.CurrentScore += points;
                    }
                }
            }
        }
    }
}