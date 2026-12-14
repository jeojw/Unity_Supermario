using System;
using System.Collections;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [SerializeField]
    private GameObject[] loadingUIs;

    [SerializeField]
    private Text WorldTxt;
    [SerializeField]
    private Text LifeTxt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(this.Loading());
    }

    IEnumerator Loading()
    {
        WorldTxt.text = $"WORLD {GameManager.Instance.CurStage.world}-{GameManager.Instance.CurStage.stage}";
        LifeTxt.text = $" × {GameManager.Instance.Life}";

        yield return new WaitForSeconds(1.0f);

        yield return SceneManager.LoadSceneAsync("scStage_1", LoadSceneMode.Additive);

        yield return SceneManager.LoadSceneAsync("scMarioUI", LoadSceneMode.Additive);

        SceneManager.SetActiveScene(SceneManager.GetSceneByName("scStage_1"));

        GameManager.Instance.StartBGM();
        GameManager.Instance.InitStage();

        foreach (GameObject obj in loadingUIs)
        {
            obj.SetActive(false);
        }

        SceneManager.UnloadSceneAsync("scLoading");
    }
}
