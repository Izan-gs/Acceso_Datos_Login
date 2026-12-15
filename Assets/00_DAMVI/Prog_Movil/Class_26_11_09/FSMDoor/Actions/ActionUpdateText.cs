using UnityEngine;

[CreateAssetMenu(fileName = "Act_UpdateText.asset", menuName = "FSM/Door/Actions/Update Text")]
public class ActionUpdateText : FSMAction
{
    public string message;

    public override void Act(FSMController controller)
    {
        FSMDoorController door = controller.GetComponent<FSMDoorController>();
        if (door != null && door.TextState != null)
        {
            door.TextState.text = message;
        }
    }
}
