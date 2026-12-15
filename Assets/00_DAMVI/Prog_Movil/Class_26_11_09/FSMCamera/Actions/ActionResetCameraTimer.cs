using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_ResetCameraTimer.asset",
    menuName = "FSM/Camera/Actions/Reset Camera Timer"
)]
public class ActionResetCameraTimer : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null)
        {
            camera.currentTransitionTime = 0f;

            if (camera.cameraTransform != null)
            {
                camera.startRotation = camera.cameraTransform.rotation;
            }
        }
    }
}
