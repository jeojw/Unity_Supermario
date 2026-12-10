using Unity.VisualScripting;
using UnityEngine;

public class Block : MonoBehaviour
{
    private Animator blockAnim;
    private BoxCollider2D blockCol;

    private void Awake()
    {
        if (!this.CompareTag("Stair"))
        {
            blockAnim = GetComponentInChildren<Animator>();
        }
        blockCol = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("HeadCollider"))
        {
            if (this.CompareTag("Brick"))
            {
                blockAnim.SetTrigger("Brick_Collision");
            }
            else if (this.CompareTag("RandomBox"))
            {
                blockAnim.SetTrigger("RandomBox_Collision");
            }
        }
    }

    
}
