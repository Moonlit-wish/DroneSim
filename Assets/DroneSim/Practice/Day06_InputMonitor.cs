using UnityEngine;

public class Day06_InputMonitor : MonoBehaviour
{
    [SerializeField] DroneInput input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    
    
    void OnGUI()
    {
           GUI.Label(new Rect(100, 60, 80, 30), $"Throttle{input.Throttle:F2}");
           GUI.Label(new Rect(100, 90, 80, 30), $"Yaw{input.Yaw:F2}");
           GUI.Label(new Rect(100, 120, 80, 30), $"Pitch{input.Pitch:F2}");
           GUI.Label(new Rect(100, 150, 80, 30), $"Roll{input.Roll:F2}");
          
          
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
