using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerController : BaseController
{
    private InputAction _moveInput;
    private InputAction _dashInput;
    private InputAction _jumpInput;
    private InputAction _lightAttackInput;
    private InputAction _heavyAttackInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Awake()
    {
        base.Awake();
        _moveInput = InputSystem.actions.FindAction("Move");
        _dashInput = InputSystem.actions.FindAction("Sprint");
        _jumpInput = InputSystem.actions.FindAction("Jump");
        _lightAttackInput = InputSystem.actions.FindAction("Light Attack");
        _heavyAttackInput = InputSystem.actions.FindAction("Heavy Attack");

        facingDirection.x = 1;
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
    }

    //public override void LateUpdate()
    //{
    //    base.LateUpdate();
    //}

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    private void OnEnable()
    {
        _moveInput.Enable();
        _moveInput.performed += Moving;
        _moveInput.canceled += Moving;

        _dashInput.Enable();
        _dashInput.performed += Dashing;
        _dashInput.canceled += DashCancelled;

        _jumpInput.Enable();
        _jumpInput.performed += Jump;
        _jumpInput.canceled -= Jump;

        _lightAttackInput.Enable();
        _heavyAttackInput.Enable();
        _lightAttackInput.performed += OnAttack;
        _heavyAttackInput.performed += OnAttack;
    }

    private void OnDisable()
    {
        _moveInput.Disable();
        _dashInput.Disable();
        _jumpInput.Disable();
        _lightAttackInput.Disable();
        _heavyAttackInput.Disable();
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            isAirborne = true;
        }
    }

    private void Moving(InputAction.CallbackContext context)
    {
        if (currentState.name == "PlayerHit") { return; }

        followDirection = context.ReadValue<Vector2>();

        if (followDirection.x != 0)
        {
            facingDirection.x = followDirection.x;
        }

        facingDirection.y = followDirection.y;
    }

    private void Dashing(InputAction.CallbackContext context)
    {
        isDashing = true;

        if (currentState.name == "PlayerNeutralAir" && actionCoroutine == null && !usedAirDash)
        {
            actionCoroutine = StartCoroutine(currentState.dashAction.ActionRoutine(this));
        }
    }

    private void DashCancelled(InputAction.CallbackContext context)
    {
        isDashing = false;
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        if (!isAttacking && actionCoroutine == null && !beenHit)
        {
            if (context.action.name == "Light Attack")
            {
                isAttacking = true;
                currentState.transition.decision.ActionCheck(this, AttackType.Light);
                currentAttack = AttackType.Light;
            }
            else if (context.action.name == "Heavy Attack")
            {
                isAttacking = true;
                currentState.transition.decision.ActionCheck(this, AttackType.Heavy);
                currentAttack = AttackType.Heavy;
            }
        }
    }

    public override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
    }
}
