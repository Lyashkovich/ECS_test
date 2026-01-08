using UnityEngine;

namespace UI
{
    public class UIStats : MonoBehaviour
    {
        [SerializeField] public StatPanel m_healthPanel;
        [SerializeField] public StatPanel m_positionPanel;
        [SerializeField] public StatPanel m_rotationPanel;
        [SerializeField] public StatPanel m_velocityPanel;
        [SerializeField] public StatPanel m_scorePanel;
        [SerializeField] public StatPanel m_ammoPanel;
        [SerializeField] public StatPanel m_refilCooldownPanel;
    }
}