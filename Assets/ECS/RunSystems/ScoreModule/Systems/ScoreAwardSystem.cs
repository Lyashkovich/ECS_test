using ECS.CommonModule.Aspects;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.RunSystems.ScoreModule.Systems
{
    /// <summary>
    /// Система начисления очков, должна быть перед удалением
    /// </summary>
    public class ScoreAwardSystem : IProtoRunSystem
    {
        [DI] GameRootAspect m_aspect;

        public void Run()
        {
            var playerAspect = m_aspect.PlayerAspect;
            var asteroidAspect = m_aspect.AsteroidAspect;
            var rocketAspect = m_aspect.RocketAspect;
            var bulletAspect = m_aspect.BulletAspect;

            ProtoEntity playerEntity = default;

            foreach (var p in playerAspect.Tag)
            {
                playerEntity = p;

                break;
            }

            foreach (var bulletE in bulletAspect.Collision)
            {
                ref var collision = ref bulletAspect.Collision.Get(bulletE);
                ProtoEntity targetE = collision.OtherEntity;

                ref var playerScore = ref playerAspect.CurrentScore.Get(playerEntity);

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