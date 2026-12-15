using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "State.asset", menuName = "FSM/State")]
public class FSMState : ScriptableObject
{
    public FSMAction[] enterActions;
    public FSMAction[] actions;
    public FSMAction[] exitActions;
    public FSMTransition[] transitions;
}