using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class HudView : MonoBehaviour
{
    [SerializeField] MissionManager mission;
    [SerializeField] Transform drone;
    [SerializeField] TMP_Text altitudeText;
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text goalText;
    
    [SerializeField] GameObject resultPanel;
    [SerializeField] TMP_Text resultText;

    float groundHeight;

    void OnEnable()
    {
        mission.StateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        mission.StateChanged -= OnStateChanged;
    }
    void Start()
    {
        resultPanel.SetActive(false);

    }
    void Update()
    {
        altitudeText.text = $"고도 {drone.position.y - groundHeight:F1} m";
        timeText.text = $"남은시간 {mission.TimeLeft:F1} 초";
        goalText.text = GoalMessage();
    }

    void OnStateChanged(MissionState state)
    {
        if(false == mission.IsFinished)
        {
            return;
        }
        resultPanel.SetActive(true);
        if (state == MissionState.Success)
        {
            resultText.text = $"성공! {mission.Elapsed:F1}초\n 최고기록 {mission.BestTime:F1}초";
        }
        else if (state == MissionState.Failed)
        {
            resultText.text = "실패";
        }
    }

    string GoalMessage()
    {
        switch (mission.State)
        {
            case MissionState.Takeoff: 
                return "이륙해서 호버링 지역으로 이동";
            case MissionState.Hover:
                return $" 구역 안에서 유지 {mission.HoverRemaining:F1}초";
            case MissionState.Checkpoints:
                return $"노란 링 통과 {mission.PassedCount} / {mission.Checkpoint} ";
            case MissionState.Landing:
                return "착륙장에서 0.2(m/s²)로 2초간 유지";
            default: return " ";
        }
    }
}
