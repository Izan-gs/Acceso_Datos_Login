using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_PrepareCameraMovement.asset",
    menuName = "FSM/Camera/Actions/Prepare Camera Movement"
)]
public class ActionPrepareCameraMovement : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null && camera.cameraTransform != null)
        {
            // Capture the current rotation as the starting point.
            camera.startRotation = camera.cameraTransform.rotation;

            // Select the destination according to the movement type.
            Vector3 targetPosition = camera.isPatrolMovement
                ? camera.nextPatrolPoint.position
                : camera.lastKnownPosition;

            // Calculate the target rotation.
            camera.rotationTarget = camera.GetTargetRotation(targetPosition);

            // Reset the movement timer.
            camera.currentTransitionTime = 0f;
        }
    }
}
