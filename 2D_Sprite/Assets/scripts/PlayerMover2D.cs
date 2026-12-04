using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover2D : MonoBehaviour
{
    private const string PARAM_IS_RUNNING = "IsRunning";

    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _jumpSpeed = 10f;
    [SerializeField] private FootChecker _footChecker;

    private readonly int _isRunningId = Animator.StringToHash(PARAM_IS_RUNNING);

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private Vector2 _moveInput;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        Move();
    }

    /// <summary>
    /// Move 액션 입력 시 PlayerInput이 부르는 메서드
    /// </summary>
    /// <param name="value">액션 값</param>
    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    /// <summary>
    /// Jump 액션 입력 시 PlayerInput이 부르는 메서드
    /// </summary>
    /// <param name="value">액션 값</param>
    public void OnJump(InputValue value)
    {
        // 누른 순간만 처리하고, 땅에 있을 때만 점프
        if (!value.isPressed) return;
        if (!_footChecker.IsGrounded) return;

        Jump();
    }

    private void CacheComponents()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Move()
    {
        // y는 중력과 점프가 정한 값을 그대로 두고 x만 입력으로 바꿈
        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.x = _moveInput.x * _moveSpeed;
        _rigidbody.linearVelocity = velocity;
    }

    private void Jump()
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        velocity.y = _jumpSpeed;
        _rigidbody.linearVelocity = velocity;
    }

    private void UpdateAnimation()
    {
        bool isRunning = _moveInput.x != 0f;
        _animator.SetBool(_isRunningId, isRunning);

        // 멈췄을 때는 마지막으로 본 방향 유지
        if (_moveInput.x < 0f)
        {
            _spriteRenderer.flipX = true;
        }
        else if (_moveInput.x > 0f)
        {
            _spriteRenderer.flipX = false;
        }
    }
}