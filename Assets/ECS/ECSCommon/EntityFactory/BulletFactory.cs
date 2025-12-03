using System.Collections.Generic;
using ECS.ECSCommon.Aspects;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.ECSCommon.EntityFactory
{
    //TODO: доделать
    public class BulletFactory : IEntityFactory
    {
        private readonly GameObject _prefab;
        private readonly Queue<GameObject> _pool = new(50);

        public BulletFactory(GameObject prefab, int prewarm = 20)
        {
            _prefab = prefab;
            for (int i = 0; i < prewarm; i++)
            {
                var go = Object.Instantiate(_prefab);
                go.SetActive(false);
                _pool.Enqueue(go);
            }
        }

        public ProtoEntity Create(ProtoWorld world)
        {
            var bulletAspect = (BulletAspect)world.Aspect(typeof(BulletAspect));

            // 1. Берём GameObject из пула
            GameObject go = _pool.Count > 0 ? _pool.Dequeue() : Object.Instantiate(_prefab);
            go.SetActive(true);

            var tr = go.transform;
            //tr.position = position;

            ref var tag = ref bulletAspect.BulletTag.NewEntity(out var entity);

            ref var pos = ref bulletAspect.Move.Position.Add(entity);
            //pos.Position = position;

            ref var vel = ref bulletAspect.Move.Velocity.Add(entity);
            //vel.Velocity = velocity;

            ref var life = ref bulletAspect.Lifetime.Add(entity);
            life.Value = 2f;

            // 4. Привязываем визуал
            //ref var view = ref bulletAspect.View.Add(entity);
            //view.GameObject = go;
            //view.Transform = tr;
            return entity;
        }


        // Вызывается из DestroySystem
        public void ReturnToPool(ProtoEntity entity, BulletAspect aspect)
        {
            //if (!aspect.View.Has(entity))
            //{
            //    return;
            //}
//
            //ref var view = ref aspect.View.Get(entity);
            //view.GameObject.SetActive(false);
            //_pool.Enqueue(view.GameObject);

            // Удаляем сущность
            aspect.World().DelEntity(entity);
        }
    }
}