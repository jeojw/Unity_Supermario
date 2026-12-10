using UnityEngine;

public class Fireball : MonoBehaviour
{
    private bool _isCollision = false;
    private float _shootSpeed = 3f;
    private Collider2D fireballCol;
    private Rigidbody2D fireballRb;
    private FireballAnim fireballAnim;
    private MarioCtrl marioCtrl;

    private void Awake()
    {
        fireballCol = GetComponent<Collider2D>();
        fireballRb = GetComponent<Rigidbody2D>();
        fireballAnim = GetComponentInChildren<FireballAnim>();
        marioCtrl = GameObject.FindWithTag("Player").GetComponent<MarioCtrl>();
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
            _isCollision = true;
            fireballAnim.PlayFireballBomb();
        }
    }

    private void FixedUpdate()
    {
        if (!_isCollision)
        {
            fireballRb.linearVelocity = new Vector2(marioCtrl.IsRight ? _shootSpeed : -_shootSpeed, fireballRb.linearVelocity.y);
        }
        else
        {
            fireballRb.linearVelocity = Vector2.zero;
        }
    }
}
