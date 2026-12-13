using System;
using UnityEngine;
using UnityEngine.Rendering.UI;
using static UnityEngine.Rendering.DebugUI;

public class MarioCtrl : MonoBehaviour
{
    public static MarioCtrl Instance { get; private set; }
    [SerializeField]
    private GameObject fireball;
    private Transform shootTransform;
    private float _walkForce = 7.5f;
    private float _runForce = 15f;
    private float _jumpForce = 2f;
    private float _stepForce = 3f;
    private float _maxWalkSpeed = 3f;
    private float _maxRunSpeed = 5f;
    private float _maxJumpSpeed = 6f;
    private bool _isRight = true;
    public bool IsRight
    {
        get { return _isRight; }
    }
    private bool _isRun = true;
    private bool _canMove = true;
    public bool CanMove
    {
        get { return _canMove; }
        set { _canMove = value; }
    }
    private bool _isInvincible = false;
    public bool IsInvincible
    {
        get { return _isInvincible; }
    }
    private float _invincibleTime = 2.0f;
    private float _elapsedInvincible = 0.0f;
    private float _startInvincible = 0.0f;
    private bool _isStar = false;
    public bool IsStar
    {
        get { return _isStar; }
        set { _isStar = value; }
    }
    private float _starTime = 2.0f;
    private float _elapsedStar = 0.0f;
    private float _startStar = 0.0f;

    private bool _isDead = false;
    public bool IsDead
    {
        get { return _isDead; }
        set { _isDead = value; }
    }
    private bool _playDeathAnim = false;
    private bool _isGrounded = true;
    public bool IsGrounded
    {
        get { return _isGrounded; }
        set { _isGrounded = value; }
    }
    private bool _isJump = false;
    private bool _isStepped = false;
    public bool IsStepped
    {
        get { return _isStepped; }
        set { _isStepped = value; }
    }
    private bool _isCrouch = false;
    private bool _canAttack = true;
    private float _fireCooldown = 0.2f;
    private float _elapsedFireCooldown = 0.0f;
    private float _startFireCooldown = 0.0f;


    private float cameraWidth;
    private float limitWidth;
   
    private bool _isClear = false;

    public enum MarioType
    {
        NORMAL,
        GIANT,
        FLOWER
    };

    private MarioType _curType;
    public MarioType CurType
    {
        get { return _curType; }
        set { _curType = value; }
    }

    private float h;
    private float v;

