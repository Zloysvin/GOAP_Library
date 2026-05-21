# Detectors

## Overview

Detectors are **sensors** that bridge the gap between the game world and the GOAP state system. They automatically monitor game objects, properties, and conditions, then update state values without manual code intervention.

Instead of writing:
```csharp
void Update()
{
    agentState.SetStateValue("EnemyVisible", IsEnemyInSight());
    agentState.SetStateValue("Distance", Vector3.Distance(myPos, enemyPos));
}
```

You attach a detector component and configure it in the Inspector.



## How Detectors Work


### State Resolution

When a detector starts, it resolves which state to update:

```
ResolveTargetState():
  1. Check preferAgentState setting
  
  2. If preferAgentState = false (default):
     a. Check GlobalStateManager for targetStateName
     b. If not found, check AgentStateManager
  
  3. If preferAgentState = true:
     a. Check AgentStateManager for targetStateName
     b. If not found, check GlobalStateManager
  
  4. If found:
     TargetState = resolved state
     Update() will modify this state
  
  5. If not found:
     Log warning
     TargetState = null
```

## Detector Types

### GOAPDetectorBool

Detects boolean values from properties or fields.

**Inspector Fields:**

| Field | Description |
|-------|-------------|
| **Source Object** | GameObject containing the value (null = this GameObject) |
| **Component Name** | Type name of the component (e.g., "PlayerHealth") |
| **Bool Property Name** | Name of the public bool property/field |
| **Bool Source** | Direct reference to a MonoBehaviour with the property |

**Example Setup:**

```csharp
// Attached to enemy GameObject
public class EnemyStatus : MonoBehaviour
{
    public bool IsAlive => health > 0;
    public bool IsVisible => Physics.CheckSphere(transform.position, 10f);
}
```

```
GOAPDetectorBool Configuration:
  Target State Name: "EnemyAlive"
  Component Name: "EnemyStatus"
  Bool Property Name: "IsAlive"
```

### GOAPDetectorFloat

Detects float values from properties or fields.

**Example Setup:**

```csharp
public class PlayerStats : MonoBehaviour
{
    public float Health => health;
    public float DistanceToEnemy => Vector3.Distance(transform.position, enemy.transform.position);
}
```

```
GOAPDetectorFloat Configuration:
  Target State Name: "DistanceToEnemy"
  Component Name: "PlayerStats"
  Float Property Name: "DistanceToEnemy"
```

### GOAPDetectorInt

Detects integer values from properties or fields.

**Example Setup:**

```csharp
public class Inventory : MonoBehaviour
{
    public int AmmoCount => ammo;
    public int KeysCollected => keys.Count;
}
```

```
GOAPDetectorInt Configuration:
  Target State Name: "AmmoCount"
  Component Name: "Inventory"
  Int Property Name: "AmmoCount"
```

### GOAPDetectorString

Detects string values from properties or fields.

**Example Setup:**

```csharp
public class MissionTracker : MonoBehaviour
{
    public string CurrentObjective => objectives[currentIndex];
    public string EnemyType => enemyData.typeName;
}
```

```
GOAPDetectorString Configuration:
  Target State Name: "CurrentObjective"
  Component Name: "MissionTracker"
  String Property Name: "CurrentObjective"
```

### GOAPDetectorVector3Distance

Measures distance to a target and updates a state.

**Distance Modes:**

| Mode | Output State Type | Description |
|------|-------------------|-------------|
| `FloatDistance` | Float | Actual distance value |
| `BoolInRange` | Bool | true if within range |
| `Vector3Position` | Vector3 | Target's position |
| `IntDistanceRounded` | Int | Rounded distance |

**Inspector Fields:**

| Field | Description |
|-------|-------------|
| **Mode** | Detection mode |
| **Target Transform** | Object to measure distance to |
| **Range** | Threshold for BoolInRange mode |
| **Source Object** | Object to measure from (null = this) |

**Example Setup:**

```
GOAPDetectorVector3Distance Configuration:
  Mode: BoolInRange
  Target Transform: [Player GameObject]
  Range: 5.0
  Target State Name: "PlayerInRange"
```

This sets `PlayerInRange = true` when within 5 units of the player.

**Gizmos Visualization:**

When `BoolInRange` mode is selected and the component is selected in the Editor, a green wireframe sphere shows the detection range.

