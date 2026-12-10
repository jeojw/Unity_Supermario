using UnityEngine;

public class Mushroom : Item
{
    Rigidbody2D mushroomRb;
    protected override void Awake()
    {
        base.Awake();

        mushroomRb = GetComponentInChildren<Rigidbody2D>();
    }

    protected override void SpawnItem()
    {
        itemAnim.SetAnimTrigger("Mushroom");
    }

    private void FixedUpdate()
    {
        
    }
}
