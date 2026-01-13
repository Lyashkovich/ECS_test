using System;
using UnityEngine;

namespace Configs.Variables
{
    [CreateAssetMenu(menuName = "Variables/Int Variable")]
    [Serializable]
    public class IntReference : VariableReference<int>
    {
    }
}