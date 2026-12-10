using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    private Animator enemyAnim;
    private void Awake()
    {
        enemyAnim = GetComponent<Animator>();
    }

    void Start()
    {
        if (this.CompareTag("Goomba"))
        {
            enemyAnim.SetTrigger("Goomba");
        }
    }

    public void SetMove(float velocity)
    {
        enemyAnim.SetFloat("Velocity.x", Mathf.Abs(velocity));
    }

    public void PlayDeathAnimStepped()
    {
        enemyAnim.Play("Base Layer.Goomba.Goomba_Death_Stepped");
    }

    public void PlayDeathAnimCollisioned()
    {
        enemyAnim.Play("Base Layer.Goomba.Goomba_Death_Collision");
    }

    public void FinishedDeath()
    {
        Destroy(transform.root.gameObject);
    }
}
