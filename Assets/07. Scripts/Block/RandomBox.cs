using UnityEngine;

public class RandomBox : Block
{
    [SerializeField]
    private GameObject mushroomPrefab;
    [SerializeField]
    private GameObject flowerPrefab;
    [SerializeField]
    protected GameObject coinPrefab;
    protected BlockAnim blockAnimEvent;

    protected bool _isConversioned = false;

    protected override void Awake()
    {
        base.Awake();

        blockAnimEvent = GetComponentInChildren<BlockAnim>();
    }

    protected void OnEnable()
    {
        blockAnimEvent.OnSpawnItem += StartSpawnItem;
    }

    protected void OnDisable()
    {
        blockAnimEvent.OnSpawnItem -= StartSpawnItem;
    }

    protected override void OnHit()
    {
        blockAnim.SetTrigger("RandomBox_Collision");
        if (!_isConversioned)
        {
            if (flowerPrefab != null && mushroomPrefab != null)
            {
                SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.ITEM_SPAWN);
            }
            else
            {
                SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.COIN_SPAWN);
            }
            _isConversioned = true;
        }
        else
        {
            SoundManager.Instance.PlayEffectSFX(audioSoure, SoundDataType.SFX.BLOCK_COLLISION);
        }

        HitEnemy();
    }

    protected virtual void StartSpawnItem()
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
