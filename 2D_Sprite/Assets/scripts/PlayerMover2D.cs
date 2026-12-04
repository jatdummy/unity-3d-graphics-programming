using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover2D : MonoBehaviour
{
    private const string PARAM_IS_RUNNING = "IsRunning";

    [SerializeField] private float _moveSpeed = 3f;

    private readonly int _isRunningId = Animator.StringToHash(PARAM_IS_RUNNING);

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _moveInput;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        Move();
        UpdateAnimation();
    }

    /// <summary>
    /// Move 액션 입력 시 PlayerInput이 부르는 메서드
    /// </summary>
    /// <param name="value">액션 값</param>
    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    private void CacheComponents()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Move()
    {
        Vector3 direction = new Vector3(_moveInput.x, 0f, 0f);
        transform.Translate(direction * _moveSpeed * Time.deltaTime);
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