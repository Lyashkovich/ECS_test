using System;
using Leopotam.EcsProto;

namespace ECS.Examples
{
    public class ModuleExample : IProtoModule
    {
        int _pointWeight;

        public ModuleExample(int pointWeight)
        {
            // Если есть необходимость регистрации с определенным весом -
            // его значение можно передать через конструктор.
            _pointWeight = pointWeight;
        }

        public void Init(IProtoSystems systems)
        {
            // Регистрация систем и сервисов модуля.
            systems
                .AddSystem(new System1(), _pointWeight)
                .AddService(new Service1());
        }

        // Метод должен вернуть список всех аспектов модуля
        // для возможности автоматизации регистрации, либо null.
        public IProtoAspect[] Aspects()
        {
            return new IProtoAspect[] { new AspectExample() };
        }

        // Метод должен вернуть список всех модулей, от которых
        // зависит текущий модуль и которые должны быть
        // зарегистрированы до него, либо null.
        public Type[] Dependencies()
        {
            return new Type[] { typeof(ModuleExample) };
        }

        class System1 : IProtoInitSystem
        {
            public void Init(IProtoSystems systems)
            {
            }
        }

        class Service1
        {
        }
    }
}