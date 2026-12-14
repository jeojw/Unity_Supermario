using System;
using UnityEngine;

public abstract class Block : MonoBehaviour
{
    protected Animator blockAnim;
    protected BoxCollider2D blockCol;
    protected AudioSource audioSoure;

    protected virtual void Awake()
    {
        blockAnim = GetComponent<Animator>();
        blockCol = GetComponent<BoxCollider2D>();
        audioSoure = GetComponent<AudioSource>();
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("HeadCollider"))
        {
            OnHit();
        }
    }

    protected void HitEnemy()
    {
        // Physics2D를 이용해서 몬스터 감지
        Bounds bounds = blockCol.bounds;
        float detectHeight = 0.1f;

        Vector2 center = new Vector2(bounds.center.x, bounds.max.y + detectHeight * 0.5f);
        Vector2 size = new Vector2(bounds.size.x, detectHeight);

        Collider2D[] enemies = Physics2D.OverlapBoxAll(center, size, 0f, 1 << LayerMask.NameToLayer("Enemy"));

        foreach (Collider2D enemy in enemies)
        {
            EnemyCollider enCol = enemy.GetComponentInParent<EnemyCollider>();

            enCol.HitByBlock();
        }
    }

    protected abstract void OnHit();
}