    private Rigidbody2D marioRigidbody;
    private MarioAnim marioAnim;
    public static event Action OnMarioDead;
    private SpriteRenderer spriteRenderer;
    private MarioCollider marioCollider;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        marioRigidbody = GetComponent<Rigidbody2D>();
        marioAnim = GetComponentInChildren<MarioAnim>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        marioCollider = GetComponent<MarioCollider>();
        shootTransform = GameObject.FindWithTag("ShootPos").transform;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _curType = MarioType.NORMAL;
        cameraWidth = Camera.main.orthographicSize * 2f * Camera.main.aspect;
        limitWidth = -cameraWidth / 2;
    }

    private void Flip()
    {
        _isRight = !_isRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    private void OnEnable()
    {
        marioAnim.OnFinishedGiant += FinishedGiant;
        marioAnim.OnFinishedNormal += FinishedNormal;
        marioAnim.OnMarioDead += FinishedDeath;
    }

    private void OnDisable()
    {
        marioAnim.OnFinishedGiant -= FinishedGiant;
        marioAnim.OnFinishedNormal -= FinishedNormal;
        marioAnim.OnMarioDead -= FinishedDeath;
    }

    private void FinishedNormal()
    {
        _canMove = true;
        _curType = MarioType.NORMAL;

        marioCollider.ChangeToNormalCollider();
        _startInvincible = Time.time;
    }

    public void ChangeToNormal()
    {
        _canMove = false;
        _isInvincible = true;

        marioAnim.PlayChangeToNormal();
    }

    private void FinishedGiant()
    {
        _canMove = true;
        _isInvincible = false;
        _curType = MarioType.GIANT;

        marioCollider.ChangeToGiantCollider();
    }

    public void ChangeToGiant()
    {
        _canMove = false;
        _isInvincible = true;

        marioAnim.PlayChangeToGiant();
    }

    public void ChangeToFlower()
    {
        marioAnim.PlayChangeToFlower();
        _curType = MarioType.FLOWER;
    }

    public void FinishedDeath()
    {
        OnMarioDead?.Invoke();
    }

    public void ClearStage()
    {
        _isClear = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x >= Camera.main.transform.position.x)
        {
            limitWidth = Camera.main.transform.position.x - (cameraWidth / 2);
        }
       
        if (_canMove && !_isDead)
        {
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");

            if (!_isCrouch)
            {
                marioAnim.SetMove(Mathf.Abs(h));
            }

            if (_isGrounded && Input.GetButton("Jump"))
            {
                _isJump = true;
                marioAnim.SetAnimTrigger("Jump");
            }

            else if (!_isGrounded && Input.GetButtonUp("Jump"))
            {
                _isJump = false;
            }

            if ((marioRigidbody.linearVelocity.x > 0 && h < 0) ||
                (marioRigidbody.linearVelocity.x < 0 && h > 0))
            {
                marioAnim.SetAnimBoolen("Conversion", true);
            }

            else
            {
                marioAnim.SetAnimBoolen("Conversion", false);
            }

            marioAnim.SetAnimBoolen("Grounded", _isGrounded);
            marioAnim.SetAnimBoolen("Crouching", _isCrouch);

            _isRun = (h != 0 && (Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftControl)));

            if (_curType == MarioType.FLOWER)
            {
                if (_canAttack)
                {
                    if (Input.GetKeyDown(KeyCode.X) && !_isCrouch)
                    {
                        _canAttack = false;
                        marioAnim.PlayAttack();
                        GameObject ball = Instantiate(fireball, shootTransform.position, Quaternion.identity);
                        ball.GetComponent<Fireball>().IsRight = _isRight;
                        _startFireCooldown = Time.time;
                    }
                }
                else
                {
                    _elapsedFireCooldown = Time.time - _startFireCooldown;
                    
                    if (_elapsedFireCooldown >= _fireCooldown)
                    {
                        _elapsedFireCooldown = 0.0f;
                        _canAttack = true;
                    }
                }
            }

            _isCrouch = _curType != MarioType.NORMAL && Input.GetKey(KeyCode.DownArrow);
        }

        else if (_isDead)
        {
            if (!_playDeathAnim)
            {
                _playDeathAnim = true;
                marioAnim.PlayDeath();
            }

            return;
        }

        if (_startInvincible > 0.0f)
        {
            _elapsedInvincible = Time.time - _startInvincible;
            if (_elapsedInvincible >= _invincibleTime)
            {
                _elapsedInvincible = 0.0f;
                _startInvincible = 0.0f;
                _isInvincible = false;
            }
        }

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), _isInvincible);

        if (_isClear)
        {
            marioAnim.PlayClear(_curType);
        }
    }

    private void FixedUpdate()
    {
        if (!_canMove || _isDead)
        {
            marioRigidbody.linearVelocity = Vector2.zero;
        }
        else
        {
            marioRigidbody.mass = 1f;
        }

        if (!_isClear)
        {
            if (transform.position.x >= limitWidth)
            {
                if (!_isCrouch)
                {
                    if (h > 0)
                    {
                        marioRigidbody.AddForce(_isRun ? Vector2.right * _runForce : Vector2.right * _walkForce);
                    }
                    else if (h < 0)
                    {
                        marioRigidbody.AddForce(_isRun ? -Vector2.right * _runForce : -Vector2.right * _walkForce);
                    }

                    if (_isRun)
                    {
                        marioRigidbody.linearVelocity = new Vector2(Mathf.Clamp(marioRigidbody.linearVelocity.x, -_maxRunSpeed, _maxRunSpeed),
                                                               marioRigidbody.linearVelocity.y);
                    }
                    else
                    {
                        marioRigidbody.linearVelocity = new Vector2(Mathf.Clamp(marioRigidbody.linearVelocity.x, -_maxWalkSpeed, _maxWalkSpeed),
                                                               marioRigidbody.linearVelocity.y);
                    }

                    if ((h > 0 && !_isRight) ||
                    (h < 0 && _isRight))
                    {
                        Flip();
                    }
                }
            }

            if (_isJump)
            {
                marioRigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
            }

            if (marioRigidbody.linearVelocity.y >= _maxJumpSpeed)
            {
                _isJump = false;
            }

            if (_isStepped)
            {
                marioRigidbody.AddForce(Vector2.up * _stepForce, ForceMode2D.Impulse);
                _isStepped = false;
            }
        }
        else
        {

        }
    }
}
