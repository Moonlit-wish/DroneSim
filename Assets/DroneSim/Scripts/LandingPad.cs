using System;
using UnityEngine;

public class LandingPad : MonoBehaviour
{
    [SerializeField] float requiredSeconds = 2f;
    [SerializeField] float maxSpeed = 0.2f;
    //[SerializeField] ParticleSystem dust;

    public event Action Landed;

    Rigidbody drone;
    float stillSeconds;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        drone = other.attachedRigidbody;
        //if (dust != null) dust.Play();
    }
    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        drone = null;
        stillSeconds = 0f;
    }
    
    
    void Start()
    {
        Landed += () => Debug.Log("착륙 성공");
    }
    void Update()
    {
        if (drone == null) return;

        bool still = drone.linearVelocity.magnitude < maxSpeed;
        stillSeconds = still ? stillSeconds + Time.deltaTime : 0f;

        if(stillSeconds > requiredSeconds)
        {
            stillSeconds = 0f;
            Landed?.Invoke();

        }
    }



}
