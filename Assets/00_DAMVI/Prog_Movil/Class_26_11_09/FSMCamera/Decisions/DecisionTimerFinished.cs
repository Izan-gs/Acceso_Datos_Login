using UnityEngine;

[CreateAssetMenu(
    fileName = "Dec_TimerFinished.asset",
    menuName = "FSM/Camera/Decisions/Timer Finished"
)]
public class DecisionTimerFinished : FSMDecision
{
    public enum TimerType
    {
        Idle,
        Moving
    }

    [SerializeField] private TimerType timerType;

    public override bool Decide(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        bool timerFinished = false;

        if (camera != null)
        {
            float duration = 0f;

            if (timerType == TimerType.Idle)
            {
                duration = camera.idleDuration;
            }
            else if (timerType == TimerType.Moving)
            {
                duration = camera.isPatrolMovement
                    ? camera.movingDuration
                    : camera.movingDistractionDuration;
            }

            timerFinished = camera.currentTransitionTime >= duration;
        }

        return timerFinished;
    }
}
