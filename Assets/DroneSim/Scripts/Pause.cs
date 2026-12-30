using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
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
        bool pause = !pausePanel.activeSelf;
        pausePanel.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
    }

}
