using UnityEngine;

[CreateAssetMenu(fileName = "Dec_ButtonTriggered.asset", menuName = "FSM/Door/Decisions/Button Triggered")]
public class DecisionButtonTriggered : FSMDecision
{
    public bool checkOpenButton;

    public override bool Decide(FSMController controller)
    {
        FSMDoorController door = controller.GetComponent<FSMDoorController>();
        if (door == null) return false;

        if (checkOpenButton && door.wantsToOpen)
        {
            door.wantsToOpen = false; // Consumimos el evento
            return true;
        }
        if (!checkOpenButton && door.wantsToClose)
        {
            door.wantsToClose = false; // Consumimos el evento
            return true;
        }

        return false;
    }
}
