
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class CameraSwithcher : MonoBehaviour
{
    [SerializeField] GameObject drone;
    [SerializeField] GameObject person;
    [SerializeField] DroneInput droneInput;
    public float CameraSpeed = 10.0f;
    private InputAction cameraAction;
    public enum CameraMode
    {
        Pilot, // 0
        Chase, // 1
        FPV, // 2
        Gimbal //3
    }
    public int count = 0;
   

    
    void Awake()
    {
        cameraAction = InputSystem.actions.FindAction("Drone/Camera", true);
    }

    public CameraMode CurrentMode = CameraMode.Pilot;
    public void Update()
    {

        if (cameraAction.WasPressedThisFrame())
        {
            count = (count + 1) % 4;

            CurrentMode = (CameraMode)count;
        }

    }


    void LateUpdate()
    {

        switch (CurrentMode)
        {


            case CameraMode.Pilot:
                {


                    CurrentMode = CameraMode.Pilot;
                    transform.position = person.transform.position;
                    transform.LookAt(drone.transform);
                    break;
                }
            case CameraMode.Chase:
                {
                    CurrentMode = CameraMode.Chase;
                    Vector3 forward = drone.transform.forward;

                    forward.y = 0f;
                    forward = forward.normalized;


                    transform.position = drone.transform.position + drone.transform.up * 3f - drone.transform.forward * 5f;

                    Vector3 lookForward = drone.transform.position + forward * 4f;
                    transform.LookAt(lookForward);

                    break;

                }


            case CameraMode.FPV:
                {
                    CurrentMode = CameraMode.FPV;
                    Vector3 forward = drone.transform.forward;

                    forward.y = 0f;
                    forward = forward.normalized;

                    transform.position = drone.transform.position + forward * 1f;

                    //transform.rotation = Quaternion.Euler(
                    //    drone.transform.eulerAngles.x,
                    //    drone.transform.eulerAngles.y,
                    //    drone.transform.eulerAngles.z);
                    
                    transform.rotation = drone.transform.rotation;
                    break;

                }

            case CameraMode.Gimbal:
                {
                    CurrentMode = CameraMode.Gimbal;
                    
                    Vector3 forward = drone.transform.forward;
                    forward.y = 0f;
                    forward.Normalize();

                   
                    transform.position = drone.transform.position + forward * 1f;

                    
                    Quaternion gimbalRotation = Quaternion.Euler(-droneInput.gimbalStick.y , droneInput.gimbalStick.x, 0f);

                    Vector3 droneEuler = drone.transform.eulerAngles;

                    Quaternion flatDroneRotation = Quaternion.Euler(0f, droneEuler.y, 0f);

                    transform.rotation = flatDroneRotation * gimbalRotation;

                    //transform.rotation = drone.transform.rotation * gimbalRotation;
                    //Debug.Log($"rotation = {transform.rotation}");

                    break;
                }


        }
    }
}