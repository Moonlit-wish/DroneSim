using UnityEngine;

public class test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] DroneController drone;

    void OnEnable() => drone.Crashed += OnCrashed;
    void OnDisable() => drone.Crashed -= OnCrashed;

    void OnCrashed() => Debug.Log("드론 충돌");
}
