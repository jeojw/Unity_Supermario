using Unity.VisualScripting;
using UnityEngine;

public class Block : MonoBehaviour
{
    private Animator blockAnim;
    private void Awake()
    {
        blockAnim = GetComponent<Animator>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("HeadCollider"))
        {
            transform.Translate(new Vector3(0, 0.1f, 0));
        }
    }
}
