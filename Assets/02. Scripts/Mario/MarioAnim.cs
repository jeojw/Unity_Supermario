using UnityEngine;
using static MarioCtrl;

public class MarioAnim : MonoBehaviour
{
    private Animator marioAnim;

    private void Awake()
    {
        marioAnim = GetComponent<Animator>();
    }

    public void SetMove(float velocity)
    {
        marioAnim.SetFloat("Velocity.x", Mathf.Abs(velocity));
    }
    
    public void SetAnimTrigger(string animName)
    {
        marioAnim.SetTrigger(animName);
    }

    public void SetAnimBoolen(string animName, bool _boolen)
    {
        marioAnim.SetBool(animName, _boolen);
    }

    public void AnimPlay(string animName)
    {
        marioAnim.Play(animName);
    }

    //public void InivincibleFinished()
    //{
    //    if (_isInvincible)
    //    {
    //        _isInvincible = false;
    //    }
    //}

    public void PlayChangeToGiant()
    {
        marioAnim.Play("Base Layer.Giant Mario.Change_to_Giant");
    }

    public void PlayChangeToFlower()
    {
        marioAnim.Play("Base Layer.Flower Mario.Change_to_Flower");
        marioAnim.SetTrigger("Flower");
    }

    public void PlayChangeToNormal()
    {
        marioAnim.Play("Base Layer.Normal Mario.Change_to_Normal");
    }

    public void PlayFinishedNormal()
    {
        marioAnim.SetTrigger("Shrink");
    }

    public void PlayFinishedGiant()
    {
        marioAnim.SetTrigger("Grow");
    }
}
