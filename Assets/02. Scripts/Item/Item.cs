using UnityEngine;

public class Item : MonoBehaviour
{
    private Animator itemAnim;
    private BoxCollider2D itemCollider;
    private bool _isSpawn;
    public bool IsSpawn
    {
        get { return _isSpawn; }
        set { _isSpawn = value;}
    }

    private void Awake()
    {
        itemAnim = GetComponentInChildren<Animator>();
        itemCollider = GetComponent<BoxCollider2D>();
        //itemCollider.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    public void InitFinished()
    {
        itemCollider.enabled = true;
    }

    void Update()
    {
        if (_isSpawn)
        {
            if (this.transform.CompareTag("Mushroom"))
            {
                itemAnim.SetTrigger("Mushroom");
            }
            else if (this.transform.CompareTag("Flower"))
            {
                itemAnim.SetTrigger("Flower");
            }
            else if (this.transform.CompareTag("Star"))
            {
                itemAnim.transform.CompareTag("Star");
            }
            _isSpawn = false;
        }
    }
}
