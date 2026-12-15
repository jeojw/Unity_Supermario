using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField]
    private GameObject[] scoreEffects;
    private int _score = 0;
    public int Score
    {
        get { return _score; }
    }
    private int _coin = 0;
    public int Coin
    {
        get { return _coin; }
    }
    private (int world, int stage) _curStage = (1, 1);
    public (int world, int stage) CurStage
    {
        get { return _curStage; }
    }
    private int _life = 3;
    public int Life
    {
        get { return _life; }
    }
    private int _timer = 400;

    private bool _isResetting = false;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        MarioCtrl.OnMarioDead += RetryStage;
    }

    private void OnDisable()
    {
        MarioCtrl.OnMarioDead -= RetryStage;
    }

    public void StartBGM()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(audioSource, SoundDataType.SFX.STAGE_1);
        }
    }

    public void StopBGM()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopBGM(audioSource);
        }
    }

    public void InitStage()
    {
        _isResetting = false;

        StopCoroutine("Timer");

        _timer = 400;

        UIManager.Instance.UpdateScore(_score);
        UIManager.Instance.UpdateCoins(_coin);
        UIManager.Instance.UpdateTimer(_timer);
        UIManager.Instance.UpdateStage(_curStage);
        UIManager.Instance.UpdateLifes(_life);

        StartCoroutine("Timer");
    }

    public void RetryStage()
    {
        if (_isResetting)
        {
            return;
        }

        _isResetting = true;
        MunusLife();

        SceneManager.LoadScene(_life > 0 ? "scLoading" : "scLobby");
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

    public void AddLife()
    {
        _life++;
        UIManager.Instance.UpdateLifes(_life);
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
}
