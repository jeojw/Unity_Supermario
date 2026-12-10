using System.Collections.Generic;
using UnityEngine;

public class EnemyCollider : MonoBehaviour
{
    private Collider2D enemyCol;
    private List<Collider2D> sideCols = new();
    private Collider2D bottomCol;
    private Enemy enemy;

    private void Awake()
    {
        enemyCol = GetComponent<Collider2D>();
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            sideCols.Add(col);
        }
        bottomCol = GameObject.FindWithTag("BottomCollider").GetComponent<Collider2D>();
        enemy = GetComponent<Enemy>();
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
                foreach (Collider2D col in sideCols)
                {
                    col.enabled = false;
                }
                bottomCol.enabled = false;
            }
            else if (collision.collider.CompareTag("Fireball"))
            {
                enemy.Collisioned = true;
                enemy.IsDead = true;
                enemyCol.enabled = false;
                foreach (Collider2D col in sideCols)
                {
                    col.enabled = false;
                }
                bottomCol.enabled = false;
            }
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (sideCols.Contains(collision))
        {
            if (collision.transform.CompareTag("Ground") ||
            collision.transform.CompareTag("Stair") ||
            collision.transform.CompareTag("Brick") ||
            collision.transform.CompareTag("RandomBox") ||
            collision.transform.CompareTag("Pipe"))
            {
                enemy.IsRight = !enemy.IsRight;
            }
        }
        
        else
        {
            if (collision.transform.CompareTag("Brick") ||
                collision.transform.CompareTag("RandomBox"))
            {
                enemy.Collisioned = true;
                enemy.IsDead = true;
                enemyCol.enabled = false;
                foreach (Collider2D col in sideCols)
                {
                    col.enabled = false;
                }
                bottomCol.enabled = false;
            }
        }
    }
}
