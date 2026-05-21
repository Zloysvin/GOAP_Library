# State System

## Overview

The state system is the foundation of GOAP. States represent **facts about the world** - things the agent knows or can observe. Unlike variables in traditional programming, states are:

- **Mutable at runtime** - Their values change as the world changes
- **Named by string** - Referenced by name across actions, goals, and detectors
- **Typed** - Each state holds a specific type of value
- **Hierarchical** - Divided into global (shared) and agent-specific (private) states

### Key Concept: Data vs. Instance

This library uses a **two-layer state system**:

| Layer | Class | Purpose |
|-------|-------|---------|
| **Data (Template)** | `GOAPStateData<T>` | Immutable configuration defined in the Editor |
| **Instance (Runtime)** | `GOAPState<T>` | Mutable value that changes during gameplay |

**Why two layers?**

- **Editor-friendly**: Design states visually in the Unity Inspector
- **Performance**: Runtime instances are lightweight plain C# objects
- **Safety**: Template data never changes during gameplay
- **Reusability**: One template can create multiple runtime instances

## State Types

### Boolean State (`GOAPStateBool`)

For binary conditions:

```csharp
// State Data setup in Editor:
// State Name: "EnemyVisible"
// Initial Value: false

// Runtime access:
var state = agentState.GetState("EnemyVisible");
state.SetValue(true);  // Enemy spotted!
```

**Use cases:**
- Is enemy visible?
- Is health low?
- Is weapon equipped?
- Is cover available?

### Integer State (`GOAPStateInt`)

For whole number values:

```csharp
// State Data setup in Editor:
// State Name: "AmmoCount"
// Initial Value: 30

// Runtime access:
var state = agentState.GetState("AmmoCount");
state.SetValue(25);  // Fired 5 shots
```

**Use cases:**
- Ammo count
- Health (if using whole numbers)
- Money/points
- Timer (seconds)

### Float State (`GOAPStateFloat`)

For precise decimal values:

```csharp
// State Data setup in Editor:
// State Name: "Health"
// Initial Value: 100.0

// Runtime access:
var state = agentState.GetState("Health");
state.SetValue(75.5f);  // Took damage
```

**Use cases:**
- Health (0.0 to 100.0)
- Distance to target
- Movement speed
- Fill levels (fuel, stamina)

### String State (`GOAPStateString`)

For text values:

```csharp
// State Data setup in Editor:
// State Name: "PatrolTarget"
// Initial Value: "PointA"

// Runtime access:
var state = agentState.GetState("PatrolTarget");
state.SetValue("PointB");
```

**Use cases:**
- Current patrol point
- Enemy type
- Mission objective
- Dialogue topic

### Vector3 State (`GOAPStateVector3`)

For 3D positions:

```csharp
// State Data setup in Editor:
// State Name: "LastSeenPosition"
// Initial Value: (0, 0, 0)

// Runtime access:
var state = agentState.GetState("LastSeenPosition");
state.SetValue(enemy.transform.position);
```

**Use cases:**
- Target position
- Patrol waypoints
- Spawn points
- Navigation targets

## Global vs. Agent States

### Global States (`GlobalStateManager`)

Global states are **shared across all agents** in the scene. They represent facts about the world that every agent can observe.

```
GlobalStateManager
Health (Float) = 100.0    ← Shared by all agents
IsRaining (Bool) = true   ← Weather affects everyone
DayTime (Float) = 0.75    ← Time of day
WorldState (String) = "Peaceful"
```

**When to use global states:**
- Weather conditions
- Time of day
- Game mode (PvP, PvE)
- World events (explosions, alarms)
- Shared resources

### Agent States (`AgentStateManager`)

Agent states are **private to each agent**. They represent the agent's internal condition.

```
Agent "Guard_01" (AgentStateManager)
Health (Float) = 80.0     ← Only this agent's health
HasSawEnemy (Bool) = true ← This agent's experience
Ammo (Int) = 15           ← This agent's ammo
Mood (String) = "Alert"   ← This agent's state

Agent "Guard_02" (AgentStateManager)
Health (Float) = 100.0    ← Different health
HasSawEnemy (Bool) = false ← Different experience
Ammo (Int) = 30           ← Different ammo
Mood (String) = "Calm"    ← Different mood
```

