using UnityEngine;

public class FireFlower : Item
{
    protected override void SpawnItem()
    {
        itemAnim.SetTrigger("Flower");
    }
}
