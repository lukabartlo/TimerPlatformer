using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Input (New Input System)")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _jumpAction;

    [Header("Déplacement")]
    [SerializeField] private float _moveSpeed = 8f;
    [SerializeField] private float _acceleration = 60f;
    [SerializeField] private float _deceleration = 70f;

    [Header("Saut")]
    [SerializeField] private float _jumpForce = 14f;
    [SerializeField] private float _jumpCutMultiplier = 0.5f;
    [SerializeField] private float _coyoteTime = 0.1f;
    [SerializeField] private float _jumpBufferTime = 0.1f;
    [SerializeField] private float _fallGravityMultiplier = 1.8f;

    [Header("Détection du sol (automatique, basée sur le collider)")]
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _groundCheckDistance = 0.1f;
    [SerializeField] private float _groundCheckWidthFactor = 0.9f;

    private Rigidbody2D _rb;
    private Collider2D _col;
    private float _moveInput;
    private float _coyoteCounter;
    private float _jumpBufferCounter;
    private float _defaultGravityScale;
    private bool _isGrounded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _defaultGravityScale = _rb.gravityScale;

        if (_groundLayer.value == 0)
            Debug.LogError("[PlayerController2D] _groundLayer est sur 'Nothing' : sélectionne le layer de tes plateformes !", this);
        if (_jumpAction == null || _moveAction == null)
            Debug.LogError("[PlayerController2D] _moveAction ou _jumpAction n'est pas assignée !", this);
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
        _jumpAction.action.Enable();
        _jumpAction.action.performed += OnJumpPerformed;
        _jumpAction.action.canceled += OnJumpCanceled;
    }

    private void OnDisable()
    {
        _jumpAction.action.performed -= OnJumpPerformed;
        _jumpAction.action.canceled -= OnJumpCanceled;
        _moveAction.action.Disable();
        _jumpAction.action.Disable();
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        _jumpBufferCounter = _jumpBufferTime;
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        if (_rb.linearVelocity.y > 0f)
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * _jumpCutMultiplier);
    }

    private void GetGroundBox(out Vector2 center, out Vector2 size)
    {
        Bounds b = _col.bounds;
        size = new Vector2(b.size.x * _groundCheckWidthFactor, _groundCheckDistance);
        center = new Vector2(b.center.x, b.min.y - _groundCheckDistance * 0.5f);
    }

    private bool CheckGround()
    {
        GetGroundBox(out Vector2 center, out Vector2 size);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, _groundLayer);
        foreach (Collider2D hit in hits)
        {
            if (hit != _col && !hit.isTrigger) return true;
        }
        return false;
    }

    private void Update()
    {
        _moveInput = _moveAction.action.ReadValue<Vector2>().x;

        _isGrounded = CheckGround();

        if (_isGrounded && _rb.linearVelocity.y <= 0.1f)
            _coyoteCounter = _coyoteTime;
        else
            _coyoteCounter -= Time.deltaTime;

        _jumpBufferCounter -= Time.deltaTime;

        if (_jumpBufferCounter > 0f && _coyoteCounter > 0f)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
            _jumpBufferCounter = 0f;
            _coyoteCounter = 0f;
        }

        if (_moveInput != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(_moveInput);
            transform.localScale = scale;
        }
    }

    private void FixedUpdate()
    {
        float targetSpeed = _moveInput * _moveSpeed;
        float rate = Mathf.Abs(targetSpeed) > 0.01f ? _acceleration : _deceleration;
        float newX = Mathf.MoveTowards(_rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        _rb.linearVelocity = new Vector2(newX, _rb.linearVelocity.y);

        _rb.gravityScale = _rb.linearVelocity.y < 0f
            ? _defaultGravityScale * _fallGravityMultiplier
            : _defaultGravityScale;
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D c = _col != null ? _col : GetComponent<Collider2D>();
        if (c == null) return;

        Bounds b = c.bounds;
        Vector2 size = new Vector2(b.size.x * _groundCheckWidthFactor, _groundCheckDistance);
        Vector2 center = new Vector2(b.center.x, b.min.y - _groundCheckDistance * 0.5f);

        Gizmos.color = Application.isPlaying && _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}