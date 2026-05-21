# GOAP AI Library for Unity

[![Unity](https://img.shields.io/badge/Unity-2021%2B-%23000)](https://unity3d.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A Goal-Directed Action Planning (GOAP) AI library for Unity that enables characters to make intelligent, context-aware decisions by autonomously planning sequences of actions to achieve desired goals.

##  Documentation

For detailed guides and references, see the [Documentation folder](Documentation/):

| Document | Description |
|----------|-------------|
| [Getting Started](Documentation/01-getting-started.md) | Introduction to GOAP, installation, and first agent setup |
| [State System](Documentation/02-state-system.md) | Deep dive into global and agent states |
| [Actions & Effects](Documentation/03-actions-and-effects.md) | Creating actions with preconditions and effects |
| [Planner](Documentation/04-planner.md) | How the A* planning algorithm works |
| [Detectors](Documentation/05-detectors.md) | Setting up world sensors for automatic state updates |
| [Custom Actions](Documentation/06-custom-actions.md) | Creating custom action logic with code |

##  What is GOAP?

GOAP (Goal-Oriented Action Planning) is an AI architecture where agents decide what to do by **planning** a sequence of actions to achieve goals, rather than following hardcoded behavior trees or state machines.

### Traditional AI vs. GOAP

**Behavior Tree Approach:**
```
IF health < 30% AND cover nearby → Retreat to cover
IF health < 30% AND no cover → Find medkit
IF health > 30% AND enemy visible → Attack
```

You must anticipate every scenario. Adding new situations requires modifying the tree.

**GOAP Approach:**
```
Goal: Survive
Available Actions: Retreat, Find Cover, Heal, Attack
Current State: Health = 25%, Cover = false, Enemy = visible
```

The planner **calculates** the optimal sequence: `Find Cover → Heal → Attack`, adapting dynamically if conditions change.

### When to Use GOAP

GOAP excels in:
- **Open-world games** with unpredictable situations
- **Sandbox games** with emergent gameplay
- **Complex NPCs** facing many possible scenarios
- **Procedural behavior** systems

GOAP may be overkill for:
- Simple patrol/chase behaviors
- Linear scripted sequences
- Games with minimal AI requirements

##  Features

- **Declarative Editor Setup** — Configure agents entirely through Unity Inspector with minimal code
- **Typed State System** — Built-in Bool, Int, Float, String, and Vector3 states
- **Custom Object Support** — Set custom objects as state values for complex comparisons
- **A\* Planning** — Optimized forward-search planner finds optimal action sequences
- **Global & Agent States** — Shared global states plus per-agent private states
- **World Detectors** — Automatically update state values from scene objects
- **Coroutine Actions** — Built-in support for time-based actions
- **Debug Window** — Comprehensive runtime debugger



##  Quick Start

### 1. Create States

Create state data assets via **Assets > Create > GOAP > States**:

| State Type | Use For |
|------------|---------|
| Bool State Data | True/false conditions (EnemyVisible, HasAmmo) |
| Int State Data | Whole numbers (AmmoCount, Health) |
| Float State Data | Decimal values (Distance, HealthPercentage) |
| String State Data | Text values (CurrentObjective, EnemyType) |
| Vector3 State Data | 3D positions (TargetPosition, PatrolPoint) |

### 2. Set Up Agent

1. Add a **GOAPAgent** component to your AI GameObject
2. The agent automatically adds an **AgentStateManager** component
3. Add state data templates to the Agent State Manager
4. Assign available action data assets

### 3. Create Actions

Create action assets via **Assets > Create > GOAP > Actions > Default Action**:

- Set **Preconditions** — States that must be true to use this action
- Set **Effects** — State changes after the action completes
- Configure **Action Weight** — Cost (lower = preferred by planner)

### 4. Define Goals

Set up a goal in inspector:

- **Target State Name** — Which state to change
- **Comparison** — How to compare (Equal, GreaterThan, etc.)
- **Expected Value** — Desired value

### 5. Add Detectors (Optional)

Attach detector components to automatically update state values from the game world.

##  Basic Usage

### Creating a Goal

```csharp
// Via Inspector: Assign GOAPGoal component
// Or via code:
var goal = GOAPGoal.CreateFloat("Health", ComparisonType.GreaterThanOrEqual, 50f);
```

### Using Custom Values

```csharp
// Set a custom object as the expected value
goal.CustomValue = myCustomObject;
```


### Creating a Custom Action

```csharp
// Runtime action class
public class MyAttackAction : GOAPActionDefault
{
    public MyAttackAction(GOAPActionData data) : base(data) { }

    protected override void OnExecute(AgentStateManager agentState)
    {
        // Your custom logic here
        // ...
        
        // Call when done
        Complete(agentState);
    }
}

// Data asset class
[CreateAssetMenu(menuName = "GOAP/Actions/My Attack")]
public class MyAttackActionData : GOAPDefaultActionData
{
    public override GOAPAction CreateRuntimeInstance()
    {
        return new MyAttackAction(this);
    }
}
```

##  Debugging

Open the GOAP Debugger window via **Window > GOAP Debugger**.

The debugger shows:
- Agent selection and status
- Global and agent states
- Available actions and current plan
- Planning controls (start/stop)

##  Comparison Types

| Type | Description | Example |
|------|-------------|---------|
| Equal | State equals expected | `HasAmmo = true` |
| NotEqual | State differs from expected | `EnemyVisible = false` |
| GreaterThan | State exceeds expected | `Health > 50` |
| LessThan | State is below expected | `Distance < 5` |
| GreaterThanOrEqual | State meets or exceeds | `Ammo >= 10` |
| LessThanOrEqual | State is at or below | `Stamina <= 20` |

