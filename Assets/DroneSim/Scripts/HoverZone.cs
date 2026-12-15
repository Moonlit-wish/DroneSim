using System;
using System.Collections;
using UnityEngine;

public class HoverZone : MonoBehaviour
{
    [SerializeField] float requiredSceonds = 10f;

    public event Action Entered;
    public event Action Completed;

    public float Remaining { get; private set; }

    Coroutine counting;

    void Awake()
    {
        Remaining = requiredSceonds;
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"HoverZone OnTriggerEnter");

        if (!other.CompareTag("Player") || counting != null) return;
        Entered?.Invoke();
        counting = StartCoroutine(Count());
        Debug.Log($"{Remaining} {Count()}");
    }
    void OnTriggerExit(Collider other)
    {
        Debug.Log($"HoverZone OnTriggerExit");
        if (!other.CompareTag("Player") || counting == null) return;
        StopCoroutine(counting);
        counting = null;
        Remaining = requiredSceonds;
    }

    IEnumerator Count()
    {
        while (Remaining > 0f)
        {            
            yield return null;
            Remaining -= Time.deltaTime;
            Debug.Log($"{Remaining:F2}초");
        }

        Completed?.Invoke();
    }
    

   
}
