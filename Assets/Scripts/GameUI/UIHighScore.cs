using TMPro;
using UnityEngine;

namespace GameUI
{
    public class UIHighScore : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_score;

        private int m_currentScore;

        public void ApplyScore(int currentScore)
        {
            m_currentScore = currentScore;
            m_score.text = m_currentScore.ToString();
        }
    }
}