using UnityEngine;

public class Day04_BoxCounter : MonoBehaviour
{

    [SerializeField] Day04_BoxSpawner spawner;

    void OnEnable() => spawner.CountChanged += Show;
    void OnDisable() => spawner.CountChanged -= Show;

    void Show(int count) => Debug.Log($"»óÀÚ {count}°³");
}