## Detector Settings Explained

### Update Interval

Controls how often the detector checks for changes:

| Interval | Behavior | Use Case |
|----------|----------|---------|
| `0.0` | Every frame | Fast-changing values |
| `0.05` | 20 times/sec | Responsive detection |
| `0.1` | 10 times/sec | Default, good balance |
| `0.5` | 2 times/sec | Slow-changing values |
| `1.0` | Once/sec | Minimal overhead |

### Prefer Agent State

Controls state resolution priority:

```
preferAgentState = false (default):
  Global states checked first
  Agent states override globals
  
preferAgentState = true:
  Agent states checked first
  Global states are fallback
```

**When to use `preferAgentState = true`:**
- Agent has local knowledge that overrides world state
- Personal objectives take precedence over global conditions

## Creating Custom Detectors

Extend `GOAPDetector` for custom detection logic:

```csharp
using UnityEngine;

namespace GOAP
{
    [AddComponentMenu("GOAP/Detectors/Angle Detector")]
    public class GOAPDetectorAngle : GOAPDetector
    {
        [Header("Angle Settings")]
        [SerializeField] private Transform target;
        [SerializeField] private float maxAngle = 90f;

        protected override void CheckState()
        {
            if (target == null)
            {
                SetValue(false);
                return;
            }

            Vector3 toTarget = (target.position - transform.position).normalized;
            Vector3 forward = transform.forward;
            float angle = Vector3.Angle(forward, toTarget);

            SetValue(angle <= maxAngle);
        }
    }
}
```

**Usage:**
- Detects if target is within the agent's field of view
- Updates a Bool state with the result

## Common Detector Patterns

### Pattern 1: Health Monitor

```
GOAPDetectorFloat:
  Target State: "MyHealth"
  Component: "HealthController"
  Property: "CurrentHealth"
```

Updates health state automatically as damage is taken.

### Pattern 2: Proximity Alert

```
GOAPDetectorVector3Distance:
  Mode: BoolInRange
  Target: "Player"
  Range: 10.0
  Target State: "PlayerNearby"
```

Triggers when player enters detection range.

### Pattern 3: Resource Check

```
GOAPDetectorInt:
  Target State: "AmmoCount"
  Component: "WeaponController"
  Property: "CurrentAmmo"
```

Keeps ammo count synchronized with actual weapon state.

### Pattern 4: Environmental Awareness

```
GOAPDetectorBool:
  Target State: "IsRaining"
  Component: "WeatherController"
  Property: "IsRaining"
```

Allows agents to react to weather changes.

## Performance Tips

### 1. Use Appropriate Update Intervals

```
High frequency (0.05s):
  - Health, position, combat-related states
  - Critical for responsive AI

Medium frequency (0.1-0.5s):
  - Resource levels, visibility
  - Good balance

Low frequency (1.0s+):
  - Weather, time of day
  - Non-critical environmental states
```

### 2. Disable Unused Detectors

```csharp
// Disable when not needed
detector.IsActive = false;

// Re-enable when relevant
detector.IsActive = true;
```

### 3. Use preferAgentState Wisely

Checking one manager is faster than checking both. Set the correct priority to avoid unnecessary lookups.

### 4. Batch Similar Detectors

Instead of multiple detectors reading from the same component, consider a single detector that updates multiple states:

```csharp
public class ComprehensiveDetector : GOAPDetector
{
    [SerializeField] private HealthController health;
    [SerializeField] private WeaponController weapon;

    protected override void CheckState()
    {
        SetValue(health.CurrentHealth);
        // Can also update additional states via GlobalStateManager
    }
}
```

## Troubleshooting

### State Not Updating

**Checklist:**
1. Is `IsActive` enabled?
2. Is `Target State Name` spelled correctly?
3. Is the state registered in a state manager?
4. Is the component name correct?
5. Is the property public?

### Wrong State Updated

**Checklist:**
1. Check `preferAgentState` setting
2. Verify state names in both managers
3. Use the debugger to see which state is resolved

### Performance Issues

**Checklist:**
1. Increase `updateInterval` for non-critical detectors
2. Reduce the number of active detectors
3. Avoid checking expensive operations in `CheckState()`

### Null Reference Errors

**Checklist:**
1. Ensure `Target Transform` is assigned for distance detectors
2. Verify component references are valid
3. Check that source objects exist
