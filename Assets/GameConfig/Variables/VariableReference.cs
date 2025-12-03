using System;
using UnityEngine;

namespace GameConfig.Variables
{
    /// <summary>
    /// Удобная обертка над переменной. Позволяет связать между собой ECS, UI
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [Serializable]
    public abstract class VariableReference<T> : ScriptableObject
    {
        [SerializeField] private T m_value;

        private T m_valueLast;

        public T Value
        {
            get => m_value;
            set
            {
                if (Equals(m_value, value))
                {
                    return;
                }

                m_value = value;
                ValueChanged?.Invoke(m_value);
            }
        }

        private void OnValidate()
        {
            if (!Equals(m_valueLast, m_value))
            {
                m_valueLast = m_value;
                ValueChanged.Invoke(m_value);
            }
        }

        public event Action<T> ValueChanged = delegate { };
    }
}