using Unity.VisualScripting;
using UnityEngine;

public abstract class Block : MonoBehaviour
{
    protected Animator blockAnim;
    protected Collider2D blockCol;

    protected virtual void Awake()
    {
        blockAnim = GetComponentInChildren<Animator>();
        blockCol = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("HeadCollider"))
        {
            OnHit();
        }
    }

    protected abstract void OnHit();
}
