using UnityEngine;

public class MarioCtrl : MonoBehaviour
{
    private float _walkForce = 10f;
    private float _runForce = 15f;
    private float _jumpForce = 2f;
    private float _maxWalkSpeed = 3f;
    private float _maxRunSpeed = 10f;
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

    private Rigidbody2D marioRigidbody;
    private Animator marioAnim;

    private void Awake()
    {
        marioRigidbody = GetComponent<Rigidbody2D>();
        marioAnim = GetComponent<Animator>();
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
    // Update is called once per frame
    void Update()
    {
        if (_isGrounded && Input.GetButton("Jump"))
        {
            _isJump = true;
            marioAnim.SetTrigger("Jump");
        }

        else if (!_isGrounded && Input.GetButtonUp("Jump"))
        {
            _isJump = false;
        }

        marioAnim.SetBool("Grounded", _isGrounded);

        if(isClear)
        {
            marioAnim.Play("Normal_Clear");
        }
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (h > 0)
        {
            marioRigidbody.AddForce(new Vector2(_walkForce, 0));
        }
        else if (h < 0)
        {
            marioRigidbody.AddForce(new Vector2(-_walkForce, 0));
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

        marioRigidbody.linearVelocity = new Vector2(Mathf.Clamp(marioRigidbody.linearVelocity.x, -_maxWalkSpeed, _maxWalkSpeed),
                                                    marioRigidbody.linearVelocity.y);
        marioAnim.SetFloat("Velocity.x", Mathf.Abs(h));
    }
}
