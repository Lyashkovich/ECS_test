using UnityEngine;

namespace UI
{
    public class GameUIController : MonoBehaviour
    {
        [SerializeField] private StatPanel m_healthPanel;
        [SerializeField] private StatPanel m_positionPanel;
        [SerializeField] private StatPanel m_rotationPanel;
        [SerializeField] private StatPanel m_velocityPanel;
        [SerializeField] private StatPanel m_scorePanel;
        [SerializeField] private StatPanel m_ammoPanel;
        [SerializeField] private StatPanel m_refilCooldownPanel;
    }
}