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

    protected void FixedUpdate()
    {
        if (_canMove)
        {
            starRb.bodyType = RigidbodyType2D.Dynamic;
            starRb.linearVelocity = new Vector2(_isRight ? _moveSpeed : -_moveSpeed, starRb.linearVelocity.y);

            Bounds bounds = itemCollider.bounds;
            float detectWidth = 0.1f;

            Vector2 leftCenter = new Vector2(bounds.min.x - detectWidth * 0.5f, bounds.center.y);
            Vector2 rightCenter = new Vector2(bounds.max.x + detectWidth * 0.5f, bounds.center.y);
            Vector2 size = new Vector2(detectWidth, bounds.size.y);

            Collider2D[] leftBlocks = Physics2D.OverlapBoxAll(leftCenter, size, 0f, 1 << LayerMask.NameToLayer("Block"));
            Collider2D[] rightBlocks = Physics2D.OverlapBoxAll(rightCenter, size, 0f, 1 << LayerMask.NameToLayer("Block"));

            if (leftBlocks.Length != 0)
            {
                _isRight = true;
            }
            else if (rightBlocks.Length != 0)
            {
                _isRight = false;
            }
        }
    }
}
