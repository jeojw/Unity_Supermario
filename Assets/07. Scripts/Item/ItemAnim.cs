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
        if (this.transform.root.CompareTag("Flower"))
        {
            itemAnim.SetTrigger("Flower_Inited");
        }
        else if (this.transform.root.CompareTag("Star"))
        {
            itemAnim.SetTrigger("Star_Inited");
        }
        item.EnableCollider();
    }

    public void SetAnimTrigger(string param)
    {
        itemAnim.SetTrigger(param);
    }
}
