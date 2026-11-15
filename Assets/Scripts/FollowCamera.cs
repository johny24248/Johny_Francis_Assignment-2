//using UnityEngine;
//using UnityEngine.InputSystem;

//public class FollowCamera : MonoBehaviour
//{
//    [SerializeField] private Transform m_target;
//    [SerializeField] private float m_mouseSensitivity = 5f;
//    [SerializeField] private float m_distanceFromTarget = 5f;
//    [SerializeField] private Vector2 m_pitchMinMax = new Vector2(-20, 80);

//    private float m_yaw;
//    private float m_pitch;
//    private InputAction m_lookAction;

//    private void Awake()
//    {
//        m_lookAction = InputSystem.actions.FindAction("Player/Look");

//        Cursor.lockState = CursorLockMode.Locked;
//        Cursor.visible = false;
//    }


//    void LateUpdate()
//    {
//        if (m_target == null || m_lookAction == null) return;

//        Vector2 lookInput = m_lookAction.ReadValue<Vector2>();

//        m_yaw += lookInput.x * m_mouseSensitivity * Time.deltaTime;
//        m_pitch -= lookInput.y * m_mouseSensitivity * Time.deltaTime;
//        m_pitch = Mathf.Clamp(m_pitch, m_pitchMinMax.x, m_pitchMinMax.y);

//        Vector3 targetRotation = new Vector3(m_pitch, m_yaw);
//        transform.eulerAngles = targetRotation;

//        transform.position = m_target.position + new Vector3(0, 1, 0) - (transform.forward * m_distanceFromTarget);
//    }
//}
using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform m_target;
    [SerializeField] private float m_mouseSensitivity = 5f;
    [SerializeField] private float m_distanceFromTarget = 5f;
    [SerializeField] private Vector2 m_pitchMinMax = new Vector2(-20, 80);

    private float m_yaw;
    private float m_pitch;
    private InputAction m_lookAction;

    private void Awake()
    {
        m_lookAction = InputSystem.actions.FindAction("Player/Look");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (m_target == null || m_lookAction == null) return;

        // READ RAW INPUT: No extra tracking features or triggers
        Vector2 lookInput = m_lookAction.ReadValue<Vector2>();

        // SANITY CHECK: Ignore unnatural spikes caused by window clicks or collision changes
        if (lookInput.sqrMagnitude > 5000f) return;

        m_yaw += lookInput.x * m_mouseSensitivity * Time.deltaTime;
        m_pitch -= lookInput.y * m_mouseSensitivity * Time.deltaTime;
        m_pitch = Mathf.Clamp(m_pitch, m_pitchMinMax.x, m_pitchMinMax.y);

        Vector3 targetRotation = new Vector3(m_pitch, m_yaw);
        transform.eulerAngles = targetRotation;

        transform.position = m_target.position + new Vector3(0, 1, 0) - (transform.forward * m_distanceFromTarget);
    }
}
