using UnityEngine;

public class Mushroom : Item
{
    Rigidbody2D mushroomRb;
    private void Awake()
    {
        mushroomRb = GetComponentInChildren<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        
    }
}
