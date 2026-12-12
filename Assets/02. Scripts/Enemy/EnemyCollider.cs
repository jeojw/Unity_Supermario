using System.Collections.Generic;
using UnityEngine;

public class EnemyCollider : MonoBehaviour
{
    private BoxCollider2D enemyCol;
    private Enemy enemy;

    private void Awake()
    {
        enemyCol = GetComponent<BoxCollider2D>();
        enemy = GetComponent<Enemy>();
    }

    public void HitByBlock()
    {
        enemy.Collisioned = true;
        enemy.IsDead = true;
        enemyCol.enabled = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider == enemyCol)
        {
            if (collision.collider.CompareTag("StepCollider"))
            {
                enemy.Stepped = true;
                enemy.IsDead = true;
                enemyCol.enabled = false;
            }
            else if (collision.collider.CompareTag("Fireball"))
            {
                enemy.Collisioned = true;
                enemy.IsDead = true;
                enemyCol.enabled = false;
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Brick") ||
            collision.transform.CompareTag("RandomBox"))
        {
            enemy.Collisioned = true;
            enemy.IsDead = true;
            enemyCol.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (enemyCol.enabled)
        {
            Bounds bounds = enemyCol.bounds;
            float detectWidth = 0.02f;

            Vector2 leftCenter = new Vector2(bounds.min.x - detectWidth * 0.5f, bounds.center.y);
            Vector2 rightCenter = new Vector2(bounds.max.x + detectWidth * 0.5f, bounds.center.y);
            Vector2 size = new Vector2(detectWidth, bounds.size.y);

            Collider2D[] leftBlocks = Physics2D.OverlapBoxAll(leftCenter, size, 0f, 1 << LayerMask.NameToLayer("Block"));
            Collider2D[] rightBlocks = Physics2D.OverlapBoxAll(rightCenter, size, 0f, 1 << LayerMask.NameToLayer("Block"));

            if (leftBlocks.Length != 0)
            {
                enemy.IsRight = true;
            }
            else if (rightBlocks.Length != 0)
            {
                enemy.IsRight = false;
            }
        }
    }
}
