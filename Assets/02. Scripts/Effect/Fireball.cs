using UnityEngine;

public class Fireball : MonoBehaviour
{
    private bool _isCollision;
    private Collider2D fireballCol;
    private Rigidbody2D fireballRb;
    private FireballAnim fireballAnim;

    private void Awake()
    {
        fireballCol = GetComponent<Collider2D>();
        fireballRb = GetComponent<Rigidbody2D>();
        fireballAnim = GetComponentInChildren<FireballAnim>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _isCollision = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {

        }
    }

    private void FixedUpdate()
    {
        
    }
}
