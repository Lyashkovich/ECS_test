using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MenuUI
{
    public class MenuUIController : MonoBehaviour
    {
        [SerializeField] private Button m_startButton;
        [SerializeField] private Button m_quitButton;

        private void Awake()
        {
            if (m_startButton != null)
            {
                m_startButton.onClick.AddListener(StartGame);
            }

            if (m_quitButton != null)
            {
                m_quitButton.onClick.AddListener(QuitGame);
            }
        }

        private void OnDestroy()
        {
            if (m_startButton != null)
            {
                m_startButton.onClick.RemoveListener(StartGame);
            }


            if (m_quitButton != null)
            {
                m_quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        private void StartGame()
        {
            SceneManager.LoadScene(sceneBuildIndex: 1);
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