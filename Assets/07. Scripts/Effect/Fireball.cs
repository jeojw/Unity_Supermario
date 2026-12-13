using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    private bool _isCollision = false;
    private float _shootSpeed = 6f;

    private bool _isRight = true;
    public bool IsRight
    {
        set { _isRight = value; }
    }
    private BoxCollider2D fireballCol;
    private List<BoxCollider2D> sideCols = new();
    private Rigidbody2D fireballRb;
    private FireballAnim fireballAnim;

    private float mainCamWidth;

    private void Awake()
    {
        fireballCol = GetComponent<BoxCollider2D>();
        Collider2D[] colliders = GetComponentsInChildren<BoxCollider2D>();
        foreach (BoxCollider2D col in colliders)
        {
            sideCols.Add(col);
        }
        fireballRb = GetComponent<Rigidbody2D>();
        fireballAnim = GetComponentInChildren<FireballAnim>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _isCollision = false;
        mainCamWidth = Camera.main.orthographicSize * 2f * Camera.main.aspect;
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

        else if (collision.transform.CompareTag("KillArea") &&
                 gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (!_isCollision)
        {
            bool leftDeleted = transform.position.x + fireballCol.size.x / 2 < Camera.main.transform.position.x - mainCamWidth / 2;
            bool rightDeleted = transform.position.x - fireballCol.size.x / 2 > Camera.main.transform.position.x + mainCamWidth / 2;
            if (leftDeleted || rightDeleted)
            {
                Destroy(gameObject);
            }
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
