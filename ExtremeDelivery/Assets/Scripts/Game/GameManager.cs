using UnityEngine;
using UnityEngine.SceneManagement;
using Antigravity.UI; // Assuming UI namespace
using Antigravity.Controls;

namespace Antigravity.Game
{
    public enum GameState { Menu, Playing, Fever, Fail, Win }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [Header("Settings")]
        public float maxDeliveryTime = 60f;
        
        [Header("References")]
        public BikeController player;
        public GameObject feverEffect;
        
        public GameState CurrentState { get; private set; }
        public float TimeRemaining { get; private set; }
        public float DistanceTraveled { get; private set; }

        private void Awake()
        {
            Instance = this;
            CurrentState = GameState.Menu;
        }

        void Start()
        {
            // For prototype, start game immediately
            StartGame();
        }

        void Update()
        {
            if (CurrentState == GameState.Playing || CurrentState == GameState.Fever)
            {
                TimeRemaining -= Time.deltaTime;
                DistanceTraveled = player.transform.position.x;

                if (TimeRemaining <= 0)
                {
                    FailGame("시간 초과! 음식이 다 식었어요.");
                }
            }
        }

        public void StartGame()
        {
            CurrentState = GameState.Playing;
            TimeRemaining = maxDeliveryTime;
            Time.timeScale = 1f;
            // Reset player position etc.
        }

        public void ActivateFever()
        {
            if (CurrentState == GameState.Fail) return;
            
            CurrentState = GameState.Fever;
            player.SetFeverMode(true);
            
            // Global Fever Effects
            Time.timeScale = 0.5f; // Slow motion
            Physics2D.gravity = new Vector2(0, -3f); // Low gravity
            
            if(feverEffect) feverEffect.SetActive(true);

            Invoke("EndFever", 5f); // 5 seconds of fever (realtime will be 10s due to timescale)
        }

        void EndFever()
        {
            if (CurrentState != GameState.Fever) return;
            
            CurrentState = GameState.Playing;
            player.SetFeverMode(false);
            
            Time.timeScale = 1f;
            Physics2D.gravity = new Vector2(0, -9.81f);
            
            if(feverEffect) feverEffect.SetActive(false);
        }

        public void FailGame(string reason)
        {
            if (CurrentState == GameState.Fail) return;
            
            CurrentState = GameState.Fail;
            Debug.Log("Game Over: " + reason);
            
            // Generate Review
            string review = ReviewGenerator.GenerateReview(reason);
            Debug.Log("Customer Review: " + review);
            
            // Show UI
            // UIManager.Instance.ShowFailScreen(reason, review);
        }

        public void WinGame()
        {
            CurrentState = GameState.Win;
            Debug.Log("Delivery Complete!");
            // UIManager.Instance.ShowWinScreen();
        }
    }
}
