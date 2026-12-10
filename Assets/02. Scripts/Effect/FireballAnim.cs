using UnityEngine;

public class FireballAnim : MonoBehaviour
{
    private Animator fireballAnim;
    
    private void Awake()
    {
        fireballAnim = GetComponent<Animator>();
    }
    
    public void PlayFireballBomb()
    {
        fireballAnim.SetTrigger("Fireball_Collision");
    }

    public void FinishedFireballBomb()
    {
        Destroy(transform.root.gameObject);
    }
}
