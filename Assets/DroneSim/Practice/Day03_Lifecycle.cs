using UnityEngine;

public class Day03_Lifecycle : MonoBehaviour
{
    [SerializeField] string label = "¿¬½À";
    [SerializeField] float movePerSecond = 1f;
    void Awake() => Debug.Log($"{label}: Awake");
    void OnEnable() => Debug.Log($"{label}: OnEnable");
    void Start() => Debug.Log($"{label}: Start");
    void OnDisable() => Debug.Log($"{label}: OnDisable");
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * (movePerSecond * Time.deltaTime);
    }
}
