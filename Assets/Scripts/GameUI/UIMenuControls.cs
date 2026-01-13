using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameUI
{
    public class UIMenuControls : MonoBehaviour
    {
        [SerializeField] private Button m_resumeButton;
        [SerializeField] private Button m_quitButton;
        [SerializeField] private Button m_restartButton;
        [SerializeField] private GameUIController m_controller;

        private void Awake()
        {
            if (m_resumeButton != null)
            {
                m_resumeButton.onClick.AddListener(ResumeGame);
            }

            if (m_restartButton != null)
            {
                m_restartButton.onClick.AddListener(RestartScene);
            }

            if (m_quitButton != null)
            {
                m_quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void OnDestroy()
        {
            if (m_resumeButton != null)
            {
                m_resumeButton.onClick.RemoveListener(ResumeGame);
            }

            if (m_restartButton != null)
            {
                m_restartButton.onClick.RemoveListener(RestartScene);
            }

            if (m_quitButton != null)
            {
                m_quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        private void ResumeGame()
        {
            m_controller.ResumeGame();
        }

        private void RestartScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
    }
}