using UnityEngine;

namespace GameUI
{
    public class UIStats : MonoBehaviour
    {
        [SerializeField] private StatPanel m_healthPanel;
        [SerializeField] private StatPanel m_positionPanel;
        [SerializeField] private StatPanel m_rotationPanel;
        [SerializeField] private StatPanel m_velocityPanel;
        [SerializeField] private StatPanel m_scorePanel;
        [SerializeField] private StatPanel m_refilCooldownPanel;


        public StatPanel HealthPanel => m_healthPanel;

        public StatPanel PositionPanel => m_positionPanel;

        public StatPanel RotationPanel => m_rotationPanel;

        public StatPanel VelocityPanel => m_velocityPanel;

        public StatPanel ScorePanel => m_scorePanel;


        public StatPanel RefilCooldownPanel => m_refilCooldownPanel;
    }
}