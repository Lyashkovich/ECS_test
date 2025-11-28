using Leopotam.EcsProto;

namespace ECS.Examples
{
    //Является контейнером для основной логики для обработки отфильтрованных сущностей.
    //Существует в виде пользовательского класса, реализующего как минимум один из интерфейсов:
    public class SystemExample : IProtoInitSystem, IProtoRunSystem, IProtoDestroySystem
    {
        public void Init(IProtoSystems systems)
        {
            // Будет вызван один раз в момент работы IProtoSystems.Init().
        }

        public void Run()
        {
            // Будет вызван один раз в момент работы IProtoSystems.Run().
        }

        public void Destroy()
        {
            // Будет вызван один раз в момент работы IProtoSystems.Destroy().
        }
    }
}