using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_UpdateCameraTimer.asset",
    menuName = "FSM/Camera/Actions/Update Camera Timer"
)]
public class ActionUpdateCameraTimer : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null)
        {
            camera.currentTransitionTime += Time.deltaTime;
        }
    }
}
