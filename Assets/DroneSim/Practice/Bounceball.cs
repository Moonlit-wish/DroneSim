using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BounceBall : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float jump;
    bool jumping;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() => rb = GetComponent<Rigidbody>();
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        jumping = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
    }


    void FixedUpdate()
    {
        if (jumping)
        {
            rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
        }
    }
}
