using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwithcher : MonoBehaviour
{
    [SerializeField] GameObject drone;
    [SerializeField] GameObject person;
    public Vector3 offset = new Vector3(0, 5, -5);
    public float CameraSpeed = 10.0f;
    public InputAction cameraAction;
    bool change;
    void Awake()
    {
        cameraAction = InputSystem.actions.FindAction("Drone/Camera", true);
    }
    
    void Update()
    {

       if (cameraAction.WasPressedThisFrame())
        {
            change = !change;
            
        }

    }

    
    void LateUpdate()
    {
        if (change)
        {
            
            Vector3 forward = drone.transform.forward;

            forward.y = 0f;
            forward = forward.normalized;


            transform.position = drone.transform.position + drone.transform.up * 3f - drone.transform.forward * 5f;

            Vector3 lookForward = drone.transform.position + forward * 4f ;
            transform.LookAt(lookForward);



        }
        else
        {
            
            transform.position = person.transform.position;
            transform.LookAt(drone.transform);

        }
        


    }
}
