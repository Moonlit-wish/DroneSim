using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] MissionManager mission;
    [SerializeField] AudioSource source;
    InputAction pauseAction;
    
    void Awake()
    {
        pauseAction = InputSystem.actions.FindAction("Drone/Pause", true);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (pausePanel == null || mission.IsFinished) return;
        if (pauseAction.WasPressedThisFrame()) TogglePause();

    }

    public void TogglePause()
    {
        bool pause = !pausePanel.activeSelf;

        Time.timeScale = pause ? 0f : 1f;
        pausePanel.SetActive(pause);

        if (source != null)
        {
            source.mute = pause;
        }
    }

    public void LoadFlight()
    {
        
        Load("Flight");
    }
    public void LoadMenu(){
        
            Load("Menu");
        }
    public void Quit()
    {
        
        Application.Quit();
    }

    static void Load(string sceneName)
    {
        Time.timeScale = 1f; // 일시정지 상태로 다음 씬이 시작되지 않게 되돌린다.
        SceneManager.LoadScene(sceneName);
    }
}
