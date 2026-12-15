using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Esta clase se encargará de gestionar Estado actual, 
/// Las acciones a realizar del estado actual, y a evaluar 
/// las decisiones que provocarán transiciones entre estados
/// </summary>
public class FSMController : MonoBehaviour
{
    [SerializeField] FSMState firstState;
    FSMState currentState;




    private void Start() {
        ChangeState(firstState);
    }

    private void Update() {
        UpdateStateActions();
        EvaluateStateTransitions();
    }




    void UpdateStateActions()
    {
        foreach (FSMAction action in currentState.actions)
        {
            action.Act(this);
        }
    }

    void EvaluateStateTransitions()
    {
        FSMState newState = null;

        // El bucle avanzará limpiamente por el array y se detendrá solo cuando 'newState' deje de ser null.
        for (int i = 0; i < currentState.transitions.Length && newState == null; i++)
        {
            // 1. Si la decisión es verdadera, asignamos el estado obligatorio
            if (currentState.transitions[i].decision.Decide(this))
            {
                newState = currentState.transitions[i].trueState;
            }
            // 2. Si es falsa, SOLO asignamos estado si configuraste un 'falseState' en el inspector
            else if (currentState.transitions[i].falseState != null)
            {
                newState = currentState.transitions[i].falseState;
            }

            // 3. Si la decisión es falsa y 'falseState' es null, no pasa nada:
            // newState sigue siendo null y el bucle avanza a la siguiente transición [i+1].
        }

        // Si encontramos una transición válida (ya sea por True o por un False configurado)
        if (newState != null)
        {
            ChangeState(newState);
        }
    }





    void ChangeState(FSMState newState)
    {
        if (currentState != null) ExitState(currentState);
        EnterState(newState);
        currentState = newState;
    }

    void ExitState(FSMState stateToExit)
    {
        foreach (FSMAction action in stateToExit.exitActions)
        {
            action.Act(this);
        }
    }

    void EnterState(FSMState stateToEnter)
    {
        foreach (FSMAction action in stateToEnter.enterActions)
        {
            action.Act(this);
        }
    }

}
