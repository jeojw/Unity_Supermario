using UnityEngine;

public class Score : MonoBehaviour
{
    private Animator scoreAnim;

    private void Awake()
    {
        scoreAnim = GetComponent<Animator>();
        scoreAnim.SetTrigger("Score");
    }

    public void SpawnScore(ScoreType scoreType)
    {
        if (scoreType != ScoreType.LIFE)
        {
            GameManager.Instance.AddScore((int)scoreType);
            scoreAnim.SetTrigger("GetScore");
            scoreAnim.SetInteger("ScoreCoef", (int)scoreType);
        }
        else
        {
            scoreAnim.SetTrigger("1UP");
        }
    }
}
