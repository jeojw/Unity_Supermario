using System;
using UnityEngine;

public class ItemAnim : MonoBehaviour
{
    private Animator itemAnim;
    private Item item;

    private void Awake()
    {
        itemAnim = GetComponent<Animator>();
        item = GetComponentInParent<Item>();
    }

    public void InitFinished()
    {
        item.EnableCollider();
    }

    public void SetAnimTrigger(string param)
    {
        itemAnim.SetTrigger(param);
    }
}
