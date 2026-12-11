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
    private MarioCtrl marioCtrl;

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

        marioCtrl = GetComponent<MarioCtrl>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (marioCtrl.IsDead)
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
                marioCtrl.IsGrounded = true;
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
        if (marioCtrl.IsDead)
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
            marioCtrl.IsGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (marioCtrl.IsInvincible || marioCtrl.IsDead)
        {
            return;            
        }

        if (collision.CompareTag("Mushroom"))
        {
            marioCtrl.ChangeToGiant();
        }

        else if (collision.CompareTag("Flower"))
        {
            marioCtrl.ChangeToFlower();
        }

        else if (collision.CompareTag("Star"))
        {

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
        if (marioCtrl.IsDead)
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
                marioCtrl.IsStepped = true;
            }
            else if (_hitDetected)
            {
                switch (marioCtrl.CurType)
                {
                    case MarioCtrl.MarioType.NORMAL:
                        marioCtrl.IsDead = true;
                        break;

                    case MarioCtrl.MarioType.GIANT:
                        marioCtrl.ChangeToNormal();
                        break;

                    case MarioCtrl.MarioType.FLOWER:
                        marioCtrl.ChangeToNormal();
                        break;
                }
            }

            _stepDetected = false;
            _hitDetected = false;
        }
    }
}
