using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    [Header("Keyboard Movement")]
    public float wasdSpeed = 5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
        MinionTint.Apply(gameObject, new Color(0.5f, 0f, 0.5f));
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsFinished) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                agent.SetDestination(hit.point);
            }
        }

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z = -1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1f;

        Vector3 inputDir = new Vector3(x, 0, z).normalized;

        if (inputDir.magnitude > 0.1f)
        {
            agent.ResetPath();
            agent.Move(inputDir * wasdSpeed * Time.deltaTime);
            transform.forward = Vector3.Slerp(transform.forward, inputDir, Time.deltaTime * 10f);
        }
    }
}
