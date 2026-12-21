using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] MissionManager mission;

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
        bool pause = false == pausePanel.activeSelf;
        pausePanel.SetActive(pause);
        if (pause)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1.0f;
        }
    }

    public void LoadFlight()
    {
        Debug.Log("다시 시작버튼");
        Load("Flight");
    }
    public void LoadMenu(){
        Debug.Log("메뉴로");
            Load("Menu");
        }
    public void Quit()
    {
        Debug.Log("종료 (에디터에서는 종료되지 않는다.)");
        Application.Quit();
    }

    static void Load(string sceneName)
    {
        Time.timeScale = 1f; // 일시정지 상태로 다음 씬이 시작되지 않게 되돌린다.
        SceneManager.LoadScene(sceneName);
    }
}
