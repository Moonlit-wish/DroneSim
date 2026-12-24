using UnityEngine;

[RequireComponent(typeof(AudioSource))]

public class DroneAudio : MonoBehaviour
{
    [SerializeField] DroneController drone;
    [SerializeField] DroneInput input;
    [SerializeField] float minPitch = 0.8f;
    [SerializeField] float maxPitch = 1.4f;
    [SerializeField] GameObject pause;
    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        float amount = (input.Throttle + 1f) / 2f;
        source.pitch = Mathf.Lerp(minPitch, maxPitch, amount);
        if (pause.activeSelf == true)
        {
            source.mute = true;
        }
        else
            source.mute = false;
    }
    

}
