using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[CreateAssetMenu(fileName = "Action.asset", menuName = "FSM/FSMAction")]
public abstract class FSMAction : ScriptableObject
{
    public abstract void Act(FSMController controller);
}
