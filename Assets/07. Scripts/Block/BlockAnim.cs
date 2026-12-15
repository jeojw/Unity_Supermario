using System;
using UnityEngine;

public class BlockAnim : MonoBehaviour
{
    private Animator blockAnim;
    public event Action OnSpawnItem;
    private void Awake()
    {
        blockAnim = GetComponent<Animator>();

        if (GetComponentInParent<Brick>() != null)
        {
            blockAnim.SetTrigger("Brick");
        }
        else if (GetComponentInParent<HiddenBlock>() != null)
        {

        }
        else if (GetComponentInParent<RandomBox>() != null)
        {
            blockAnim.SetTrigger("RandomBox");
        }

    }

    public void FinishedCollision()
    {
        if (GetComponentInParent<Brick>() != null)
        {
            blockAnim.SetTrigger("Brick_Collision_Finished");
        }
        else if (GetComponentInParent<RandomBox>() != null)
        {
            blockAnim.SetTrigger("RandomBox_Collision_Finished");
        }
    }

    public void SpawnItemEvent()
    {
        OnSpawnItem?.Invoke();
    }
}
