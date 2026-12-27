using System;
using System.Collections.Generic;
using UnityEngine.Assertions;


public class StateMachine
{

    /// <summary>
    /// The state actively being run
    /// </summary>
    IState currentState;

    /// <summary>
    /// Dictionary of all states handled by the machine sorted by their type
    /// </summary>
    Dictionary<Type, IState> States = new Dictionary<Type, IState>();

    IStateMachineUser Parent;

    /// <summary>
    /// a map of lists containing different transitions based on the type they belong to 
    /// </summary>
    Dictionary<Type, HashSet<StateTransition>> transitions = new Dictionary<Type, HashSet<StateTransition>>();

    /// <summary>
    /// The transitions that are usable from the current state
    /// </summary>
    HashSet<StateTransition> currentTransitions;

    /// <summary>
    /// Transitions without a from state, this is never switched out
    /// </summary>
    HashSet<StateTransition> anyTransitions = new HashSet<StateTransition>();
    /// <summary>
    /// An empty list for use when the current state has no from transitions
    /// </summary>
    static HashSet<StateTransition> noTransitions = new HashSet<StateTransition>();

    /// <summary>
    /// Constructor, creates a full state machine around a series of transitions
    /// </summary>
    /// <param name="parent">The owner of the state machine</param>
    /// <param name="transitionList">The list of transitions to make up the state machine</param>
    public StateMachine(IStateMachineUser parent, List<StateTransition> transitionList)
    {
        Parent = parent;
        // A dictionary of instantiated TransitionClauses sorted by Type. 
        // Used for having one instance of each transition clause per Parent
        Dictionary<Type, ITransitionClause> transitionClauses = new();
        Dictionary<float, AfterTime> timerClauses = new();

        foreach (StateTransition transition in transitionList)
        {
            transition.Parent = Parent;

            if (!States.ContainsKey(transition.ToType))
            {
                transition.ToState.OnInitialize(Parent);
                States.Add(transition.ToType, transition.ToState);
            }

            //Some transitions will not have a from state, those get added to the anyTransition list
            if (transition.FromState == null)
            {
                anyTransitions.Add(transition);
            }
            else
            {
                if (!States.ContainsKey(transition.FromType))
                {
                    transition.FromState.OnInitialize(Parent);
                    States.Add(transition.FromType, transition.FromState);
                }

                //Ensure the dictionary has the state and then add the transition to its list
                transitions.TryAdd(transition.FromType, new HashSet<StateTransition>());
                transitions[transition.FromType].Add(transition);
            }

            if (!transitionClauses.ContainsKey(transition.PredicateType))
            {

                if (transition.HasTimer) // if it's a timer transition
                {
                    if (!timerClauses.ContainsKey((transition.Predicate as AfterTime).time)) // if one doesn't already exists with the same length
                    {
                        timerClauses.Add((transition.Predicate as AfterTime).time, transition.Predicate as AfterTime);
                        (transition.Predicate as AfterTime).Init();
                    }
                    else // if one already exists with the same length
                    {
                        transition.Predicate = timerClauses[(transition.Predicate as AfterTime).time];
                    }
                }
                else // if its not a timer
                {
                    transitionClauses.Add(transition.PredicateType, transition.Predicate);
                }
            }
            else
            {
                transition.Predicate = transitionClauses[transition.PredicateType];
            }
        }
        //Sets the starting state to the initial state
        States.TryGetValue(Parent.GetInitialState().GetType(), out IState initial);
        Assert.IsNotNull(initial, "Initial State does not exist in given transitions");
        SetState(initial);

    }

    /// <summary>
    /// Checks for possible transitions and then calls Tick() on the current state
    /// </summary>
    public void Tick()
    {
        StateTransition transition = GetTransition();

        if (transition != null)
        {
            SetState(States[transition.ToType]);
        }

        currentState?.Tick();
    }

    public void SetState(IState state)
    {
        if (state == currentState)
        {
            return;
        }

        currentState?.OnExit();
        currentState = state;

        HashSet<StateTransition> oldTransitions = currentTransitions;

        // Get the list of transitions for the current state and add it to the current transition
        transitions.TryGetValue(currentState.GetType(), out currentTransitions);

        if (currentTransitions == null)
        {
            currentTransitions = noTransitions;
        }

        if (oldTransitions != null)
        {
            // get the transitions that are no longer usable, and make sure all their timers are turned off
            oldTransitions?.ExceptWith(currentTransitions);
            foreach (StateTransition transition in oldTransitions)
            {
                transition.TryStopTimer();
            }
        }


        if (currentTransitions.Count != 0)
        {
            // start any timers we can
            foreach (StateTransition transition in currentTransitions)
            {
                transition.TryStartTimer();
            }

            foreach (StateTransition transition in anyTransitions)
            {
                transition.TryStartTimer();
            }
        }

        currentState.OnEnter();

    }

    StateTransition GetTransition()
    {
        //Any transitions will take priority over state to state transitions
        foreach (StateTransition transition in anyTransitions)
        {
            if (transition.Evaluate())
            {
                return transition;
            }
        }

        // If there are no valid anyTransitions then we will get here
        foreach (StateTransition transition in currentTransitions)
        {
            if (transition.Evaluate())
            {
                return transition;
            }
        }

        return null;
    }
}