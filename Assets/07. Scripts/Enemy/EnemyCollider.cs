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

    private void CheckSideCollision()
    {
        Bounds bounds = enemyCol.bounds;
        float detectWidth = 0.02f;

        Vector2 leftCenter = new Vector2(bounds.min.x - detectWidth * 0.5f, bounds.center.y);
        Vector2 rightCenter = new Vector2(bounds.max.x + detectWidth * 0.5f, bounds.center.y);
        Vector2 checkSize = new Vector2(detectWidth, bounds.size.y);

        Collider2D[] leftBlocks = Physics2D.OverlapBoxAll(leftCenter, checkSize, 0f, 
                                                          (1 << LayerMask.NameToLayer("Block")) |
                                                          (1 << LayerMask.NameToLayer("Pipe")) |
                                                          (1 << LayerMask.NameToLayer("Brick")));
        Collider2D[] rightBlocks = Physics2D.OverlapBoxAll(rightCenter, checkSize, 0f,
                                                           (1 << LayerMask.NameToLayer("Block")) |
                                                           (1 << LayerMask.NameToLayer("Pipe")) |
                                                           (1 << LayerMask.NameToLayer("Brick")));

        if (leftBlocks.Length != 0)
        {
            enemy.IsRight = true;
        }
        else if (rightBlocks.Length != 0)
        {
            enemy.IsRight = false;
        }
    }

    private void CheckStepped()
    {
        Bounds bounds = enemyCol.bounds;

        Vector2 checkSize = new Vector2(bounds.size.x, 0.02f);
        Vector2 headCenter = new Vector2(bounds.center.x, bounds.max.y);

        RaycastHit2D hit = Physics2D.BoxCast(headCenter, checkSize, 0f, Vector2.up, 0.025f, 1 << LayerMask.NameToLayer("Player"));

        if (hit.collider != null && hit.fraction > 0 && hit.normal.y < -0.6f)
        {
            enemy.Stepped = true;
            enemy.IsDead = true;
            enemyCol.enabled = false;
        }
    }

    private void CheckCollisioned()
    {
        Bounds bounds = enemyCol.bounds;

        Vector2 center = new Vector2(bounds.center.x, bounds.center.y);
        Vector2 checkSize = new Vector2(bounds.size.x, bounds.size.y);

        if (Physics2D.OverlapBox(center, checkSize, 0f, 1 << LayerMask.NameToLayer("Fireball")) != null)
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
            CheckSideCollision();
            CheckStepped();
            CheckCollisioned();
        }
    }
}
