using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private int _score = 0;
    private int _coin = 0;
    private int _mainStage = 1;
    private int _subStage = 1;
    private int _life = 3;
    private int _timer = 400;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIManager.Instance.ResetScore();
        UIManager.Instance.ResetCoins();
        UIManager.Instance.ResetTimer();
        UIManager.Instance.ResetStage();
        UIManager.Instance.ResetLifes();

        StartCoroutine("Timer");
    }

    public void InitStage()
    {
        StopCoroutine("Timer");

        _timer = 400;

        UIManager.Instance.UpdateScore(_score);
        UIManager.Instance.UpdateCoins(_coin);
        UIManager.Instance.UpdateTimer(_timer);
        UIManager.Instance.UpdateStage(_mainStage, _subStage);
        UIManager.Instance.UpdateLifes(_life);

        StartCoroutine("Timer");
    }

    public void ResetStage()
    {
        _timer = 400;

        UIManager.Instance.ResetScore();
        UIManager.Instance.ResetCoins();
        UIManager.Instance.ResetTimer();
        UIManager.Instance.ResetStage();
        UIManager.Instance.ResetLifes();
    }

    public void AddScore(int score)
    {
        _score += score;
        UIManager.Instance.UpdateScore(_score);
    }

    public void AddCoin()
    {
        _coin++;
        UIManager.Instance.UpdateCoins(_coin);
    }

    public void MunusLife()
    {
        _life--;
        UIManager.Instance.UpdateLifes(_life);
    }

    IEnumerator Timer()
    {
        while (_timer > 0)
        {
            yield return new WaitForSeconds(1f);

            _timer--;
            UIManager.Instance.UpdateTimer(_timer);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
