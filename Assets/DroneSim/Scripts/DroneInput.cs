using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Windows;

public class DroneInput : MonoBehaviour
{
    [SerializeField] float mouseSensitivity = 0.005f;
    [SerializeField] float gimbalSensitivity = 0.05f;
    public CameraSwithcher cameraSwitcher;
    InputAction throttle;
    InputAction yaw;
    InputAction pitch;
    InputAction roll;
    InputAction reset;
    InputAction mouseStick;
    InputAction mouseDelta;

    Vector2 virtualStick;
    public Vector2 gimbalStick;
  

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
        if (Time.timeScale == 0)
        {
            return;
        }


        if (mouseStick.IsPressed())
        {
            //Debug.Log($"현재 모드: {cameraSwitcher.CurrentMode}");

            if (cameraSwitcher.CurrentMode == CameraSwithcher.CameraMode.Gimbal)
            {

                virtualStick = Vector2.zero;

                Vector2 gimbalStick2 = gimbalStick + (MouseDelta * gimbalSensitivity);
                gimbalStick.x = Mathf.Clamp(gimbalStick2.x, -90f, 90f);
                gimbalStick.y = Mathf.Clamp(gimbalStick2.y, -90f, 30f);
            }
            else
            {
                Vector2 nextStick = virtualStick + (MouseDelta * mouseSensitivity);
                virtualStick.x = Mathf.Clamp(nextStick.x, -1f, 1f);
                virtualStick.y = Mathf.Clamp(nextStick.y, -1f, 1f);
            }
         }
        
        else
        {
            virtualStick = Vector2.zero;
        }
    }
}
