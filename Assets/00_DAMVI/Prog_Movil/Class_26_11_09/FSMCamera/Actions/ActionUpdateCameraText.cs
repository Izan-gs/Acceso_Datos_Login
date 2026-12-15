using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_UpdateText.asset",
    menuName = "FSM/Camera/Actions/Update Camera Text"
)]
public class ActionUpdateCameraText : FSMAction
{
    public string message;

    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null && camera.textState != null)
        {
            camera.textState.text = message;
        }
    }
}
