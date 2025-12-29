using System;
using UnityEngine;

namespace GameConfig.Variables
{
    [CreateAssetMenu(menuName = "Variables/Int Variable")]
    [Serializable]
    public class IntReference : VariableReference<int>
    {
    }
}