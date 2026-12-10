using UnityEngine;

public class RandomBox : Block
{
    [SerializeField]
    private GameObject itemPrefab;
    private Item item;

    protected override void Awake()
    {
        base.Awake();

        item = itemPrefab.GetComponent<Item>();
    }

    protected override void OnHit()
    {
        blockAnim.SetTrigger("RandomBox_Collision");
        GameObject spawnedItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);

        if (item.IsSpawn)
        {
            return;
        }
        item.IsSpawn = true;
    }
}
