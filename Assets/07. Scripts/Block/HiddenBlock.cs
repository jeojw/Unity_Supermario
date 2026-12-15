using UnityEngine;

public class HiddenBlock : RandomBox
{
    [SerializeField]
    private GameObject starPrefab;
    [SerializeField]
    private GameObject oneUpPrefab;

    protected override void OnHit()
    {
        blockAnim.SetTrigger("Hidden_Block");
        if (!_isConversioned)
        {
            if (starPrefab != null || oneUpPrefab != null)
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

    protected override void StartSpawnItem()
    {
        GameObject spawnedItem;
        if (starPrefab != null)
        {
            spawnedItem = Instantiate(starPrefab, transform.position, Quaternion.identity);
            spawnedItem.GetComponent<Item>().IsSpawn = true;
        }
        else if (oneUpPrefab != null)
        {
            spawnedItem = Instantiate(oneUpPrefab, transform.position, Quaternion.identity);
            spawnedItem.GetComponent<Item>().IsSpawn = true;
        }
        else
        {
            spawnedItem = Instantiate(coinPrefab, transform.position + new Vector3(0, 0.64f, 0), Quaternion.identity);
            spawnedItem.GetComponent<Item>().IsSpawn = true;
        }
    }
}
