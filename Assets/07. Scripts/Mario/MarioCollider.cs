using System.Collections.Generic;
using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private bool _stepDetected = false;
    private bool _hitDetected = false;
    private BoxCollider2D headCollider;
    private BoxCollider2D stepCollider;
    private BoxCollider2D bodyCollider;

    private void Awake()
    {
        BoxCollider2D[] colliders = GetComponentsInChildren<BoxCollider2D>();
        foreach (BoxCollider2D col in colliders)
        {
            if (col.CompareTag("HeadCollider"))
            {
                headCollider = col;
            }
        }
        bodyCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (MarioCtrl.Instance.IsDead ||
            MarioCtrl.Instance.IsInvincible)
        {
            return;
        }

        if (collision.collider.CompareTag("Enemy"))
        {
            if (collision.otherCollider == stepCollider)
            {
                _stepDetected = true;
            }
            else
            {
                _hitDetected = true;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (MarioCtrl.Instance.IsDead ||
            MarioCtrl.Instance.IsInvincible)
        {
            return;
        }
        if ((collision.collider.CompareTag("Ground") ||
             collision.collider.CompareTag("Brick") ||
             collision.collider.CompareTag("RandomBox") ||
             collision.collider.CompareTag("Stair") ||
             collision.collider.CompareTag("Pipe")) &&
             collision.otherCollider == stepCollider)
        {
            MarioCtrl.Instance.IsGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (MarioCtrl.Instance.IsDead)
        {
            return;            
        }

        if (collision.CompareTag("Mushroom"))
        {
            MarioCtrl.Instance.ChangeToGiant();
        }

        else if (collision.CompareTag("Flower"))
        {
            MarioCtrl.Instance.ChangeToFlower();
        }

        else if (collision.CompareTag("Star"))
        {

        }

        else if (collision.CompareTag("KillArea"))
        {
            MarioCtrl.Instance.IsDead = true;
        }
    }

    public Vector2 GetColliderSize()
    {
        return bodyCollider.size;
    }

    private void SetCollider(BoxCollider2D col, ColliderInfo info)
    {
        col.offset = info.Offset;
        col.size = info.Size;
    }

    public void ChangeToGiantCollider()
    {
        SetCollider(bodyCollider, MarioColliderData.GiantBody);
        SetCollider(headCollider, MarioColliderData.GiantHead);
    }

    public void ChangeToNormalCollider()
    {
        SetCollider(bodyCollider, MarioColliderData.NormalBody);
        SetCollider(headCollider, MarioColliderData.NormalHead);
    }

    private void CheckGround()
    {
        if (MarioCtrl.Instance.IsDead ||
            MarioCtrl.Instance.IsInvincible)
        {
            return;
        }

        Bounds bounds = bodyCollider.bounds;

        Vector2 checkPos = new Vector2(bounds.center.x, bounds.min.y);
        Vector2 checkSize = new Vector2(bounds.size.x * 0.2f, 0.01f);

        MarioCtrl.Instance.IsGrounded = Physics2D.OverlapBox(checkPos, checkSize, 0f, 
            (1 << LayerMask.NameToLayer("Ground")) |
            (1 << LayerMask.NameToLayer("Brick")) |
            (1 << LayerMask.NameToLayer("Pipe")) |
            (1 << LayerMask.NameToLayer("RandomBox"))) != null;
    }

    private void FixedUpdate()
    {
        if (MarioCtrl.Instance.IsDead)
        {
            headCollider.enabled = false;
            stepCollider.enabled = false;
            bodyCollider.enabled = false;
        }
        else
        {
            CheckGround();

            if (_stepDetected)
            {
                MarioCtrl.Instance.IsStepped = true;
            }
            else if (_hitDetected)
            {
                switch (MarioCtrl.Instance.CurType)
                {
                    case MarioCtrl.MarioType.NORMAL:
                        MarioCtrl.Instance.IsDead = true;
                        break;

                    case MarioCtrl.MarioType.GIANT:
                        MarioCtrl.Instance.ChangeToNormal();
                        break;

                    case MarioCtrl.MarioType.FLOWER:
                        MarioCtrl.Instance.ChangeToNormal();
                        break;
                }
            }

            _stepDetected = false;
            _hitDetected = false;
        }
    }
}
