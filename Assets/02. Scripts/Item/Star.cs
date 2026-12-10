using UnityEngine;

public class Star : Item

{
    Rigidbody2D starRb;
    protected override void Awake()
    {
        base.Awake();

        starRb = GetComponent<Rigidbody2D>();
    }

    protected override void SpawnItem()
    {
        itemAnim.transform.CompareTag("Star");
    }

    private void FixedUpdate()
    {
        
    }
}
