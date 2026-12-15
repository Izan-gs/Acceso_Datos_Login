using UnityEngine;

[CreateAssetMenu(
    fileName = "Act_SetCameraMovementMode.asset",
    menuName = "FSM/Camera/Actions/Set Camera Movement Mode"
)]
public class ActionSetCameraMovementMode : FSMAction
{
    [SerializeField] private bool isPatrolMovement;

    public override void Act(FSMController controller)
    {
        FSMCameraController camera = controller.GetComponent<FSMCameraController>();

        if (camera != null)
        {
            camera.isPatrolMovement = isPatrolMovement;
        }
    }
}