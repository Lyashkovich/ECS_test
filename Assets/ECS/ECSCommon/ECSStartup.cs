using System;
using ECS.ECSCommon.CommonComponents;
using Leopotam.EcsProto;
using UnityEngine;

namespace ECS.ECSCommon
{
    /// Класс-мост между ECS и Unity
    /// - Инициализация (Awake/Start):
    ///    Создает Мир (ProtoWorld) — контейнер для всех сущностей.
    ///    Создает Системы (ProtoSystems) — контейнер для логики.
    ///    Подключает системы: Добавляет в список нужные системы (движение, стрельба, инпут).
    ///    Внедряет сервисы: Передает в системы внешние данные, о которых ECS не знает.
    ///    Вызывает Init() у систем.
    /// - Цикл обновления (Update / FixedUpdate):
    ///    Каждый кадр Unity вызывает Update.
    ///    Внутри этого метода мы вызываем _systems.Run(). Это запускает цепочку выполнения всех активных ECS-систем.
    /// - Очистка (OnDestroy):
    ///    Крайне важно правильно уничтожить мир и системы при закрытии игры или смене сцены, чтобы не было утечек памяти.
    public class ECSStartup : MonoBehaviour
    {
        private ProtoWorld m_world;
        private ProtoSystems m_runSystems;

        private void Awake()
        {
            m_world = new ProtoWorld(new GameRootAspect());

            Debug.LogError(m_world.Aspects().Count);
        }

        private void Update()
        {
        }
    }
}