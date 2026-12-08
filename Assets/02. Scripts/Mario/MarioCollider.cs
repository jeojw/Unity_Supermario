using System.Collections.Generic;
using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private Collider2D headCollider;
    private Collider2D stepCollider;
    private List<Collider2D> sideColliders = new();
    private MarioCtrl marioCtrl;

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

        marioCtrl = GetComponent<MarioCtrl>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Ground"))
        {
            if (collision.otherCollider == stepCollider &&
                !sideColliders.Contains(collision.otherCollider))
            {
                marioCtrl.IsGrounded = true;
            }
        }

        if (collision.transform.CompareTag("Ground") && collision.otherCollider == headCollider)
        {

        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Ground") && collision.otherCollider == stepCollider)
        {
            marioCtrl.IsGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.transform.CompareTag("Enemy"))
        //{

        //}
    }
}
