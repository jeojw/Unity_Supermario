using UnityEngine;

public class EnemyCollider : MonoBehaviour
{
    private Enemy enemy;
    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("StepCollider"))
        {
            enemy.IsDead = true;
        }
    }
}
