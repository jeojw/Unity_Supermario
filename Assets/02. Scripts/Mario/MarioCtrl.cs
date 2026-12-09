using UnityEngine;

public class MarioCtrl : MonoBehaviour
{
    private float _walkForce = 7.5f;
    private float _runForce = 15f;
    private float _jumpForce = 2f;
    private float _maxWalkSpeed = 3f;
    private float _maxRunSpeed = 5f;
    private float _maxJumpSpeed = 6f;
    private bool _isRight = true;
    private bool _isRun = true;

    private bool _isGrounded = true;
    public bool IsGrounded
    {
        get { return _isGrounded; }
        set { _isGrounded = value; }
    }
    private bool _isJump = false;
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
    private Animator marioAnim;

    private void Awake()
    {
        marioRigidbody = GetComponent<Rigidbody2D>();
        marioAnim = GetComponent<Animator>();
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

    public void ChangeToGiant()
    {
        marioAnim.Play("Base Layer.Giant Mario.Change_to_Giant");
        marioAnim.SetTrigger("Grow");
        _curType = MarioType.GIANT;
    }

    public void ChangeToFlower()
    {
        marioAnim.Play("Base Layer.Flower Mario.Change_to_Giant");
        _curType = MarioType.FLOWER;
    }

    public void ChangeToNormal()
    {
        marioAnim.Play("Base Layer.Flower Mario.Change_to_Giant");
        marioAnim.SetTrigger("Shrink");
        _curType = MarioType.NORMAL;
    }

    // Update is called once per frame
    void Update()
    {
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");

        if (_isGrounded && Input.GetButton("Jump"))
        {
            _isJump = true;
            marioAnim.SetTrigger("Jump");
        }

        else if (!_isGrounded && Input.GetButtonUp("Jump"))
        {
            _isJump = false;
        }

        if ((marioRigidbody.linearVelocity.x > 0 && h < 0) ||
            (marioRigidbody.linearVelocity.x < 0 && h > 0))
        {
            marioAnim.SetBool("Conversion", true);
        }

        else
        {
            marioAnim.SetBool("Conversion", false);
        }

        marioAnim.SetBool("Grounded", _isGrounded);

        _isRun = (h != 0 && (Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftControl)));

        if (isClear)
        {
            marioAnim.Play("Normal_Clear");
        }
    }

    private void FixedUpdate()
    {
        if (h > 0)
        {
            marioRigidbody.AddForce(new Vector2(_isRun ? _runForce : _walkForce, 0));
        }
        else if (h < 0)
        {
            marioRigidbody.AddForce(new Vector2(_isRun ? -_runForce : -_walkForce, 0));
        }

        if ((h > 0 && !_isRight ) ||
            (h < 0 && _isRight))
        {
            Flip();
        }

        if (_isJump)
        {
            marioRigidbody.AddForce(new Vector2(0, _jumpForce), ForceMode2D.Impulse);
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
        marioAnim.SetFloat("Velocity.x", Mathf.Abs(h));

        //Debug.Log(marioRigidbody.linearVelocity.x);
    }
}
