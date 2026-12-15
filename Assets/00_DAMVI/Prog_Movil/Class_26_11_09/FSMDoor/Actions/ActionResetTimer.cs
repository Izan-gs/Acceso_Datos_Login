using UnityEngine;

[CreateAssetMenu(fileName = "Act_ResetTimer.asset", menuName = "FSM/Door/Actions/Reset Timer")]
public class ActionResetTimer : FSMAction
{
    public override void Act(FSMController controller)
    {
        FSMDoorController door = controller.GetComponent<FSMDoorController>();
        if (door == null) return;

        door.currentTransitionTime = 0f;

        // ¡La magia está aquí! Guardamos la posición exacta del frame de interrupción
        if (door.DoorMesh != null)
        {
            door.movementStartLocalPosition = door.DoorMesh.transform.localPosition;
        }
    }
}
