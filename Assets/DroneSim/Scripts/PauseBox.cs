using TMPro;
using System;
using UnityEngine;
public class PauseBox : MonoBehaviour
{
    [SerializeField] TMP_Text pause;
    [SerializeField] GameObject pausepanel;
    void Start()
    {
        pausepanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Time.timeScale = 0;
        }
        
    }

    void Update()
    {

        if (Time.timeScale == 0)
        {
            pause.text = "일시 정지";
            pausepanel.SetActive(true);

        }
    }
}