**When to use agent states:**
- Health, stamina, mana
- Inventory items
- Knowledge/experience
- Emotional state
- Current objectives

### State Resolution Priority

When a detector looks for a state, it checks both global and agent states:

```
Detector looks for "Health":

If preferAgentState = false (default):
  1. Check AgentStateManager for "Health"
  2. If not found, check GlobalStateManager for "Health"

If preferAgentState = true:
  1. Check GlobalStateManager for "Health"
  2. If not found, check AgentStateManager for "Health"
```

This allows you to override global values with agent-specific ones.

## Working with States in Code

### Creating a New State
```csharp
// Boolean state
var aliveState = new GOAPStateBool("IsAlive", true);

// Float state
var speedState = new GOAPStateFloat("Speed", 5f);

// Integer state
var healthState = new GOAPStateInt("Health", 100);

// String state
var nameState = new GOAPStateString("Name", "Bob");

// Vector state
var distanceState = new GOAPStateVector3("Distance", new Vector3(1, 2, 6));
```

### Creating a Custom State
```csharp
// Example Class
public class SampleClass
{
    public string name;
    public string description;
    public int number;
}

// Custom State
public class CustomState : GOAPState
{
    // Value of our state
    private SampleClass sampleClassValue;
    
    // Ovveriding base class value parameter
    public override object Value
    {
        get => sampleClassValue;
        set
        {
            sampleClassValue = value as SampleClass;
            FireStateUpdated(); // Firing state updated event
        }
    }

    // Ovveriding base state constructor
    public CustomState(string stateName, SampleClass initialValue)
    : base(stateName, null, initialValue)
    {
        sampleClassValue = initialValue;
    }

    public override Type GetValueType() => typeof(SampleClass);
}
```

### Creating a ScriptableObject for the Custom State
```csharp
public class CustomStateData : GOAPStateData<SampleClass>
{
    public override GOAPState CreateInstance()
    {
        return new CustomState(StateName, InitialValue);
    }
}
```

### Getting a State

```csharp
// From AgentStateManager
GOAPState state = agentState.GetState("Health");
if (state != null)
{
    Debug.Log($"Health value: {state.Value}");
}

// From GlobalStateManager
GOAPState weather = GlobalStateManager.Instance.GetState("IsRaining");
```

### Setting a State Value

```csharp
// Set via GOAPState object
var state = agentState.GetState("Health");
state.SetValue(50f);

// Set via AgentStateManager helper
agentState.SetStateValue("Health", 50f);

// Set via GlobalStateManager
GlobalStateManager.Instance.SetStateValue("IsRaining", true);
```

### Checking State Existence

```csharp
if (agentState.HasState("Health"))
{
    // State exists, safe to use
}
```

### Getting All States

```csharp
// Get all agent states
var allStates = agentState.GetAllStates();
foreach (var state in allStates)
{
    Debug.Log($"{state.StateName}: {state.Value}");
}

// Get all global states
var globalStates = GlobalStateManager.Instance.GetAllStates();
```

## State Events

States can fire events when their values change:

```csharp
// Subscribe to state changes
var healthState = agentState.GetState("Health");
healthState.OnStateUpdated += OnHealthChanged;

void OnHealthChanged(GOAPState state)
{
    Debug.Log($"Health changed to: {state.Value}");
}
```

**Use cases for state events:**
- Trigger animations when health drops
- Play sounds when mood changes
- Update UI when ammo count changes
- Trigger AI state transitions

## Troubleshooting

### State Not Found

```
[AgentStateManager] State 'Health' not found on agent 'EnemyAI'.
```

**Causes:**
- State data template not added to AgentStateManager
- Typo in state name (case-sensitive)
- State name doesn't match between action and agent

**Fix:**
1. Check that the state is in the AgentStateManager's template list
2. Verify exact spelling (including case)
3. Use the debugger window to see registered states

### State Value Not Updating via Detector

**Causes:**
- Detector not active
- Wrong state name in detector
- `preferAgentState` setting incorrect

**Fix:**
1. Check detector's IsActive checkbox
2. Verify Target State Name matches registered state
3. Check priority settings in detector
