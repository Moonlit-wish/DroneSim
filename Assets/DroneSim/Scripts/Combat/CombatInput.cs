using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
public class CombatInput : MonoBehaviour
{
    InputAction throttle;
    InputAction yaw;
    InputAction pitch;
    InputAction roll;
    InputAction fire;
    InputAction reload;
    InputAction missile;
    InputAction cursor;


    public float Throttle => throttle.ReadValue<float>();
    public float Yaw => yaw.ReadValue<float>();
    public float Pitch => Mathf.Clamp(pitch.ReadValue<float>(), -1.0f, 1.0f );
    public float Roll => Mathf.Clamp(roll.ReadValue<float>() , -1.0f, 1.0f);
    public bool Fire => fire.IsPressed();
    public bool launch => missile.IsPressed();
    public bool reloading => reload.WasPressedThisFrame();
    public Vector2 aimed => cursor.ReadValue<Vector2>();
    
    void Awake()
    {
        throttle = InputSystem.actions.FindAction("Combat/Throttle", true);
        yaw = InputSystem.actions.FindAction("Combat/Yaw", true);
        pitch = InputSystem.actions.FindAction("Combat/Pitch", true);
        roll = InputSystem.actions.FindAction("Combat/Roll", true);
        fire = InputSystem.actions.FindAction("Combat/Fire", true);
        missile = InputSystem.actions.FindAction("Combat/Fire", true);
        cursor = InputSystem.actions.FindAction("Combat/Cursor", true);
         

    }

    
    void Update()
    {
        if (Time.timeScale == 0)
        {
            return;
        }
        
    } 
}
