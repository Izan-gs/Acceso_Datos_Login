using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionDebug.asset", menuName = "FSM/ActionDebug")]
public class ActionDebug : FSMAction
{
    public string messageToDebug;




    public override void Act(FSMController controller)
    {
        Debug.Log(messageToDebug);
    }
}
