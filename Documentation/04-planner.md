# The Planner

## Overview

The planner is the **brain** of the GOAP system. It takes the current world state, the agent's goal, and all available actions, then computes the optimal sequence of actions to achieve the goal.

This library implements an **A\* (A-Star) based forward search planner** — the same algorithm used in pathfinding, but adapted for action planning.

## A* Planning Algorithm

### The Core Idea

A* search explores possible future states to find the cheapest path to a goal:

```
Current State:
  Health = 80, EnemyVisible = true, Distance = 10, HasAmmo = true

Goal:
  EnemyHealth = 0

Available Actions:
  Shoot (weight 2), Melee (weight 1), Grenade (weight 5)

Planner searches:
  State ──Shoot──► State ──Shoot──► ... ──Goal Met!──► Plan found
```

### Search Process

```
Step 1: Initialize
  openList = [InitialState]
  closedSet = {}

Step 2: Find lowest fCost node
  currentNode = node with lowest (gCost + hCost)

Step 3: Check if goal met
  Yes → Reconstruct path → Return plan
  No  → Continue to step 4

Step 4: Generate successors
  For each available action:
    If preconditions met:
      Apply effects → New state
      Calculate costs → Add to openList

Step 5: Mark current as explored
  Add to closedSet
  Repeat from step 2
```

### Cost Calculation

Each node in the search tree has three costs:

| Cost | Formula | Purpose |
|------|---------|---------|
| **gCost** | Sum of action weights | Actual cost from start |
| **hCost** | Heuristic estimate | Estimated cost to goal |
| **fCost** | gCost + hCost | Total estimated cost |

```
Node: "After Shooting"
  gCost = 2 (cost of Shoot action)
  hCost = 0.5 (estimated remaining cost to defeat enemy)
  fCost = 2.5 (total)
```

## Heuristics

A heuristic estimates how close a state is to the goal. Good heuristics make planning faster.

### Built-in Heuristic

This implementation uses a **numeric distance heuristic**:

```csharp
// For numeric states:
hCost = |actualValue - expectedValue| / 100f

// Example:
// Goal: Health = 100
// Current: Health = 50
// hCost = |50 - 100| / 100 = 0.5
```

For non-numeric states, it falls back to a **binary heuristic**:

```
Goal met → hCost = 0
Goal not met → hCost = 1
```

### Tuning the Heuristic

The `heuristicWeight` parameter controls how greedy the planner is:

| Weight | Behavior | Use Case |
|--------|----------|----------|
| **Low (0.1-0.5)** | Thorough search, finds optimal plans | Critical decisions |
| **Medium (1.0)** | Balanced | General purpose |
| **High (2.0-5.0)** | Greedy, faster but may miss optimal | Time-sensitive |

## Planner Settings

| Setting | Default | Description |
|---------|---------|-------------|
| `maxNodesToExplore` | 10000 | Maximum nodes before giving up |
| `heuristicWeight` | 1.0 | Heuristic multiplier |

### Adjusting maxNodesToExplore

**Too low:**
```
[GOAPPlanner] No plan found after exploring 100 nodes.
```
Agent can't find complex plans. Increase this value.

**Too high:**
```
Planning took 500ms!
```
Planning is slow. Decrease this value or simplify actions.

## Planning Flow in GOAPAgent

```csharp
private void Update()
{
    if (!isPlanning && !isExecutingAction && activeGoal != null)
    {
        if (!planner.CheckGoalMet(stateManager, activeGoal))
        {
            StartPlanning();
        }
    }
}

public void StartPlanning()
{
    isPlanning = true;
    
    var plan = planner.Plan(stateManager, activeGoal, availableActions);
    
    isPlanning = false;
    
    if (plan != null && plan.Count > 0)
    {
        currentPlan = plan;
        ExecuteNextAction();
    }
    else
    {
        OnPlanFailed?.Invoke(this);
    }
}
```

### Auto-Replanning

The agent automatically replans when:
1. The current goal is not met
2. The agent is not currently planning
3. The agent is not executing an action

This allows the agent to adapt to changing conditions.

## GOAPNode Structure

Each node in the search tree:

```csharp
public class GOAPNode
{
    public Dictionary<string, object> currentState;  // Simulated state
    public GOAPAction actionTaken;                    // Action to reach this node
    public GOAPNode parent;                           // Parent node
    public float gCost;                               // Actual cost from start
    public float hCost;                               // Estimated cost to goal
    public float fCost;                               // gCost + hCost
}
```

## Path Reconstruction

When the goal is found, the planner reconstructs the path:

## Performance Considerations

### Factors Affecting Planning Speed

| Factor | Impact | Mitigation |
|--------|--------|------------|
| Number of actions | Exponential | Limit available actions |
| Number of states | Linear | Keep state count reasonable |
| Heuristic weight | Variable | Tune for your use case |
| maxNodesToExplore | Direct | Set appropriate limit |

### Optimization Tips

1. **Limit available actions** — Only include relevant actions
2. **Use simple states** — Fewer states = faster comparison
3. **Tune heuristic weight** — Higher = faster but less optimal
4. **Set reasonable maxNodes** — Prevent excessive search
5. **Replan selectively** — Don't replan every frame if not needed

## Debugging the Planner

### Using the Debugger Window

1. Open **Window > GOAP Debugger**
2. Select your agent
3. Expand **Current Plan** section
4. View the planned action sequence

### Debug Output

Enable debug logs on the GOAPAgent component to see:

```
[GOAPAgent:EnemyAI] Starting planning...
[GOAPPlanner] Max nodes: 10000, Heuristic weight: 1
[GOAPAgent:EnemyAI] Plan found with 3 actions.
[GOAPAgent:EnemyAI] Executing action: Approach
[GOAPAgent:EnemyAI] Action completed: Approach
[GOAPAgent:EnemyAI] Executing action: Reload
[GOAPAgent:EnemyAI] Plan complete!
```

### Common Planning Issues

**No Plan Found:**
```
[GOAPPlanner] No plan found after exploring 10000 nodes.
```
- Preconditions too restrictive
- Missing actions with required effects
- Goal unreachable with current actions

**Slow Planning:**
- Increase `heuristicWeight` for faster, less optimal plans
- Reduce `maxNodesToExplore` to limit search
- Simplify action definitions

**Infinite Loop:**
- Check for actions that create cycles (A* should prevent this via closedSet)
- Verify state comparison logic


## Summary

The planner transforms GOAP from a simple state machine into an intelligent decision-making system. By searching through possible action sequences and choosing the optimal path, agents can adapt to dynamic situations in ways that hardcoded behavior trees cannot.

Key takeaways:
- A* search finds optimal action sequences
- Heuristics guide the search efficiently
- Planning is automatic and continuous
- Tuning parameters affect performance vs. quality tradeoffs
