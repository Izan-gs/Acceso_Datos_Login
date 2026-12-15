using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_MoveCamera.asset",
    menuName = "FSM/Camera/Actions/Move Camera"
)]
public class ActionMoveCamera : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null && camera.cameraTransform != null)
        {
            // Select the duration according to the movement type.
            float duration = camera.isPatrolMovement
                ? camera.movingDuration
                : camera.movingDistractionDuration;

            // Calculate movement progress.
            float progress = Mathf.Clamp01(camera.currentTransitionTime / duration);

            // Interpolate between the starting and target rotations.
            camera.cameraTransform.rotation = Quaternion.Slerp(
                camera.startRotation,
                camera.rotationTarget,
                progress
            );
        }
    }
}
