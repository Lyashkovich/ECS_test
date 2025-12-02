using System;
using ECS.ECSCommon.CommonComponents;
using ECS.ECSCommon.CommonComponents.TagComponents;
using ECS.Examples;
using ECS.MovementGroupSystem.Aspect;
using ECS.MovementGroupSystem.Components;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace ECS.InputGroupSystem.System
{
    public class PlayerInputSystem : IProtoRunSystem
    {
        [DI] private GameRootAspect m_aspect;


        public void Run()
        {
        }
    }
}