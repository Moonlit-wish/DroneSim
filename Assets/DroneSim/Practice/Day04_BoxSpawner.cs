using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Day04_BoxSpawner : MonoBehaviour
{
    [SerializeField] GameObject boxPrefab;

    public event Action<int> CountChanged;

    readonly List<GameObject> boxes = new List<GameObject>();
    
    void Update()
    {
        
        if (Keyboard.current == null) 
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Vector3 position = transform.position + Vector3.up * boxes.Count;
            boxes.Add(Instantiate(boxPrefab, position, Quaternion.identity));
            CountChanged?.Invoke(boxes.Count);
        }

        if (Keyboard.current.backspaceKey.wasPressedThisFrame)
        {
            int leastbox = boxes.Count - 1;

            if (leastbox < 0)
                return;

            Destroy(boxes[leastbox]);
            boxes.RemoveAt(leastbox);
            CountChanged?.Invoke(boxes.Count);
        }
    }
}
