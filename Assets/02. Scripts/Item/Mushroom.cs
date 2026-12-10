using UnityEngine;

public class Mushroom : Item
{
    private bool _isRight = false;
    private float _moveSpeed = 2f;
    
    Rigidbody2D mushroomRb;
    protected override void Awake()
    {
        base.Awake();

        mushroomRb = GetComponentInChildren<Rigidbody2D>();
    }

    protected override void SpawnItem()
    {
        itemAnim.SetAnimTrigger("Mushroom");
        itemCollider.offset = new Vector2(itemCollider.offset.x, itemCollider.offset.y + 0.16f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Brick") ||
            collision.transform.CompareTag("RandomBox") ||
            collision.transform.CompareTag("Stair") ||
            collision.transform.CompareTag("Pipe"))
        {
            _isRight = !_isRight;
        }
    }

    protected void FixedUpdate()
    {
        if (_canMove)
        {
            mushroomRb.bodyType = RigidbodyType2D.Dynamic;
            mushroomRb.linearVelocity = new Vector2(_isRight ? _moveSpeed : -_moveSpeed, mushroomRb.linearVelocity.y);
        }
    }
}
