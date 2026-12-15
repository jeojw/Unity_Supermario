using UnityEngine;

public abstract class Item : MonoBehaviour
{
    protected ItemAnim itemAnim;
    protected BoxCollider2D itemCollider;
    protected bool _canMove;
    protected bool _isSpawn;
    public bool IsSpawn
    {
        get { return _isSpawn; }
        set { _isSpawn = value;}
    }

    protected virtual void Awake()
    {
        itemAnim = GetComponentInChildren<ItemAnim>();
        itemCollider = GetComponent<BoxCollider2D>();
        itemCollider.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player") ||
            collision.transform.CompareTag("KillArea"))
        {
            Destroy(this.gameObject);
        }
    }

    public void EnableCollider()
    {
        itemCollider.enabled = true;
    }

    protected void Update()
    {
        if (_isSpawn)
        {
            SpawnItem();
            _isSpawn = false;
        }

        _canMove = itemCollider.enabled;
    }

    protected abstract void SpawnItem();
}
