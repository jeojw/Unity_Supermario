using System;
using UnityEngine;
using UnityEngine.Rendering.UI;
using static UnityEngine.Rendering.DebugUI;

public class MarioCtrl : MonoBehaviour
{
    public static MarioCtrl Instance { get; private set; }
    [SerializeField]
    private float _walkForce = 7.5f;
    private float _runForce = 15f;
    private float _jumpForce = 7f;
    private float _curJumpForce = 7f;
    private float _coversionForce = 9f;
    private float _stepForce = 6f;
    private float _maxWalkSpeed = 3f;
    private float _maxRunSpeed = 5f;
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

    private readonly Color[] hatColors =
    {
        Color.clear,
        new Color32(12, 147, 0, 255),
        new Color32(181, 49, 32, 255),
        new Color32(0, 0, 0, 255)
    };

    private readonly Color[] clothColors =
    {
        Color.clear,
        new Color32(234, 158, 34, 255),
        new Color32(234, 158, 34, 255),
        new Color32(153, 78, 0, 255)
    };

    private readonly Color[] skinColors =
    {
        Color.clear,
        new Color32(255, 254, 255, 255),
        new Color32(255, 254, 255, 255),
        new Color32(254, 204, 197, 255)
    };

    private float _colorInterval = 0.1f;
    private float _elapsedColorTime = 0f;
    private int _colorIndex = 0;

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
    private float _jumpInterval = 0.08f;
    private float _jumpTimer = 0.0f;
    private int _jumpStack = 0;
    private bool _jumpPressed = false;
    private bool _isStepped = false;
    public bool IsStepped
    {
        get { return _isStepped; }
        set { _isStepped = value; }
    }
    private bool _isCrouch = false;
    private bool _isConversion = false;
    private bool _canAttack = true;
    private float _fireCooldown = 0.2f;
    private float _elapsedFireCooldown = 0.0f;
    private float _startFireCooldown = 0.0f;


    private float cameraWidth;
    private float limitWidth;

    private bool _isGetFlag = false;
    public bool IsGetFlag
    {
        set { _isGetFlag = value; }
    }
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

    private Vector2 curVelocity;

    private GameObject fireball;
    private Transform shootTransform;
    private AudioSource audioSource;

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
        audioSource = GetComponent<AudioSource>();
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

    private void FinishedNormal()
    {
        _canMove = true;
        _curType = MarioType.NORMAL;

        _startInvincible = Time.time;
    }

    public void ChangeToNormal()
    {
        _canMove = false;
        _isInvincible = true;
        marioCollider.ChangeToNormalCollider();
        SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.POWERDOWN);

        marioAnim.PlayChangeToNormal();
    }

    private void FinishedGiant()
    {
        _canMove = true;
        _isInvincible = false;
        _curType = MarioType.GIANT;
    }

    public void ChangeToGiant()
    {
        _canMove = false;
        _isInvincible = true;

        marioCollider.ChangeToGiantCollider();
        SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.POWERUP);

        marioAnim.PlayChangeToGiant();
    }

    public void ChangeToFlower()
    {
        SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.POWERUP);

        marioAnim.PlayChangeToFlower();
        _curType = MarioType.FLOWER;
    }

    public void ChangeToStar()
    {
        _isStar = true;
    }

    public void FinishedStar()
    {
        _isStar = false;
    }

    public void FinishedDeath()
    {
        OnMarioDead?.Invoke();
    }

    public void AddLife()
    {
        SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.GETLIFE);
        GameManager.Instance.AddLife();
    }

    public void ClearStage()
    {
        _isClear = true;
    }

    private void UpdateStarColor()
    {
        _elapsedColorTime += Time.time;

        if (_elapsedColorTime >= _colorInterval)
        {
            _elapsedColorTime = 0f;

            if (_colorIndex == 0)
            {
                marioAnim.ResetStarColor();
            }
            else
            {
                marioAnim.SetStarColor(
                    hatColors[_colorIndex],
                    clothColors[_colorIndex],
                    skinColors[_colorIndex]
                );
            }

            _colorIndex = (_colorIndex + 1) % hatColors.Length;
        }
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
                marioAnim.SetMove(Mathf.Abs(curVelocity.x));
            }

            if (_isGrounded && Input.GetButton("Jump") && !_jumpPressed)
            {
                _isJump = true;
                _jumpPressed = true;
                marioAnim.SetAnimTrigger("Jump");
                SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.JUMP);
            }

            else if (!_isGrounded && Input.GetButtonUp("Jump"))
            {
                _isJump = false;
                _jumpPressed = false;
            }


            _isConversion = (curVelocity.x > 0 && h < 0) || (curVelocity.x < 0 && h > 0);

            marioAnim.SetAnimBoolen("Conversion", _isConversion);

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
                        SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.FIREBALL_SPAWN);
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
                GameManager.Instance.StopBGM();
                SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.DEATH);
                _playDeathAnim = true;
                marioAnim.PlayDeath();
            }

            return;
        }

        if (_isStar && _startStar <= 0.0f)
        {
            UpdateStarColor();
            _startStar = Time.time;
        }

        if (_isStar && _elapsedStar >= _starTime)
        {
            _elapsedStar = 0.0f;
            _startStar = 0.0f;
            _isStar = false;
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

        if (_isGetFlag)
        {
            GameManager.Instance.StopBGM();
            SoundManager.Instance.PlayEffectSFX(audioSource, SoundDataType.SFX.FLAG_GET);
            marioAnim.PlayClear(_curType);
            _isGetFlag = false;
        }
    }

    private void FixedUpdate()
    {
        if (!_canMove || _isDead)
        {
            marioRigidbody.bodyType = RigidbodyType2D.Kinematic;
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
                        if (marioRigidbody.linearVelocity.x < 0)
                        {
                            marioRigidbody.AddForce(-Vector2.right * _coversionForce);
                        }
                        marioRigidbody.AddForce(_isRun ? Vector2.right * _runForce : Vector2.right * _walkForce);
                    }
                    else if (h < 0)
                    {
                        if (marioRigidbody.linearVelocity.x > 0)
                        {
                            marioRigidbody.AddForce(Vector2.right * _coversionForce);
                        }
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

                    Debug.Log(marioRigidbody.linearVelocity);

                    if ((h > 0 && !_isRight) ||
                        (h < 0 && _isRight))
                    {
                        Flip();
                    }
                }
            }

            if (_isJump)
            {
                _jumpTimer += Time.fixedDeltaTime;

                if (_jumpTimer >= _jumpInterval)
                {
                    marioRigidbody.AddForce(Vector2.up * _curJumpForce, ForceMode2D.Impulse);
                    _jumpTimer = 0.0f;
                    _jumpStack++;
                    _curJumpForce /= 2;
                }
            }
            else
            {
                _jumpTimer = _jumpInterval;
                _jumpStack = 0;
                marioRigidbody.AddForce(Vector2.down * 1.5f);
                _curJumpForce = _jumpForce;
            }

            if (_jumpStack >= 3)
            {
                _isJump = false;
                _jumpStack = 0;
                _curJumpForce = _jumpForce; 
            }

            if (_isStepped)
            {
                marioRigidbody.AddForce(Vector2.up * _stepForce, ForceMode2D.Impulse);
                _isStepped = false;
            }

            curVelocity = marioRigidbody.linearVelocity;
        }
        else
        {

        }
    }
}
