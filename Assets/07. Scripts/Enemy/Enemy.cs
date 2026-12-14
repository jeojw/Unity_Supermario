using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    protected float _walkSpeed = 2f;
    protected bool _stepped = false;
    public bool Stepped
    {
        set { _stepped = value; }
    }
    protected bool _collisioned = false;
    public bool Collisioned
    {
        set { _collisioned = value; }
    }
    protected bool _isDead = false;
    public bool IsDead
    {
        get { return _isDead; }
        set { _isDead = value; }
    }
    protected bool _isRight = false;
    public bool IsRight
    {
        get { return _isRight; }
        set { _isRight = value; }
    }
    protected bool detectCamera = false;

    protected Rigidbody2D enemyRb;
    protected AudioSource audioSource;
    protected EnemyAnim enemyAnim;
    protected void Awake()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        enemyAnim = GetComponentInChildren<EnemyAnim>();
    }

    // Update is called once per frame
    protected void Update()
    {
        if (Camera.main.transform.position.x + (Camera.main.orthographicSize * 2f * Camera.main.aspect / 2) > transform.position.x)
        {
            detectCamera = true;
        }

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
                SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.ENEMY_STEPPED);
                enemyAnim.PlayDeathAnimStepped();
                _stepped = false;
            }
            else if (_collisioned)
            {
                SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.ENEMY_KICKED);
                enemyAnim.PlayDeathAnimCollisioned();
                _collisioned = false;
            }
        }
    }

    protected void FixedUpdate()
    {
        if (!_isDead && detectCamera)
        {
            enemyRb.linearVelocity = new Vector2(_isRight ? _walkSpeed : -_walkSpeed, enemyRb.linearVelocity.y);
        }
    }
}
