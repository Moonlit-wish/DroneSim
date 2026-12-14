using UnityEngine;
[CreateAssetMenu(fileName = " DroneConfig", menuName = "DroneSim/Drone Config")]
public class DroneConfig : ScriptableObject
{
    [Header("상승 & 하강")]
    [Min(0f)] public float maxClimbSpeed = 3f;
    [Min(0f)] public float climbGain = 4f;
    [Min(0f)] public float maxLift = 20f;

    [Header("기울기 & 회전")]
    [Range(0f, 45f)] public float maxTiltAngle = 20f;
    [Min(0f)] public float tiltGain = 6f;
    [Min(0f)] public float maxYawSpeed = 90f;

    [Header("충돌")]
    [Min(0f)] public float crashSpeed = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 

}
