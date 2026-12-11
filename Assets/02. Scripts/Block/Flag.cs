using System;
using UnityEngine;

public class Flag : Block
{
    private MarioCtrl marioCtrl;
    protected override void Awake()
    {
        base.Awake();

        blockAnim = GameObject.FindWithTag("FlagBanner").GetComponent<Animator>();
        marioCtrl = GameObject.FindWithTag("Player").GetComponent<MarioCtrl>();
    }
    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("LeftSideCollider") ||
            collision.collider.CompareTag("RightSideCollider"))
        {
            blockAnim.SetTrigger("Flag");
            marioCtrl.ClearStage();
        }
    }

    protected override void OnHit()
    {
        return;
    }
}
