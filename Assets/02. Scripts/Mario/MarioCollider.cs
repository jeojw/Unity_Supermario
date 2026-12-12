using System.Collections.Generic;
using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private bool _stepDetected = false;
    private bool _hitDetected = false;
    private BoxCollider2D headCollider;
    private BoxCollider2D stepCollider;
    private BoxCollider2D leftSideCollider;
    private BoxCollider2D rightSideCollider;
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
            else if (col.CompareTag("StepCollider"))
            {
                stepCollider = col;
            }
            else if (col.CompareTag("LeftSideCollider"))
            {
                leftSideCollider = col;
            }
            else if (col.CompareTag("RightSideCollider"))
            {
                rightSideCollider = col;
            }
        }
        bodyCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (MarioCtrl.Instance.IsDead)
        {
            return;
        }

        if (collision.collider.CompareTag("Ground") ||
            collision.collider.CompareTag("Brick") ||
            collision.collider.CompareTag("RandomBox") ||
            collision.collider.CompareTag("Stair") ||
            collision.collider.CompareTag("Pipe"))
        {
            if (collision.otherCollider == stepCollider &&
                collision.otherCollider != leftSideCollider &&
                collision.otherCollider != rightSideCollider)
            {
                MarioCtrl.Instance.IsGrounded = true;
            }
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

        if (collision.otherCollider == headCollider)
        {
            if (collision.collider.CompareTag("Ground"))
            {

            }
            else if (collision.collider.CompareTag("RandomBox"))
            {

            }
            else if (collision.collider.CompareTag("Brick"))
            {

            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (MarioCtrl.Instance.IsDead)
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
        if (MarioCtrl.Instance.IsInvincible || MarioCtrl.Instance.IsDead)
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
        SetCollider(leftSideCollider, MarioColliderData.GiantLeftSide);
        SetCollider(rightSideCollider, MarioColliderData.GiantRightSide);
    }

    public void ChangeToNormalCollider()
    {
        SetCollider(bodyCollider, MarioColliderData.NormalBody);
        SetCollider(headCollider, MarioColliderData.NormalHead);
        SetCollider(leftSideCollider, MarioColliderData.NormalLeftSide);
        SetCollider(rightSideCollider, MarioColliderData.NormalRightSide);
    }

    private void FixedUpdate()
    {
        if (MarioCtrl.Instance.IsDead)
        {
            headCollider.enabled = false;
            stepCollider.enabled = false;
            leftSideCollider.enabled = false;
            rightSideCollider.enabled = false;
            bodyCollider.enabled = false;
        }
        else
        {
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
