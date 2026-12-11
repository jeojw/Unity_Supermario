using UnityEngine;

public class Brick : Block
{
    protected override void OnHit()
    {
        blockAnim.SetTrigger("Brick_Collision");

        HitEnemy();
    }
}
