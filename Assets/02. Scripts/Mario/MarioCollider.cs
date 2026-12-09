using System.Collections.Generic;
using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private bool _stepDetected = false;
    private bool _hitDetected = false;
    private Collider2D headCollider;
    private Collider2D stepCollider;
    private List<Collider2D> sideColliders = new();

    private Collider2D bodyCollider;
    private MarioCtrl marioCtrl;
    private MarioAnim marioAnim;

    private void Awake()
    {
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("HeadCollider"))
            {
                headCollider = col;
            }
            else if (col.CompareTag("StepCollider"))
            {
                stepCollider = col;
            }
            else if (col.CompareTag("SideCollider"))
            {
                sideColliders.Add(col);
            }
        }
        bodyCollider = GetComponent<Collider2D>();

        marioCtrl = GetComponent<MarioCtrl>();
        marioAnim = GetComponentInChildren<MarioAnim>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (marioCtrl.IsDead)
        {
            return;
        }

        if (collision.transform.CompareTag("Ground") ||
            collision.transform.CompareTag("Brick") ||
            collision.transform.CompareTag("RandomBox"))
        {
            if (collision.otherCollider == stepCollider &&
                !sideColliders.Contains(collision.otherCollider))
            {
                marioCtrl.IsGrounded = true;
            }
        }

        if (collision.transform.CompareTag("Enemy"))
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
            if (collision.transform.CompareTag("Ground"))
            {

            }
            else if (collision.transform.CompareTag("RandomBox"))
            {

            }
            else if (collision.transform.CompareTag("Brick"))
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
        if (collision.transform.CompareTag("Ground") && collision.otherCollider == stepCollider)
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

        if (collision.transform.CompareTag("Mushroom"))
        {
            marioAnim.PlayChangeToGiant();
        }

        else if (collision.transform.CompareTag("Flower"))
        {
            marioAnim.PlayChangeToFlower();
        }

        else if (collision.transform.CompareTag("Star"))
        {

        }
    }

    private void FixedUpdate()
    {
        if (marioCtrl.IsDead)
        {
            headCollider.enabled = false;
            stepCollider.enabled = false;
            foreach (Collider2D col in sideColliders)
            {
                col.enabled = false;
            }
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
                        marioAnim.PlayChangeToNormal();
                        break;

                    case MarioCtrl.MarioType.FLOWER:
                        marioAnim.PlayChangeToNormal();
                        break;
                }
            }

            _stepDetected = false;
            _hitDetected = false;
        }
    }
}
