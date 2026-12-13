using System;
using UnityEngine;

public class Flag : Block
{
    protected override void Awake()
    {
        base.Awake();

        blockAnim = GameObject.FindWithTag("FlagBanner").GetComponent<Animator>();
    }
    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("LeftSideCollider") ||
            collision.collider.CompareTag("RightSideCollider"))
        {
            blockAnim.SetTrigger("Flag");
            MarioCtrl.Instance.ClearStage();
        }
    }

    protected override void OnHit()
    {
        return;
    }
}
