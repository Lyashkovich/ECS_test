using TMPro;
using UnityEngine;

namespace UI
{
    public class UIHighScore : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_score;

        private int m_currentScore;

        public void ApplyScore(int scoreToApply)
        {
            m_currentScore += scoreToApply;
            m_score.text = m_currentScore.ToString();
        }
    }
}