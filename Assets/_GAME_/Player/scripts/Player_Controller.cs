using Unity.Netcode;
using UnityEngine;

[SelectionBase]

public class Player_Controller : NetworkBehaviour
{
    private enum Directions { UP, DOWN, LEFT, RIGHT }
    [Header("Movement Attributes")]
    [SerializeField] float _moveSpeed = 100f;
    [Header("Dependencies")]
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] Animator _animator;
    [SerializeField] SpriteRenderer _spriteRenderer;
    private Vector2 _moveDir = Vector2.zero;
    private Directions _facingDirection = Directions.RIGHT;
    private readonly int _animMoveRight = Animator.StringToHash("Anim_Player_Move_Right");
    private readonly int _animIdleRight = Animator.StringToHash("Anim_Player_Idle_Right");

    private void Update()
    {
        if (!IsOwner) return;
        GatherInput();
        CalculateFacingDirection();
        updateAnimation();
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        MovementUpdate();
    }

    private void GatherInput()
    {
        _moveDir.x = Input.GetAxisRaw("Horizontal");
        _moveDir.y = Input.GetAxisRaw("Vertical");
    }

    private void MovementUpdate()
    {
        _rb.linearVelocity = _moveDir.normalized * _moveSpeed * Time.fixedDeltaTime;
    }

    private void CalculateFacingDirection()
    {
        if (_moveDir.x != 0)
        {
            if (_moveDir.x > 0) // moving right
            {
                _facingDirection = Directions.RIGHT;
            }
            else if (_moveDir.x < 0) // moving left
            {
                _facingDirection = Directions.LEFT;
            }
        }
    }

    private void updateAnimation()
    {
        if (_facingDirection == Directions.LEFT)
        {
            _spriteRenderer.flipX = true;
        }
        else if (_facingDirection == Directions.RIGHT)
        {
            _spriteRenderer.flipX = false;
        }

        if (_moveDir.SqrMagnitude() > 0) // moving
        {
            _animator.CrossFade(_animMoveRight, 0);
        }
        else
        {
            _animator.CrossFade(_animIdleRight, 0);
        }
    }
}
