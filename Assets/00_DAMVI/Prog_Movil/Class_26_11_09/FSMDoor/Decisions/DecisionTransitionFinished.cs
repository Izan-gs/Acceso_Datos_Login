using UnityEngine;

[CreateAssetMenu(fileName = "Dec_TransitionFinished.asset", menuName = "FSM/Door/Decisions/Transition Finished")]
public class DecisionTransitionFinished : FSMDecision
{
    public bool checkingOpening;

    public override bool Decide(FSMController controller)
    {
        FSMDoorController door = controller.GetComponent<FSMDoorController>();
        if (door == null) return false;

        float duration = checkingOpening ? door.OpeningDuration : door.ClosingDuration;
        return door.currentTransitionTime >= duration;
    }
}
