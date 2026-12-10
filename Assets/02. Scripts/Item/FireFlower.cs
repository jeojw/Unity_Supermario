using UnityEngine;

public class FireFlower : Item
{
    protected override void SpawnItem()
    {
        itemAnim.SetAnimTrigger("Flower");
        itemCollider.offset = new Vector2(itemCollider.offset.x, itemCollider.offset.y + 0.16f);
    }
}
