using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FSMTransition
{
    public FSMDecision decision;
    public FSMState trueState;
    public FSMState falseState;




    public FSMState CheckTransition(FSMController controller)
    {
        return decision.Decide(controller) ? trueState : falseState;
    }
}