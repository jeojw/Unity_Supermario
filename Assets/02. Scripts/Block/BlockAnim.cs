using UnityEngine;

public class BlockAnim : MonoBehaviour
{
    private Animator blockAnim;
    private void Awake()
    {
        blockAnim = GetComponent<Animator>();

        if (this.CompareTag("Brick"))
        {
            blockAnim.SetTrigger("Brick");
        }
        else if (this.CompareTag("RandomBox"))
        {
            blockAnim.SetTrigger("RandomBox");
        }

    }

    public void FinishedCollision()
    {
        if (this.CompareTag("Brick"))
        {
            blockAnim.SetTrigger("Brick_Collision_Finished");
        }
        else if (this.CompareTag("RandomBox"))
        {
            blockAnim.SetTrigger("RandomBox_Collision_Finished");
        }
    }
}
