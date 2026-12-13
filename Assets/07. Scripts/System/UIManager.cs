using JetBrains.Annotations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField]
    private Text ScoreText;
    [SerializeField]
    private Text CoinText;
    [SerializeField]
    private Text WorldText;
    [SerializeField]
    private Text TimerText;
    [SerializeField]
    private Text LifeText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ResetScore()
    {
        ScoreText.text = $"SCORE\n0";
    }

    public void UpdateScore(int score)
    {
        ScoreText.text = $"SCORE\n{score}";
    }

    public void ResetCoins()
    {
        CoinText.text = $"COINS\n{0}";
    }

    public void UpdateCoins(int coins)
    {
        CoinText.text = $"COINS\n{coins}";
    }

    public void ResetStage()
    {
        WorldText.text = $"World\n1-1"; 
    }

    public void UpdateStage((int world, int stage) curStage)
    {
        WorldText.text = $"World\n{curStage.world}-{curStage.stage}";
    }

    public void ResetTimer()
    {
        TimerText.text = $"TIME\n400";
    }

    public void UpdateTimer(int timer)
    {
        TimerText.text = $"TIME\n{timer}";
    }

    public void ResetLifes()
    {
        LifeText.text = $"LIVES\n3";
    }

    public void UpdateLifes(int lifes)
    {
        LifeText.text = $"LIVES\n{lifes}";
    }
}
