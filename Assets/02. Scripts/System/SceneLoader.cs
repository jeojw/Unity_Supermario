using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private IEnumerator Start()
    {
        if (GameManager.Instance == null && !SceneManager.GetSceneByName("MarioUI").isLoaded)
        {
            yield return SceneManager.LoadSceneAsync("MarioUI", LoadSceneMode.Additive);
        }
    }
}
