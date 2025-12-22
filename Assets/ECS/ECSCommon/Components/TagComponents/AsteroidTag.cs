namespace ECS.ECSCommon.CommonComponents.TagComponents
{
    /// <summary>
    /// Компонент фильтр для астероида
    /// </summary>
    public struct AsteroidTag
    {
        public AsteroidSize AsteroidSize;
    }

    public enum AsteroidSize
    {
        Small,
        Medium,
        Large
    }
}