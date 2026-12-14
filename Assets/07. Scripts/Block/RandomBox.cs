using UnityEngine;

public class RandomBox : Block
{
    [SerializeField]
    private GameObject mushroomPrefab;
    [SerializeField]
    private GameObject flowerPrefab;
    [SerializeField]
    private GameObject coinPrefab;
    private BlockAnim blockAnimEvent;

    private bool _isConversioned = false;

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
        if (!_isConversioned)
        {
            SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.ITEM_SPAWN);
            _isConversioned = true;
        }
        else
        {
            SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.BLOCK_COLLISION);
        }

        HitEnemy();
    }

    private void StartSpawnItem()
    {
        GameObject spawnedItem;
        if (mushroomPrefab != null && flowerPrefab != null)
        {
            if (MarioCtrl.Instance.CurType == MarioCtrl.MarioType.NORMAL)
            {
                spawnedItem = Instantiate(mushroomPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                spawnedItem = Instantiate(flowerPrefab, transform.position, Quaternion.identity);
            }
            spawnedItem.GetComponent<Item>().IsSpawn = true;
        }
        else
        {
            spawnedItem = Instantiate(coinPrefab, transform.position + new Vector3(0, 0.64f, 0), Quaternion.identity);
            spawnedItem.GetComponent<Item>().IsSpawn = true;
        }
    }
}
