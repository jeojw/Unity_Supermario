using UnityEngine;

public class RandomBox : Block
{
    [SerializeField]
    private GameObject itemPrefab;
    private BlockAnim blockAnimEvent;

    protected override void Awake()
    {
        base.Awake();

        blockAnimEvent = GetComponentInChildren<BlockAnim>();
    }

    private void OnEnable()
    {
        blockAnimEvent.OnSpawnItem += StartSpawnItem;
    }

    private void OnDisable()
    {
        blockAnimEvent.OnSpawnItem -= StartSpawnItem;
    }

    protected override void OnHit()
    {
        blockAnim.SetTrigger("RandomBox_Collision");

        HitEnemy();
    }

    private void StartSpawnItem()
    {
        GameObject spawnedItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);
        spawnedItem.GetComponent<Item>().IsSpawn = true;
    }
}
