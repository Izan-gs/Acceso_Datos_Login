using UnityEngine;

[CreateAssetMenu(fileName = "Act_MoveDoor.asset", menuName = "FSM/Door/Actions/Move Door")]
public class ActionMoveDoor : FSMAction
{
    public bool moveToOpenPosition;

    public override void Act(FSMController controller)
    {
        FSMDoorController door = controller.GetComponent<FSMDoorController>();
        if (door == null || door.DoorMesh == null) return;

        // Acumulamos el tiempo transcurrido en el frame
        door.currentTransitionTime += Time.deltaTime;

        float duration = moveToOpenPosition ? door.OpeningDuration : door.ClosingDuration;
        float progress = Mathf.Clamp01(door.currentTransitionTime / duration);

        // El destino final sigue siendo absoluto (abierto o cerrado)
        Vector3 target = moveToOpenPosition ? door.openLocalPosition : door.closedLocalPosition;

        // Pero el inicio es DINÁMICO (desde donde se quedó la puerta)
        door.DoorMesh.transform.localPosition = Vector3.Lerp(door.movementStartLocalPosition, target, progress);
    }
}
