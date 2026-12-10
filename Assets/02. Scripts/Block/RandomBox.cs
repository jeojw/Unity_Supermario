using UnityEngine;

public class RandomBox : Block
{
    [SerializeField]
    private GameObject itemPrefab;

    protected override void Awake()
    {
        base.Awake();

    }

    protected override void OnHit()
    {
        blockAnim.SetTrigger("RandomBox_Collision");
        GameObject spawnedItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);

        spawnedItem.GetComponent<Item>().IsSpawn = true;
    }
}
