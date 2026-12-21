using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] Renderer[] frames;
    public event Action<Checkpoint> Passed;

    public void SetColor(Color color)
    {
        foreach(Renderer frame in frames) frame.material.color = color;
    }

    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            Passed?.Invoke(this);
        }
        
    }
}
