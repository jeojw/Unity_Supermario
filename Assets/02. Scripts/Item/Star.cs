using UnityEngine;

public class Star : Item

{
    Rigidbody2D starRb;
    private void Awake()
    {
        starRb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        
    }
}
