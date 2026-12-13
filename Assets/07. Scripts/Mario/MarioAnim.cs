using System;
using UnityEngine;

public class MarioAnim : MonoBehaviour
{
    private Animator marioAnim;
    public event Action OnFinishedGiant;
    public event Action OnFinishedNormal;
    public event Action OnMarioDead;
   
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

    //public void InivincibleFinished()
    //{
    //    if (_isInvincible)
    //    {
    //        _isInvincible = false;
    //    }
    //}

    public void PlayDeath()
    {
        marioAnim.Play("Base Layer.Normal Mario.Death");
    }

    public void PlayClear(MarioCtrl.MarioType _curType)
    {
        marioAnim.Play("Normal_Clear");
    }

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

        OnFinishedNormal?.Invoke();
    }

    public void PlayFinishedGiant()
    {
        marioAnim.SetTrigger("Grow");

        OnFinishedGiant?.Invoke();
    }

    public void PlayAttack()
    {
        marioAnim.Play("Base Layer.Flower Mario.Flower_Attack");
    }

    public void PlayAttackFinished()
    {
        marioAnim.SetTrigger("AttackFinished");
    }

    public void DeathAnimFinished()
    {
        OnMarioDead?.Invoke();
    }
}
