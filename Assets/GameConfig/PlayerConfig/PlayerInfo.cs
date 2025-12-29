using System;
using GameConfig.Variables;

namespace GameConfig.PlayerConfig
{
    /// <summary>
    /// Класс конетйенр для текущих настроек игрока
    /// </summary>
    [Serializable]
    public class PlayerInfo
    {
        // настройки игрока
        public IntReference Health;
        public FloatReference PlayerTurnSpeed;
        public FloatReference ThrustPower;
        public FloatReference AttenuationPower;
        public IntReference GunsCount;
        //настройки супер оружия
        public FloatReference BeamCooldown;
        public FloatReference BeamActiveDuration;
        public FloatReference BeamLength;

    }
}