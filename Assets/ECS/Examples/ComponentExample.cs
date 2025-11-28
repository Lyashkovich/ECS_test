using Leopotam.EcsProto;


namespace ECS.Examples
{
    /// <summary>
    /// вляется контейнером для данных пользователя и не должен содержать логику
    /// (допускается минимальная вспомогательная обвязка, но не куски основной логики):
    /// </summary>
    public struct ComponentExample
    {
      //  Компоненты могут быть добавлены, запрошены или удалены через компонентные пулы.
    }

    public struct Component1 {
        public int Id;
        public string Name;
    }
    public struct Component2 {
        // Компоненты могут быть пустыми и использоваться как маркеры для фильтрации.
    }
}