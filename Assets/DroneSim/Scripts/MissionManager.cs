using System;
using UnityEngine;
using UnityEngine.XR;

public enum MissionState { Takeoff, Hover, Checkpoints, Landing, Success, Failed}
public class MissionManager : MonoBehaviour
{
    const string BestTimeKey = "BestTime";

    [SerializeField] DroneController drone;
    [SerializeField] HoverZone hoverZone;
    [SerializeField] Checkpoint[] checkpoints;
    [SerializeField] LandingPad landingPad;
    [SerializeField] float timeLimit = 180f;
    
    [SerializeField] AudioSource failed;
    [SerializeField] AudioSource shutdown;

    public event Action<MissionState> StateChanged;

    public MissionState State { get; private set; }
    public float Elapsed { get; private set; }
   
    public int PassedCount { get; private set; }

    public int Checkpoint;
    
    public float HoverRemaining => hoverZone.Remaining;
    public float TimeLeft => Mathf.Max(0f, timeLimit - Elapsed);
    public bool IsFinished => State == MissionState.Success || State == MissionState.Failed;
    public float BestTime => PlayerPrefs.GetFloat(BestTimeKey, 0f);
    
    void Awake()
    {
        failed = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
        drone.Crashed += OnCrashed;
        hoverZone.Entered += OnHoverEntered;
        hoverZone.Completed += OnHoverCompleted;
        landingPad.Landed += OnLanded;
        foreach (Checkpoint checkpoint in checkpoints) checkpoint.Passed += OnCheckpointPassed;
    }

     void OnDisable()
    {
        drone.Crashed -= OnCrashed;
        hoverZone.Entered -= OnHoverEntered;
        hoverZone.Completed -= OnHoverCompleted;
        landingPad.Landed -= OnLanded;
        foreach (Checkpoint checkpoint in checkpoints) checkpoint.Passed -= OnCheckpointPassed;
    }


    void Start()
    {
        Checkpoint = checkpoints.Length;
        foreach (Checkpoint checkpoint in checkpoints) { checkpoint.SetColor(Color.gray); }
    }

    void Update()
    {
        
        
        if (IsFinished) return;
        
        Elapsed += Time.deltaTime;
       
        if (Elapsed >= timeLimit) 
        { 
            Finish(MissionState.Failed); 
        
        }
    }

    void OnHoverEntered()
    {
        if (State == MissionState.Takeoff) ChangeState(MissionState.Hover);
    }
    
    void OnHoverCompleted()
    {
        if (State != MissionState.Hover) return;
        hoverZone.gameObject.SetActive(false);
        checkpoints[0].SetColor(Color.yellow);
        ChangeState(MissionState.Checkpoints);
    }

    void OnCheckpointPassed(Checkpoint passed)
    {

        if(State != MissionState.Checkpoints) return;
        if (passed != checkpoints[PassedCount]) return;

        passed.SetColor(Color.green);
        PassedCount++;
        
        if (PassedCount < checkpoints.Length)
            checkpoints[PassedCount].SetColor(Color.yellow);
        else ChangeState(MissionState.Landing);
    }

    void OnLanded()
    {
        if (State == MissionState.Landing)
        {
            shutdown.Play();
            Finish(MissionState.Success);
            
        }
    }

    void OnCrashed()
    {

        if (!IsFinished)
        {
            failed.Play();
            Finish(MissionState.Failed);
        }

        
    }
    void Finish(MissionState result)
    {
        drone.enabled = false;
        
        
        if(result == MissionState.Success && (BestTime == 0f || Elapsed < BestTime))
        {
            PlayerPrefs.SetFloat(BestTimeKey, Elapsed);
            PlayerPrefs.Save();
        }
        ChangeState(result);
    }
    void ChangeState(MissionState next)
    {
        State = next;
        StateChanged?.Invoke(next);
    }
}
