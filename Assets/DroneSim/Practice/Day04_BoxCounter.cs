using UnityEngine;

public class Day04_BoxCounter : MonoBehaviour
{

    [SerializeField] Day04_BoxSpawner spawner;

    void OnEnable() => spawner.CountChanged += Show;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnDisable() => spawner.CountChanged -= Show;

    void Show(int count) => Debug.Log($"»óÀÚ {count}°³");
}