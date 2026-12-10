using UnityEngine;

public abstract class Item : MonoBehaviour
{
    protected ItemAnim itemAnim;
    protected Collider2D itemCollider;
    protected bool _isSpawn;
    public bool IsSpawn
    {
        get { return _isSpawn; }
        set { _isSpawn = value;}
    }

    protected virtual void Awake()
    {
        itemAnim = GetComponentInChildren<ItemAnim>();
        itemCollider = GetComponent<Collider2D>();
        itemCollider.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    public void EnableCollider()
    {
        itemCollider.enabled = true;
    }

    void Update()
    {
        if (_isSpawn)
        {
            SpawnItem();
            _isSpawn = false;
        }
    }

    protected abstract void SpawnItem();
}
