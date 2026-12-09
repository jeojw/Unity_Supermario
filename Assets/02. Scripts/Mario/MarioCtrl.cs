using UnityEngine;

public class MarioCtrl : MonoBehaviour
{
    private float _walkForce = 7.5f;
    private float _runForce = 15f;
    private float _jumpForce = 2f;
    private float _stepForce = 0.5f;
    private float _maxWalkSpeed = 3f;
    private float _maxRunSpeed = 5f;
    private float _maxJumpSpeed = 6f;
    private bool _isRight = true;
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
        set { _isInvincible = value; }
    }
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
    public bool isClear;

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
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        marioRigidbody = GetComponent<Rigidbody2D>();
        marioAnim = GetComponentInChildren<MarioAnim>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _curType = MarioType.NORMAL;
    }
    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
        
    //}

    private void Flip()
    {
        _isRight = !_isRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public void ChangeToNormal()
    {
        _canMove = false;
        _isInvincible = true;
    }

    public void FinishedNormal()
    {
        _canMove = true;
        _curType = MarioType.NORMAL;
    }

    public void ChangeToGiant()
    {
        if (_curType != MarioType.NORMAL || _isDead)
        {
            return;
        }

        _canMove = false;
        _isInvincible = true;

        marioAnim.PlayChangeToGiant();
    }

    public void FinishedGiant()
    {
        _canMove = true;
        _isInvincible = false;
        _curType = MarioType.GIANT;
    }

    public void ChangeToFlower()
    {
        if (_curType != MarioType.GIANT || _isDead)
        {
            return;
        }

        _curType = MarioType.FLOWER;
    }

    // Update is called once per frame
    void Update()
    {
        if (_canMove && !_isDead)
        {
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");

            marioAnim.SetMove(Mathf.Abs(h));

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

            _isRun = (h != 0 && (Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftControl)));
        }

        else if (_isDead)
        {
            marioAnim.AnimPlay("Base Layer.Normal Mario.Death");
        }

        if (isClear)
        {
            marioAnim.AnimPlay("Normal_Clear");
        }
    }

    private void FixedUpdate()
    {
        if (!_canMove || _isDead)
        {
            marioRigidbody.linearVelocity = Vector2.zero;

            if (_isDead && !_playDeathAnim)
            {
                marioRigidbody.mass = 1f;
                _playDeathAnim = true;
            }
        }
        else
        {
            marioRigidbody.mass = 1f;
        }

        if (h > 0)
        {
            marioRigidbody.AddForce(_isRun ? Vector2.right * _runForce : Vector2.right * _walkForce);
        }
        else if (h < 0)
        {
            marioRigidbody.AddForce(_isRun ? -Vector2.right * _runForce : -Vector2.right * _walkForce);
        }

        if ((h > 0 && !_isRight ) ||
            (h < 0 && _isRight))
        {
            Flip();
        }

        if (_isJump)
        {
            marioRigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        }

        if (marioRigidbody.linearVelocity.y >= _maxJumpSpeed)
        {
            _isJump = false;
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

        if (_isStepped)
        {
            marioRigidbody.AddForce(Vector2.up * _stepForce, ForceMode2D.Impulse);
            _isStepped = false;
        }

        //Debug.Log(marioRigidbody.linearVelocity.x);
    }
}
