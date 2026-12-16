using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private bool _stepDetected = false;
    private bool _hitDetected = false;
    private bool _groundDetected = false;
    private BoxCollider2D headCollider;
    private BoxCollider2D bodyCollider;
    private BoxCollider2D triggerCollider;
    private Rigidbody2D marioRb;

    private void Awake()
    {
        BoxCollider2D[] colliders = GetComponentsInChildren<BoxCollider2D>();
        foreach (BoxCollider2D col in colliders)
        {
            if (col.CompareTag("HeadCollider"))
            {
                headCollider = col;
            }
            else if (col.CompareTag("BodyCollider"))
            {
                bodyCollider = col;
            }
        }
        triggerCollider = GetComponent<BoxCollider2D>();
        marioRb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (MarioCtrl.Instance.CurType == MarioCtrl.MarioType.NORMAL)
        {
            ChangeToNormalCollider();
        }
        else
        {
            ChangeToGiantCollider();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (MarioCtrl.Instance.IsDead)
        {
            return;
        }

        if (collision.otherCollider == bodyCollider &&
            collision.collider.CompareTag("Flag"))
        {
            MarioCtrl.Instance.IsGetFlag = true;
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
            MarioCtrl.Instance.ChangeToStar();
        }

        else if (collision.CompareTag("1UP"))
        {
            MarioCtrl.Instance.AddLife();
        }

        else if (collision.CompareTag("KillArea"))
        {
            MarioCtrl.Instance.IsDead = true;
        }

        else if (collision.CompareTag("CastleCollider"))
        {
            this.gameObject.SetActive(false);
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
        SetCollider(triggerCollider, MarioColliderData.GiantTrigger);
        SetCollider(bodyCollider, MarioColliderData.GiantBody);
        SetCollider(headCollider, MarioColliderData.GiantHead);
    }

    public void ChangeToNormalCollider()
    {
        SetCollider(triggerCollider, MarioColliderData.NormalTrigger);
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

        _groundDetected = Physics2D.OverlapBox(checkPos, checkSize, 0f, 
            (1 << LayerMask.NameToLayer("Ground")) |
            (1 << LayerMask.NameToLayer("Brick")) |
            (1 << LayerMask.NameToLayer("Pipe")) |
            (1 << LayerMask.NameToLayer("RandomBox")) |
            (1 << LayerMask.NameToLayer("Block"))) != null;
    }

    private void CheckEnemyStep()
    {
        if (MarioCtrl.Instance.IsDead ||
            marioRb.linearVelocity.y > 0.0f)
        {
            return;
        }

        Bounds bounds = bodyCollider.bounds;

        Vector2 checkPos = new Vector2(bounds.center.x, bounds.min.y);
        Vector2 checkSize = new Vector2(bounds.size.x * 0.7f, 0.1f);

        _stepDetected = Physics2D.OverlapBox(checkPos + new Vector2(0f, checkSize.y * 0.5f), checkSize, 0f,
            1 << LayerMask.NameToLayer("Enemy")) != null;
    }

    private void CheckEnemyHitted()
    {
        if (MarioCtrl.Instance.IsDead ||
            MarioCtrl.Instance.IsInvincible)
        {
            return;
        }

        Bounds bounds = bodyCollider.bounds;

        Vector2 checkPos = new Vector2(bounds.center.x, bounds.center.y);
        Vector2 checkSize = new Vector2(bounds.size.x, bounds.size.y * 0.9f);

        _hitDetected = Physics2D.OverlapBox(checkPos + new Vector2(0f, checkSize.y * 0.5f), checkSize, 0f,
            1 << LayerMask.NameToLayer("Enemy")) != null;
    }

    private void FixedUpdate()
    {
        if (MarioCtrl.Instance.IsDead)
        {
            headCollider.enabled = false;
            bodyCollider.enabled = false;
        }
        else
        {
            CheckGround();
            MarioCtrl.Instance.IsGrounded = _groundDetected;

            CheckEnemyStep();
            if (_stepDetected)
            {
                MarioCtrl.Instance.IsStepped = true;
            }

            CheckEnemyHitted();
            if (_hitDetected)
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
