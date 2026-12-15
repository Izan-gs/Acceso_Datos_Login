using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_ChaseDistraction.asset",
    menuName = "FSM/Camera/Actions/Chase Distraction"
)]
public class ActionChaseDistraction : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null && camera.cameraTransform != null && camera.distractionPoint != null)
        {
            // Calculate the rotation towards the distraction.
            Quaternion targetRotation = camera.GetTargetRotation(camera.distractionPoint.position);

            // Rotate progressively towards the target.
            camera.cameraTransform.rotation = Quaternion.RotateTowards(
                camera.cameraTransform.rotation,
                targetRotation,
                camera.chaseSpeed * Time.deltaTime
            );

            // Store the last known position.
            camera.lastKnownPosition = camera.distractionPoint.position;
        }
    }
}
