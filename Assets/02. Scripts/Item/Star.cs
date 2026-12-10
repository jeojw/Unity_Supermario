using UnityEngine;

public class Star : Item

{
    private bool _isRight = true;
    private float _moveSpeed = 2f;
    Rigidbody2D starRb;
    protected override void Awake()
    {
        base.Awake();

        starRb = GetComponent<Rigidbody2D>();
    }

    protected override void SpawnItem()
    {
        itemAnim.SetAnimTrigger("Star");
        itemCollider.offset = new Vector2(itemCollider.offset.x, itemCollider.offset.y - 0.04f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (collision.transform.CompareTag("Brick") ||
        //    collision.transform.CompareTag("RandomBox") ||
        //    collision.transform.CompareTag("Stair") ||
        //    collision.transform.CompareTag("Pipe"))
        //{
        //    _isRight = !_isRight;
        //}
    }

    protected void FixedUpdate()
    {
        if (_canMove)
        {
            starRb.bodyType = RigidbodyType2D.Dynamic;
            starRb.linearVelocity = new Vector2(_isRight ? _moveSpeed : -_moveSpeed, starRb.linearVelocity.y);
        }
    }
}
