using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_AdvancePatrolPoint.asset",
    menuName = "FSM/Camera/Actions/Advance Patrol Point"
)]
public class ActionAdvancePatrolPoint : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null)
        {
            bool patrolFinished = camera.currentTransitionTime >= camera.movingDuration;

            if (camera.isPatrolMovement && patrolFinished)
            {
                camera.nextPatrolPoint = camera.nextPatrolPoint == camera.pointA
                    ? camera.pointB
                    : camera.pointA;
            }
        }
    }
}