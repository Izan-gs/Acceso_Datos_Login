using UnityEngine;

[CreateAssetMenu(
    fileName = "Dec_DistractionLost.asset",
    menuName = "FSM/Camera/Decisions/Distraction Lost"
)]
public class DecisionDistractionLost : FSMDecision
{
    [SerializeField] private DecisionDistractionVisible distractionVisible;

    public override bool Decide(FSMController controller)
    {
        bool isVisible = distractionVisible.Decide(controller);

        return !isVisible;
    }
}
