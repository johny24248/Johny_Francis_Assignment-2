using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputAction m_moveAction;
    private InputAction m_lookAction;
    private InputAction m_jumpAction;
    private InputAction m_sprintAction;

    private Animator m_Animator;
    private Vector2 m_lookAmt;
    private Vector2 m_moveAmt;
    private bool m_isSprinting;

    [SerializeField] private float m_walkSpeed = 5f;
    [SerializeField] private float m_runSpeed = 7f;
    [SerializeField] private float m_rotateSpeed = 10f;
    [SerializeField] private float m_jumpSpeed = 5f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask m_groundLayer;
    [SerializeField] private float m_groundCheckDistance = 0.3f;
    private bool m_isGrounded;
    private Rigidbody m_rb;
    private Transform m_cameraTransform;
    private bool canMove = true;

    private void Awake()
    {
        m_moveAction = InputSystem.actions.FindAction("Player/Move");
        m_lookAction = InputSystem.actions.FindAction("Player/Look");
        m_jumpAction = InputSystem.actions.FindAction("Player/Jump");
        m_sprintAction = InputSystem.actions.FindAction("Player/Sprint");

        m_Animator = GetComponent<Animator>();
        m_rb = GetComponent<Rigidbody>();

        if (Camera.main != null)
        {
            m_cameraTransform = Camera.main.transform;
        }

        m_rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
    }

    private void OnEnable()
    {
        if (InputActions != null) InputActions.FindActionMap("Player").Enable();
        PlayerAttack.IsPlayerAttacking += HandleAttackState;
    }

    private void OnDisable()
    {
        if (InputActions != null) InputActions.FindActionMap("Player").Disable();
        PlayerAttack.IsPlayerAttacking -= HandleAttackState;
    }

    private void Update()
    {
        m_moveAmt = m_moveAction != null ? m_moveAction.ReadValue<Vector2>() : Vector2.zero;
        m_lookAmt = m_lookAction != null ? m_lookAction.ReadValue<Vector2>() : Vector2.zero;
        m_isSprinting = m_sprintAction != null && m_sprintAction.IsPressed();

        CheckGroundStatus();

        Debug.Log($"Grounded Status: {m_isGrounded} | Speed Parameter: {m_moveAmt.magnitude}");

        if (m_jumpAction != null && m_jumpAction.WasPressedThisFrame()) Jump();


        if (m_Animator != null)
        {
            m_Animator.SetBool("isGrounded", m_isGrounded);
        }
    }
    private void HandleAttackState(bool isAttacking)
    {
        canMove = !isAttacking;
    }

    private void FixedUpdate()
    {
        if (!canMove)
        {
            m_rb.linearVelocity = new Vector3(0, m_rb.linearVelocity.y, 0f);
            return;
        }
        Move();
    }

    private void Jump()
    {
        if (!m_isGrounded) return;
        m_rb.AddForce(Vector3.up * m_jumpSpeed, ForceMode.Impulse);
        if (m_Animator != null) m_Animator.SetTrigger("Jump");
    }

    private void Move()
    {
        if (m_cameraTransform == null) return;


        Vector3 cameraForward = m_cameraTransform.forward;
        Vector3 cameraRight = m_cameraTransform.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();


        Vector3 moveDirection = (cameraForward * m_moveAmt.y) + (cameraRight * m_moveAmt.x);


        float currentTargetSpeed = m_isSprinting && moveDirection.sqrMagnitude > 0.001f ? m_runSpeed : m_walkSpeed;
        Vector3 targetVelocity = moveDirection * currentTargetSpeed;


        Vector3 currentVelocity = m_rb.linearVelocity;
        m_rb.linearVelocity = new Vector3(targetVelocity.x, currentVelocity.y, targetVelocity.z);

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, m_rotateSpeed * Time.fixedDeltaTime);
        }

        if (m_Animator != null)
        {
            float currentSpeed = moveDirection.sqrMagnitude > 0.001f ? currentTargetSpeed : 0f;
            m_Animator.SetFloat("Speed", currentSpeed, 0.1f, Time.fixedDeltaTime);
        }
    }

    private void CheckGroundStatus()
    {
        Vector3 origin = transform.position + (Vector3.up * 0.1f);
        m_isGrounded = Physics.CheckSphere(origin, m_groundCheckDistance, m_groundLayer, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = m_isGrounded ? Color.green : Color.red;
        Vector3 origin = transform.position + (Vector3.up * 0.1f);
        Gizmos.DrawWireSphere(origin, m_groundCheckDistance);
    }
}