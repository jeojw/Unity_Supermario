using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    private bool _isCollision = false;
    private float _shootSpeed = 3f;

    private bool _isRight = true;
    public bool IsRight
    {
        set { _isRight = value; }
    }
    private Collider2D fireballCol;
    private List<Collider2D> sideCols = new();
    private Rigidbody2D fireballRb;
    private FireballAnim fireballAnim;
    private MarioCtrl marioCtrl;

    private void Awake()
    {
        fireballCol = GetComponent<Collider2D>();
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            sideCols.Add(col);
        }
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Ground") ||
            collision.transform.CompareTag("Stair") ||
            collision.transform.CompareTag("Brick") ||
            collision.transform.CompareTag("RandomBox"))
        {
            _isCollision = true;
            fireballAnim.PlayFireballBomb();
        }
    }

    private void FixedUpdate()
    {
        if (!_isCollision)
        {
            fireballRb.linearVelocity = new Vector2(_isRight ? _shootSpeed : -_shootSpeed, fireballRb.linearVelocity.y);
        }
        else
        {
            fireballRb.linearVelocity = Vector2.zero;
            fireballRb.bodyType = RigidbodyType2D.Kinematic;
            fireballCol.enabled = false;
            foreach (Collider2D col in sideCols)
            {
                col.enabled = false;
            }
        }
    }
}
