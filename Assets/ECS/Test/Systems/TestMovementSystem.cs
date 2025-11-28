using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.Test.Systems
{
    public class TestMovementSystemType : IProtoRunSystem
    {
        public void Run()
        {
            Debug.LogError("Run");
        }
    }
}