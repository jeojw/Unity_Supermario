using UnityEngine;

public class Brick : Block
{
    private bool _isBreak = false;
    protected override void OnHit()
    {
        if (!_isBreak)
        {
            blockAnim.SetTrigger("Brick_Collision");
            SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.BLOCK_COLLISION);
        }
        else
        {
            blockAnim.SetTrigger("Brick_Break");
            SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.BLOCK_BREAK);
        }

        HitEnemy();
    }
}
