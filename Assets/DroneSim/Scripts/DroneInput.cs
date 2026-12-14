using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class DroneInput : MonoBehaviour
{
    [SerializeField] float mouseSensitivity = 0.005f;

   
    InputAction throttle;
    InputAction yaw;
    InputAction pitch;
    InputAction roll;
    InputAction reset;
    InputAction mouseStick;
    InputAction mouseDelta;

    Vector2 virtualStick;


    public float Throttle => throttle.ReadValue<float>();
    public float Yaw => yaw.ReadValue<float>();
    public float Pitch => Mathf.Clamp(pitch.ReadValue<float>()+ virtualStick.y, -1.0f, 1.0f);   
    public float Roll => Mathf.Clamp(roll.ReadValue<float>()+ virtualStick.x, -1.0f, 1.0f); 
    public bool ResetPressed => reset.WasPressedThisFrame();
    public Vector2 MouseDelta => mouseDelta.ReadValue<Vector2>();
   
    
    void Awake()
    {
        throttle = InputSystem.actions.FindAction("Drone/Throttle",true);
        yaw = InputSystem.actions.FindAction("Drone/Yaw",true);
        pitch = InputSystem.actions.FindAction("Drone/Pitch",true);
        roll = InputSystem.actions.FindAction("Drone/Roll",true);
        reset = InputSystem.actions.FindAction("Drone/Reset",true);
        mouseStick = InputSystem.actions.FindAction("Drone/MouseStick",true);
        mouseDelta = InputSystem.actions.FindAction("Drone/MouseDelta",true);
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (mouseStick.IsPressed())
        {
            if (Time.timeScale == 0)
            {
                return;
            }

            virtualStick += MouseDelta * mouseSensitivity;

            virtualStick.x = Mathf.Clamp(virtualStick.x + MouseDelta.x * mouseSensitivity, -1f, 1f);
            virtualStick.y = Mathf.Clamp(virtualStick.y + MouseDelta.y * mouseSensitivity, -1f, 1f);
           
         }
        
        else
        {
            virtualStick = Vector2.zero;
        }
    }
}
