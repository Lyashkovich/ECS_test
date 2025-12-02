using Leopotam.EcsProto;

namespace ECS.ECSCommon.EntityFactory
{
    public class AsteroidFactory : IEntityFactory
    {
        public ProtoEntity Create(ProtoWorld world)
        {
            /*var aspect = (AsteroidAspect)world.Aspect(typeof(AsteroidAspect));

            // 1. Создаём через тег — это обязательно в Proto
            ref var tag = ref aspect.TagPool.NewEntity(out ProtoEntity entity);

            // 2. Добавляем обязательные компоненты
            ref var position = ref aspect.PositionPool.Add(entity);
            position.Value = pos;

            ref var velocity = ref aspect.VelocityPool.Add(entity);
            float speed = size switch { AsteroidSize.Large => 30f, AsteroidSize.Medium => 50f, _ => 80f };
            float angle = Random.Range(0f, 360f);
            velocity.Value = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0) * speed;

            ref var rotation = ref aspect.RotationPool.Add(entity);
            rotation.Value = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            rotation.Speed = Random.Range(-90f, 90f); // угловая скорость

            ref var scale = ref aspect.ScalePool.Add(entity);
            scale.Value = size switch { AsteroidSize.Large => 3f, AsteroidSize.Medium => 2f, _ => 1f };

            ref var health = ref aspect.HealthPool.Add(entity);
            health.Value = size switch { AsteroidSize.Large => 3, AsteroidSize.Medium => 2, _ => 1 };

            return entity;*/

            return new ProtoEntity();
        }
    }
}