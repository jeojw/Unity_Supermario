using UnityEngine;

public class MarioCollider : MonoBehaviour
{
    private BoxCollider2D headCollider;
    private BoxCollider2D stepCollider;
    private MarioCtrl marioCtrl;

    private void Awake()
    {
        headCollider = GameObject.FindWithTag("HeadCollider").GetComponent<BoxCollider2D>();
        stepCollider = GameObject.FindWithTag("StepCollider").GetComponent<BoxCollider2D>();
        marioCtrl = GetComponent<MarioCtrl>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Ground") && collision.otherCollider == stepCollider)
        {
            marioCtrl.IsGrounded = true;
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
