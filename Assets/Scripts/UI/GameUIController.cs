using UnityEngine;

namespace UI
{
    public class GameUIController : MonoBehaviour
    {
        [SerializeField] private UIStats m_allStats;
        [SerializeField] private UIMenuControls m_controls;
        [SerializeField] private UIHighScore m_score;
        [SerializeField] private PlayerInput m_playerInput;

        private void Start()
        {
            m_playerInput.Resume += Resume;
            m_playerInput.Pause += Pause;
            m_playerInput.GameOver += GameOver;
        }

        private void OnDestroy()
        {
            m_playerInput.Resume -= Resume;
            m_playerInput.Pause -= Pause;
            m_playerInput.GameOver -= GameOver;
        }

        private void GameOver()
        {
            m_allStats.gameObject.SetActive(false);
            m_controls.gameObject.SetActive(true);
            m_score.gameObject.SetActive(true);
        }

        private void Pause()
        {
            m_allStats.gameObject.SetActive(false);
            m_controls.gameObject.SetActive(true);
            m_score.gameObject.SetActive(true);
        }


        private void Resume()
        {
            m_allStats.gameObject.SetActive(true);
            m_controls.gameObject.SetActive(false);
            m_score.gameObject.SetActive(false);
        }
    }
}