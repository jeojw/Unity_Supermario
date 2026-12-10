using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float _walkSpeed = 2f;
    private bool _stepped = false;
    public bool Stepped
    {
        set { _stepped = value; }
    }
    private bool _collisioned = false;
    public bool Collisioned
    {
        set { _collisioned = value; }
    }
    private bool _isDead = false;
    public bool IsDead
    {
        get { return _isDead; }
        set { _isDead = value; }
    }
    private bool _isRight = false;
    public bool IsRight
    {
        get { return _isRight; }
        set { _isRight = value; }
    }
    private Rigidbody2D enemyRb;
    private EnemyAnim enemyAnim;
    private void Awake()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        enemyAnim = GetComponentInChildren<EnemyAnim>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_isDead)
        {
            enemyAnim.SetMove(_walkSpeed);
        }
        else
        {
            enemyRb.linearVelocity = Vector2.zero;
            enemyRb.bodyType = RigidbodyType2D.Kinematic;
            enemyAnim.SetMove(0.0f);
            if (_stepped)
            {
                enemyAnim.PlayDeathAnimStepped();
            }
            else if (_collisioned)
            {
                Debug.Log("Die");
                enemyAnim.PlayDeathAnimCollisioned();
            }
        }
    }

    private void FixedUpdate()
    {
        //if (!_isDead)
        //{
        //    enemyRb.linearVelocity = new Vector2(_isRight ? _walkSpeed : -_walkSpeed, enemyRb.linearVelocity.y);
        //}
    }
}
