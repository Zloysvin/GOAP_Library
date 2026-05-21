# Actions and Effects

## Overview

Actions are the **verbs** of GOAP — they define what an agent can *do*. While states represent facts, actions represent **changes** to those facts.

Every action has two essential parts:

| Component | Purpose | Example |
|-----------|---------|---------|
| **Preconditions** | Requirements that must be true to use this action | "Must have ammo to shoot" |
| **Effects** | State changes that occur when the action completes | "Enemy health decreases" |


## Preconditions (StateRequirements)

Preconditions define **when** an action can be used. They are boolean expressions that must all evaluate to true.

### Comparison Types

| Type | Description | Example |
|------|-------------|---------|
| `Equal` | State equals expected value | `HasAmmo = true` |
| `NotEqual` | State differs from expected | `EnemyVisible = false` |
| `GreaterThan` | State exceeds expected | `Health > 50` |
| `LessThan` | State is below expected | `Distance < 5` |
| `GreaterThanOrEqual` | State meets or exceeds | `Ammo >= 10` |
| `LessThanOrEqual` | State is at or below | `Stamina <= 20` |

### Creating Preconditions

**In the Editor:**

1. Select your action asset
2. Expand **Preconditions** list
3. Click the `+` button to add a requirement
4. Configure:

| Field | Description |
|-------|-------------|
| **State Name** | Name of the state to check |
| **Comparison** | How to compare values |
| **Typed Value** | Expected value (based on state type) |

**Via Code (StateRequirement):**

```csharp
// Create a precondition: "HasAmmo must be true"
var requirement = StateRequirement.CreateBool("HasAmmo", ComparisonType.Equal, true);

// Create a precondition: "Health must be less than 30"
var requirement = StateRequirement.CreateFloat("Health", ComparisonType.LessThan, 30f);

// Create a precondition: "Distance must be less than or equal to 5"
var requirement = StateRequirement.CreateFloat("Distance", ComparisonType.LessThanOrEqual, 5f);
```

### Custom Object Preconditions

For complex comparisons, use the `CustomValue` property:

```csharp
var goal = new GOAPGoal
{
    targetStateName = "EnemyStatus",
    comparison = ComparisonType.Equal,
    customValue = myCustomEnemyType  // Compare against custom object
};
```

## Effects (StateEffects)

Effects define **what happens** when an action completes. They modify state values.

### Creating Effects

**In the Editor:**

1. Select your action asset
2. Expand **Effects** list
3. Click the `+` button to add an effect
4. Configure:

| Field | Description |
|-------|-------------|
| **State Name** | Which state to modify |
| **New Value** | Value to set |

**Example Effects for "Shoot" Action:**

```
Effects:
EnemyHealth = 75        (was 100, took 25 damage)
AmmoCount = 9           (was 10, fired 1 shot)
EnemyAlerted = true     (was false, now knows about agent)
```

**Via Code (StateEffect):**

```csharp
// Create an effect: Set EnemyHealth to 75
var effect = StateEffect.CreateFloat("EnemyHealth", 75f);

// Create an effect: Set EnemyAlerted to true
var effect = StateEffect.CreateBool("EnemyAlerted", true);

// Create an effect: Decrease AmmoCount by 1
var effect = StateEffect.CreateInt("AmmoCount", 9);
```

### Custom Object Effects

Set custom objects as state values:

```csharp
var effect = new StateEffect
{
    stateName = "CurrentTarget",
    customValue = enemyGameObject  // Set state to a GameObject reference
};
```

## Action Weight

The **weight** (or cost) of an action influences the planner's choice when multiple plans are possible.

```
Goal: Defeat Enemy

Plan A: Shoot (weight 2) + Reload (weight 1) = Total 3
Plan B: Melee (weight 1) + Shoot (weight 2) = Total 3
Plan C: Grenade (weight 5) = Total 5
```

The planner prefers lower-cost plans. When costs are equal, it may choose based on search order.

**Weight Guidelines:**

| Action Type | Suggested Weight | Reason |
|-------------|------------------|--------|
| Basic attack | 1-2 | Preferred if available |
| Complex action | 3-5 | Higher cost for complexity |
| Risky action | 4-6 | Discouraged unless necessary |
| Emergency action | 1-2 | Prioritized in danger |

## Action Execution Flow

### Coroutine Actions

Coroutine actions are the simplest — they just wait for a duration:



**Setup:**
1. Enable **Is Coroutine Action** in the action data
2. Set **Coroutine Duration** to desired time

### Custom Actions

Custom actions run code and complete when you call `Complete()`:


**Example:**

```csharp
public class ShootAction : GOAPAction
{
    //Override base constructor
    public ShootAction(GOAPActionScriptableObject data) : base(data)
    {
    }

    protected override void OnExecute(AgentStateManager agentState)
    {
        // Play animation
        animator.SetTrigger("Shoot");
        
        // Raycast to check hit
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, 10f))
        {
            // Deal damage
            hit.collider.GetComponent<Health>().TakeDamage(25f);
        }
        
        // Complete after animation
        StartCoroutine(CompleteAfterDelay(0.5f));
    }
    
    private IEnumerator CompleteAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Complete(agentState);
    }
}
```


## Common Action Patterns

### Pattern 1: Conditional Action

Actions that only make sense in certain situations:

```
Action: "TakeCover"
Preconditions:
  ├── Health < 50
  └── IsCovered = false

Action: "Heal"
Preconditions:
  ├── Health < 80
  └── HasMedkit = true
```

The planner will choose "TakeCover" when health is low and no cover, or "Heal" when health is moderate and medkit is available.

### Pattern 2: State Transition

Actions that move through a sequence of states:

```
Action: "ApproachEnemy"
Effects:
  ├── DistanceToEnemy = 5

Action: "Shoot"
Preconditions:
  └── DistanceToEnemy <= 10
Effects:
  ├── EnemyHealth -= 25
```

The planner chains actions: first approach, then shoot.

### Pattern 3: Resource Management

Actions that consume and replenish resources:

```
Action: "Shoot"
Preconditions:
  ├── HasAmmo = true
  └── AmmoCount > 0
Effects:
  ├── AmmoCount -= 1

Action: "Reload"
Preconditions:
  ├── AmmoCount < MaxAmmo
  └── IsReloading = false
Effects:
  ├── IsReloading = true
  └── (after duration) AmmoCount = MaxAmmo, IsReloading = false
```

## Troubleshooting

### Action Never Selected

**Checklist:**
1. Are all preconditions met?
2. Is the action weight too high?
3. Is the action in the agent's Available Action Data list?
4. Are state names spelled correctly?

### Effects Not Applying

**Checklist:**
1. Is `ApplyEffectsAutomatically` enabled?
2. Is the action calling `Complete()`?
3. Are effect state names matching registered states?
4. Check debug logs for warnings

### Planner Returns Null

**Checklist:**
1. Is a goal assigned?
2. Are there any actions with matching effects?
3. Is `maxNodesToExplore` too low?
4. Check if preconditions are too restrictive
