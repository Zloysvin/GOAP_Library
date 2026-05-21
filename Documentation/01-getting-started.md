# Getting Started with GOAP

## What is GOAP?

GOAP (Goal-Oriented Action Planning) is an AI architecture that enables characters to make intelligent, context-aware decisions by planning sequences of actions to achieve desired goals. Unlike traditional behavior trees or state machines where every possible scenario must be explicitly coded, GOAP agents **figure out how to achieve their goals autonomously** by analyzing available actions and current world state.

### How GOAP Differs from Traditional AI

**Behavior Tree / State Machine Approach:**
```
IF enemy visible AND health low → Retreat
IF enemy NOT visible AND health low → Find cover
IF health full AND enemy visible → Attack
```

You must anticipate every scenario and code every branch. Adding new situations requires modifying the tree.

**GOAP Approach:**
```
Goal: Survive
Available Actions: Retreat, Find Cover, Attack, Heal
Current State: Health = 30%, Enemy Visible = true
```

The planner **calculates** that the optimal sequence is: `Find Cover → Heal → Attack`, adapting dynamically if the situation changes (e.g., if cover becomes unavailable, it replans).

### When to Use GOAP

GOAP excels in:
- **Open-world games** where agents face unpredictable situations
- **Sandbox games** with emergent gameplay
- **NPCs** that need to react to dynamic environments
- **Complex AI** with many possible actions and state combinations

GOAP may be overkill for:
- Simple patrol/chase behaviors
- Linear scripted sequences
- Games with very few AI states

---

## Installation

### Importing the Library

1. Copy the `GOAP/` folder into your Unity project's `Assets/` directory
2. The library uses the standard Unity package structure:
   - `GOAP/Runtime/` — Core runtime code (included in builds)
   - `GOAP/Editor/` — Editor extensions (excluded from builds)

### Verifying Installation

Open the GOAP Debugger to verify:
1. Go to **Window > GOAP Debugger**
2. Create a scene with a GOAPAgent
3. The debugger should detect your agent

---

## First GOAP Agent

### Step 1: Create States

States represent facts about the world. Create them as ScriptableObject assets:

1. Right-click in Project window
2. Select **Create > GOAP > States > Bool State Data** (or Int, Float, String, Vector3)
3. Name it (e.g., `EnemyVisible`, `Health`, `HasAmmo`)

**Common states for a combat AI:**

| State Name | Type | Description |
|------------|------|-------------|
| `Health` | Float | Current health (0-100) |
| `EnemyVisible` | Bool | Whether enemy is in sight |
| `EnemyInRange` | Bool | Whether enemy is attackable |
| `HasAmmo` | Bool | Whether agent has ammunition |
| `AmmoCount` | Int | Remaining ammo |
| `IsCovered` | Bool | Whether agent is near cover |
| `Position` | Vector3 | Agent's current position |

### Step 2: Create an Agent

1. Create an empty GameObject and name it `EnemyAI`
2. Add the **GOAPAgent** component
3. The agent automatically adds an **AgentStateManager** component
4. In the AgentStateManager, add your state data templates to the **State Data Templates** list

The AgentStateManager creates runtime instances of each state from your templates. These runtime states hold the actual values that change during gameplay.

### Step 3: Create Actions

Actions are things agents can do. Create them as ScriptableObject assets:

1. Right-click in Project window
2. Select **Create > GOAP > Actions > Default Action**
3. Configure the action:

**Action Configuration:**

| Field | Description |
|-------|-------------|
| **Action Name** | Display name for debugging |
| **Action Weight** | Cost (lower = preferred) |
| **Preconditions** | States that must be true to use this action |
| **Effects** | State changes after the action completes |
| **Apply Effects Automatically** | If enabled, effects apply on completion |
| **Is Coroutine Action** | If enabled, action waits for duration instead of custom code |
| **Coroutine Duration** | Time in seconds for coroutine actions |

**Example: "TakeCover" Action**

```
Preconditions:
  - IsCovered = false
  - Health < 50

Effects:
  - IsCovered = true
  - Health += 10
```

### Step 4: Define Goals

Goals specify what the agent wants to achieve:

1. Create a new GameObject or use an existing ScriptableObject
2. Assign a **GOAPGoal** component (or create via code)
3. Configure:

| Field | Description |
|-------|-------------|
| **Target State Name** | Which state to change |
| **Comparison** | How to compare (Equal, GreaterThan, etc.) |
| **Expected Value** | Desired value |

**Example Goal:**
```
Target State: IsCovered
Comparison: Equal
Expected Value: true
```

This tells the agent: "Find a way to be covered."

### Step 5: Connect Everything

In the GOAPAgent component:

1. **Available Action Data** — Add your action assets
2. **Active Goal** — Assign your goal
3. **Debug Logs** — Enable for troubleshooting

Press Play. The agent will:
1. Check if the goal is already met
2. If not, run the planner to find an action sequence
3. Execute actions in order
4. Replan if the situation changes



## Next Steps

- Read **[State System](02-state-system.md)** for deep dive into states
- Learn about **[Actions and Effects](03-actions-and-effects.md)** for creating complex behaviors
- Understand the **[Planner](04-planner.md)** algorithm
- Set up **[Detectors](05-detectors.md)** for automatic state updates
- Create **[Custom Actions](06-custom-actions.md)** with code
