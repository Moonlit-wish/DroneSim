using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(DroneInput))] 
public class Day07_ClimbOnly : MonoBehaviour
{

    //public event Action Crashed;
    
    //Rigidbody rb;
    //DroneInput input;
    //Vector3 startPosition;
    //Quaternion startRotaion;


    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //[SerializeField] float maxClimbSpeed = 3f;
    //[SerializeField] float climbGain = 4f;
    

    //public float turnSpeed = 5f;
    
    
    
    //void Awake()
    //{
    //    rb = GetComponent<Rigidbody>();
    //    input = GetComponent<DroneInput>();
    //    startPosition = transform.position;
    //    startRotaion = transform.rotation;

    //}
    
    //void FixedUpdate()
    //{


    //    //float targetSpeed = input.Throttle * maxClimbSpeed;
    //    //float speedError = targetSpeed - rb.linearVelocity.y;
    //    //float accleration = -Physics.gravity.y + speedError * climbGain;
    //    //rb.AddForce(Vector3.up * accleration, ForceMode.Acceleration);

    //    ApplyLift();
    //    rb.angularVelocity = TiltRate() + YawRate();
        
        

    //}
    //void ApplyLift()
    //{
    //    float targetSpeed = input.Throttle * config.maxClimbSpeed;
    //    float speedError = targetSpeed - rb.linearVelocity.y;

    //    float wanted = -Physics.gravity.y + speedError * config.climbGain;

    //    Vector3 up = rb.rotation * Vector3.up;
    //    float lift = Mathf.Clamp(wanted / Mathf.Max(up.y, 0.5f), 0f, config.maxLift);

    //    rb.AddForce(up * lift, ForceMode.Acceleration);
    //}


    //Vector3 YawRate()
    //{
    //    return Vector3.up * (input.Yaw * config.maxYawSpeed * Mathf.Deg2Rad);
    //}

    //Vector3 TiltRate()
    //{
    //    Quaternion heading = Quaternion.Euler(0f, rb.rotatoin.eulerAngles.y, 0f);
    //    Quaternion tilt = Quaternion.Euler(
    //        input.Pitch * config.maxTiltAngle, 0f, -input, Roll * config.maxTiltAngle);
    //    Vector3 currentUp = rb.rotation * Vector3.up;
    //    Vector3 targetUp = heading * tilt * Vector3.up;

    //    Quaternion difference = Quaternion.FromToRotation(currentUp, targetUp);
    //    difference.ToAngleAxis(out float angle, out Vector3 axis);
    //    return axis * (angle * Mathf.Deg2Rad * config.tiltGain);
    //}

    //void OnCollisioEnter(Collision collision)
    //{
    //    if (collision.relativeVelocity.magnitude > config.crashSpeed)
    //        Crashed?.Invoke();
    //}

    //void ResetToStart()
    //{
    //    rb.position = startPosition + Vector3.up * 1.5f;

    //    rb.rotation = startRotaion;
    //    rb.linearVelocity = Vector3.zero;
    //    rb.angularVelocity = Vector3.zero;
    //}
    //// Update is called once per frame
    //void Update()
    //{
    //    if (input.ResetPressed) ResetToStart();
    //}
}
