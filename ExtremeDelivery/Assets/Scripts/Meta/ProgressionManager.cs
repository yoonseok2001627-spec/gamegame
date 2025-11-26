using UnityEngine;

namespace Antigravity.Meta
{
    public class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance;

        public int Coins { get; private set; }
        public int HighScore { get; private set; }

        // Unlock States (0 = Locked, 1 = Unlocked)
        public bool HasUnlockedScooter => PlayerPrefs.GetInt("Unlock_Scooter", 0) == 1;
        public bool HasUnlockedCatSkin => PlayerPrefs.GetInt("Unlock_CatSkin", 0) == 1;

        private void Awake()
        {
            Instance = this;
            LoadProgress();
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
            PlayerPrefs.SetInt("Coins", Coins);
            PlayerPrefs.Save();
        }

        public void RegisterScore(int score)
        {
            if (score > HighScore)
            {
                HighScore = score;
                PlayerPrefs.SetInt("HighScore", HighScore);
                PlayerPrefs.Save();
            }
        }

        public void UnlockItem(string itemId)
        {
            PlayerPrefs.SetInt("Unlock_" + itemId, 1);
            PlayerPrefs.Save();
        }

        private void LoadProgress()
        {
            Coins = PlayerPrefs.GetInt("Coins", 0);
            HighScore = PlayerPrefs.GetInt("HighScore", 0);
        }
    }
}
