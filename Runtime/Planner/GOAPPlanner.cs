using System;
using System.Collections.Generic;
using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// A* based forward search GOAP planner.
    /// Finds optimal action sequence to achieve a goal.
    /// </summary>
    public class GOAPPlanner : MonoBehaviour
    {
        [Header("Planner Settings")]
        [Tooltip("Maximum number of nodes to explore during planning. Prevents infinite search.")]
        [SerializeField] private int maxNodesToExplore = 10000;

        [Tooltip("Heuristic weight. Higher = more greedy, lower = more thorough.")]
        [SerializeField] private float heuristicWeight = 1f;

        /// <summary>
        /// Creates a plan for the agent to achieve the goal.
        /// Returns null if no plan is found.
        /// </summary>
        public List<GOAPAction> Plan(AgentStateManager agentState, GOAPGoal goal, List<GOAPAction> availableActions)
        {
            if (goal == null || availableActions == null) return null;

            // Check if goal is already met
            if (CheckGoalMet(agentState, goal))
            {
                return new List<GOAPAction>(); // Empty plan - goal already achieved
            }

            var openList = new List<GOAPNode>();
            var closedSet = new HashSet<string>();

            var initialState = new Dictionary<string, object>();
            foreach (var state in agentState.GetAllStates())
            {
                if (state != null)
                {
                    initialState[state.StateName] = state.Value;
                }
            }

            var gms = GlobalStateManager.Instance;
            if (gms != null)
            {
                foreach (var state in gms.GetAllStates())
                {
                    if (state != null && !initialState.ContainsKey(state.StateName))
                    {
                        initialState[state.StateName] = state.Value;
                    }
                }
            }

            var startNode = new GOAPNode(null, null, 0f, initialState);
            openList.Add(startNode);

            int nodesExplored = 0;

            while (openList.Count > 0 && nodesExplored < maxNodesToExplore)
            {
                openList.Sort((a, b) => a.fCost.CompareTo(b.fCost));
                var currentNode = openList[0];
                openList.RemoveAt(0);

                nodesExplored++;

                if (nodesExplored >= maxNodesToExplore)
                {
                    Debug.LogWarning("[GOAPPlanner] Max nodes to explore reached. No plan found.");
                    return null;
                }

                var stateKey = GetStateKey(currentNode.currentState);

                if (closedSet.Contains(stateKey)) continue;
                closedSet.Add(stateKey);

                if (CheckGoalMetWithState(currentNode.currentState, goal))
                {
                    return ReconstructPath(currentNode);
                }

                foreach (var action in availableActions)
                {
                    if (action == null) continue;

                    if (CanActionApply(currentNode.currentState, action))
                    {
                        var newState = new Dictionary<string, object>(currentNode.currentState);
                        foreach (var effect in action.Effects)
                        {
                            if (effect != null)
                            {
                                newState[effect.ResolvedStateName] = effect.NewValue;
                            }
                        }

                        var newCost = currentNode.gCost + action.ActionWeight;
                        var heuristic = Heuristic(newState, goal) * heuristicWeight;
                        var parentNode = currentNode;

                        var newNode = new GOAPNode(parentNode, action, newCost, newState, heuristic);

                        var existingNode = FindInList(openList, newState);
                        if (existingNode != null && existingNode.gCost <= newCost)
                        {
                            continue;
                        }

                        openList.Add(newNode);
                    }
                }
            }

            Debug.LogWarning($"[GOAPPlanner] No plan found after exploring {nodesExplored} nodes.");
            return null;
        }

        /// <summary>
        /// Checks if the goal is met by the current agent state.
        /// </summary>
        public bool CheckGoalMet(AgentStateManager agentState, GOAPGoal goal)
        {
            if (goal == null || agentState == null) return false;
            return goal.IsMet(agentState);
        }

        /// <summary>
        /// Checks if the goal is met by a simulated state dictionary.
        /// </summary>
        private bool CheckGoalMetWithState(Dictionary<string, object> state, GOAPGoal goal)
        {
            if (goal == null || state == null) return false;

            var targetName = goal.ResolvedTargetStateName;
            if (!state.ContainsKey(targetName)) return false;

            var actualValue = state[targetName];
            return StateRequirement.CompareValues(actualValue, goal.ExpectedValue, goal.Comparison);
        }

        /// <summary>
        /// Checks if an action can approximately apply to a simulated state.
        /// </summary>
        private bool CanActionApply(Dictionary<string, object> state, GOAPAction action)
        {
            if (action == null || action.Preconditions == null) return true;

            foreach (var requirement in action.Preconditions)
            {
                if (requirement == null) continue;

                var stateName = requirement.ResolvedStateName;
                if (!state.ContainsKey(stateName)) return false;

                var actualValue = state[stateName];
                if (!StateRequirement.CompareValues(actualValue, requirement.ExpectedValue, requirement.ComparisonType))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Calculates heuristic cost from current state to goal.
        /// Counts mismatched states as the heuristic.
        /// </summary>
        private float Heuristic(Dictionary<string, object> state, GOAPGoal goal)
        {
            if (goal == null || state == null) return 0f;

            var targetName = goal.TargetStateName;
            if (!state.ContainsKey(targetName)) return 1f; // Assume not met if state not found

            var actualValue = state[targetName];
            var expectedValue = goal.ExpectedValue;

            if (StateRequirement.CompareValues(actualValue, expectedValue, goal.Comparison))
            {
                return 0f; // Goal met
            }

            // Calculate numeric distance for numeric types
            if (actualValue is IComparable && expectedValue is IComparable)
            {
                try
                {
                    var diff = Mathf.Abs(Convert.ToSingle(actualValue) - Convert.ToSingle(expectedValue));
                    return Mathf.Clamp01(diff / 100f);
                }
                catch
                {
                    return 1f;
                }
            }

            return 1f; // Binary: either met or not
        }

        /// <summary>
        /// Finds a similar state in the open list.
        /// </summary>
        private GOAPNode FindInList(List<GOAPNode> list, Dictionary<string, object> state)
        {
            foreach (var node in list)
            {
                if (StatesMatch(node.currentState, state))
                {
                    return node;
                }
            }
            return null;
        }

        /// <summary>
        /// Checks if two state dictionaries are equivalent.
        /// </summary>
        private bool StatesMatch(Dictionary<string, object> a, Dictionary<string, object> b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            if (a.Count != b.Count) return false;

            foreach (var key in a.Keys)
            {
                if (!b.ContainsKey(key)) return false;
                if (!Equals(a[key], b[key])) return false;
            }
            return true;
        }

        /// <summary>
        /// Gets a unique key for a state dictionary.
        /// </summary>
        private string GetStateKey(Dictionary<string, object> state)
        {
            var key = "";
            foreach (var kvp in state)
            {
                key += $"{kvp.Key}={kvp.Value},";
            }
            return key;
        }

        /// <summary>
        /// Reconstructs the action path from the goal node.
        /// </summary>
        private List<GOAPAction> ReconstructPath(GOAPNode node)
        {
            var path = new List<GOAPAction>();
            while (node != null)
            {
                if (node.actionTaken != null)
                {
                    path.Add(node.actionTaken);
                }
                node = node.parent;
            }
            path.Reverse();
            return path;
        }

        /// <summary>
        /// For debugging - prints planner settings.
        /// </summary>
        public void PrintSettings()
        {
            Debug.Log($"[GOAPPlanner] Max nodes: {maxNodesToExplore}, Heuristic weight: {heuristicWeight}");
        }
    }

    /// <summary>
    /// A* node for the planning search tree.
    /// </summary>
    public class GOAPNode
    {
        public Dictionary<string, object> currentState;
        public GOAPAction actionTaken;
        public GOAPNode parent;
        public float gCost;
        public float hCost;
        public float fCost;

        public GOAPNode(GOAPNode parent, GOAPAction actionTaken, float gCost, Dictionary<string, object> currentState)
        {
            this.parent = parent;
            this.actionTaken = actionTaken;
            this.gCost = gCost;
            this.currentState = currentState;
            this.hCost = 0f;
            this.fCost = gCost;
        }

        public GOAPNode(GOAPNode parent, GOAPAction actionTaken, float gCost, Dictionary<string, object> currentState, float hCost)
        {
            this.parent = parent;
            this.actionTaken = actionTaken;
            this.gCost = gCost;
            this.currentState = currentState;
            this.hCost = hCost;
            this.fCost = gCost + hCost;
        }
    }
}
