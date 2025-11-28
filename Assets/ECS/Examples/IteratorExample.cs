using Leopotam.EcsProto;

namespace ECS.Examples
{
    //Итератор является способом фильтрации сущностей по наличию
    //или отсутствию на них указанных компонентов
    public class IteratorExample
    {
        private void ExampleWithIterator()
        {
            var it = new ProtoIt(new[] { typeof(Component1) });

            ProtoWorld world = new WorldExample(new AspectExample());

            var aspect = (AspectExample)world.Aspect(typeof(AspectExample));

            foreach (var variable in it)
            {
                ref Component1 c1 = ref aspect.Component1Pool.Get(variable);
            }
        }

        private void ExampleWithIteratorExclude()
        {
            // Итератор по сущностям с компонентами `Component1`, но без `Component2`.
            var it = new ProtoItExc(new[] { typeof(Component1) }, new [] {typeof(Component2)});

            ProtoWorld world = new WorldExample(new AspectExample());

            var aspect = (AspectExample)world.Aspect(typeof(AspectExample));

            foreach (var variable in it)
            {
                ref Component1 c1 = ref aspect.Component1Pool.Get(variable);
            }
        }
    }
}