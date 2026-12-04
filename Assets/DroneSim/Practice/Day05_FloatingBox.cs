using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Day05_FloatingBox : MonoBehaviour
{
    [SerializeField] float lift = 15f; // 중력 9.81보다 커야 뜬다.

    Rigidbody rb;
    bool lifting;

    void Awake() => rb = GetComponent<Rigidbody>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        lifting = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
    }
    void FixedUpdate()
    {
        if (lifting) rb.AddForce(Vector3.up * lift, ForceMode.Acceleration);
    }
}
