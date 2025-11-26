using UnityEngine;
using UnityEngine.UI;
using Antigravity.Game;

namespace Antigravity.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [Header("Screens")]
        public GameObject menuScreen;
        public GameObject gameScreen;
        public GameObject failScreen;
        public GameObject winScreen;
        public GameObject feverOverlay;

        [Header("HUD")]
        public Text scoreText;
        public Text timeText;
        
        [Header("Fail Screen")]
        public Text failReasonText;
        public Text reviewText;

        private void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            ShowScreen(menuScreen);
        }

        void Update()
        {
            if (GameManager.Instance.CurrentState == GameState.Playing || GameManager.Instance.CurrentState == GameState.Fever)
            {
                timeText.text = $"Time: {GameManager.Instance.TimeRemaining:F1}";
                scoreText.text = $"Dist: {GameManager.Instance.DistanceTraveled:F0}m";
                
                if (GameManager.Instance.CurrentState == GameState.Fever)
                {
                    feverOverlay.SetActive(true);
                }
                else
                {
                    feverOverlay.SetActive(false);
                }
            }
        }

        public void ShowFailScreen(string reason, string review)
        {
            ShowScreen(failScreen);
            failReasonText.text = reason;
            reviewText.text = review;
        }

        public void ShowWinScreen()
        {
            ShowScreen(winScreen);
        }

        public void OnPlayButton()
        {
            GameManager.Instance.StartGame();
            ShowScreen(gameScreen);
        }

        public void OnRetryButton()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        private void ShowScreen(GameObject screen)
        {
            menuScreen.SetActive(false);
            gameScreen.SetActive(false);
            failScreen.SetActive(false);
            winScreen.SetActive(false);
            
            screen.SetActive(true);
        }
    }
}
