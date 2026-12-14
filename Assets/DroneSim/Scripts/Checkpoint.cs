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
        Debug.Log("트리거 감지: " + other.name);
        if (other.CompareTag("Player"))
        {
            Passed?.Invoke(this);
        }
        SetColor(Color.green);
        Debug.Log("색깔변경");
    }
}
