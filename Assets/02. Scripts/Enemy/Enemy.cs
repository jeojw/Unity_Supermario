using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float _walkSpeed = 2f;
    private bool _isDead = false;
    public bool IsDead
    {
        get { return _isDead; }
        set { _isDead = value; }
    }
    private Rigidbody2D goombaRb;
    private EnemyAnim enemyAnim;
    private void Awake()
    {
        goombaRb = GetComponent<Rigidbody2D>();
        enemyAnim = GetComponentInChildren<EnemyAnim>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!_isDead)
        {

        }
        else
        {
            enemyAnim.PlayDeathAnimStepped();
        }
    }

    private void FixedUpdate()
    {
        if (!_isDead)
        {

        }
    }
}
