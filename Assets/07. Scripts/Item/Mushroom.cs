using UnityEngine;

public class Mushroom : Item
{
    private bool _isRight = true;
    private float _moveSpeed = 2f;
    
    private Rigidbody2D mushroomRb;
    protected override void Awake()
    {
        base.Awake();

        mushroomRb = GetComponent<Rigidbody2D>();
    }

    protected override void SpawnItem()
    {
        itemAnim.SetAnimTrigger("Mushroom");
        itemCollider.offset = new Vector2(itemCollider.offset.x, itemCollider.offset.y + 0.12f);
    }

    public void HitByBlock()
    {
        _isRight = !_isRight;
        mushroomRb.AddForce(Vector2.up * 10.0f, ForceMode2D.Impulse);
    }

    protected void FixedUpdate()
    {
        if (_canMove)
        {
            mushroomRb.bodyType = RigidbodyType2D.Dynamic;
   
            Bounds bounds = itemCollider.bounds;
            float detectWidth = 0.1f;

            Vector2 leftCenter = new Vector2(bounds.min.x - detectWidth * 0.5f, bounds.center.y);
            Vector2 rightCenter = new Vector2(bounds.max.x + detectWidth * 0.5f, bounds.center.y);
            Vector2 size = new Vector2(detectWidth, bounds.size.y * 0.8f);

            Collider2D[] leftBlocks = Physics2D.OverlapBoxAll(leftCenter, size, 0f,
                                                              (1 << LayerMask.NameToLayer("Ground")) |
                                                              (1 << LayerMask.NameToLayer("Brick")) |
                                                              (1 << LayerMask.NameToLayer("Pipe")) |
                                                              (1 << LayerMask.NameToLayer("RandomBox")));
            Collider2D[] rightBlocks = Physics2D.OverlapBoxAll(rightCenter, size, 0f, 
                                                               (1 << LayerMask.NameToLayer("Ground")) |
                                                               (1 << LayerMask.NameToLayer("Brick")) |
                                                               (1 << LayerMask.NameToLayer("Pipe")) |
                                                               (1 << LayerMask.NameToLayer("RandomBox")));

            if (leftBlocks.Length != 0)
            {
                _isRight = true;
            }
            else if (rightBlocks.Length != 0)
            {
                _isRight = false;
            }

            mushroomRb.linearVelocity = new Vector2(_isRight ? _moveSpeed : -_moveSpeed, mushroomRb.linearVelocity.y);
        }
    }
}
