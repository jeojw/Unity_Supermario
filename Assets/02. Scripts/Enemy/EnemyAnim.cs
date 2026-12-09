using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    private Animator enmeyAnim;
    private void Awake()
    {
        enmeyAnim = GetComponent<Animator>();
    }

    void Start()
    {
        if (this.CompareTag("Goomba"))
        {
            enmeyAnim.SetTrigger("Goomba");
        }
    }

    public void PlayDeathAnimStepped()
    {
        enmeyAnim.Play("Base Layer.Goomba.Goomba_Death_Stepped");
    }

    public void FinishedDeath()
    {
        Destroy(transform.root.gameObject);
    }
}
