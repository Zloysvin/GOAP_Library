# Custom Actions

## Overview

While the built-in `GOAPActionDefault` handles simple time-based actions, most games require **custom action logic** — unique behaviors that respond to the game world in specific ways.

This guide shows how to create custom action runtime classes and their corresponding ScriptableObject data assets.

## Custom Action Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│ Editor (Design Time)                                            │
│                                                                 │
│  MyAttackActionData (ScriptableObject)                         │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ - ActionName: "MeleeAttack"                             │   │
│  │ - ActionWeight: 1.5                                     │   │
│  │ - Preconditions:                                        │   │
│  │   ├── EnemyInRange = true                               │   │
│  │   └── IsStunned = false                                │   │
│  │ - Effects:                                              │   │
│  │   ├── EnemyHealth -= 25                                 │   │
│  │   └── Stamina -= 5                                     │   │
│  └─────────────────────────────────────────────────────────┘   │
│                    CreateRuntimeInstance()                       │
└──────────────────────────┬──────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│ Runtime (Play Time)                                             │
│                                                                 │
│  MyAttackAction (GOAPAction instance)                          │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │ - OnExecute(agentState) ← Your custom logic            │   │
│  │ - Complete(agentState)  ← Signal finished              │   │
│  │ - ApplyEffects(agentState) ← Modify states             │   │
│  └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

## Step 1: Create the Runtime Action Class

Create a C# script that extends `GOAPActionDefault`:

```csharp
using UnityEngine;
using System.Collections;

namespace GOAP
{
    public class MeleeAttackAction : GOAPActionDefault
    {
        // Reference to agent's components
        private Animator animator;
        private Collider attackCollider;

        // Constructor — required by GOAPActionData
        public MeleeAttackAction(GOAPActionData data) : base(data)
        {
        }

        // Called when action starts executing
        protected override void OnExecute(AgentStateManager agentState)
        {
            // Get agent reference
            var agent = agentState.GetComponent<GOAPAgent>();
            var transform = agent?.transform;

            // Get animator
            if (animator == null && transform != null)
            {
                animator = transform.GetComponent<Animator>();
            }

            // Play attack animation
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            // Start coroutine for timing
            StartCoroutine(ExecuteAttack(agentState));
        }

        // Coroutine handles the attack timing
        private IEnumerator ExecuteAttack(AgentStateManager agentState)
        {
            // Wait for animation to reach hit frame
            yield return new WaitForSeconds(0.3f);

            // Perform hit detection
            PerformAttack(agentState);

            // Wait for animation to complete
            yield return new WaitForSeconds(0.2f);

            // Signal completion
            Complete(agentState);
        }

        private void PerformAttack(AgentStateManager agentState)
        {
            // Find enemy in range
            Collider[] hits = Physics.OverlapSphere(transform.position, 2f);
            
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(25f);
                }
            }
        }
    }
}
```

## Step 2: Create the Data Asset Class

Create a ScriptableObject that tells GOAP how to create your action:

```csharp
using UnityEngine;

namespace GOAP
{
    [CreateAssetMenu(menuName = "GOAP/Actions/Melee Attack")]
    public class MeleeAttackActionData : GOAPDefaultActionData
    {
        public override GOAPAction CreateRuntimeInstance()
        {
            return new MeleeAttackAction(this);
        }
    }
}
```

## Step 3: Create the Asset in the Editor

1. Right-click in Project window
2. Select **Create > GOAP > Actions > Melee Attack**
3. Configure preconditions and effects in the Inspector

## Advanced Action Patterns

### Pattern 1: Coroutine-Based Actions

For actions with timing (animations, movement):

```csharp
public class MoveToPositionAction : GOAPActionDefault
{
    private NavMeshAgent navAgent;

    public MoveToPositionAction(GOAPActionData data) : base(data)
    {
    }

    protected override void OnExecute(AgentStateManager agentState)
    {
        navAgent = GetComponent<NavMeshAgent>();
        var targetPosition = GetTargetPosition(agentState);
        
        navAgent.SetDestination(targetPosition);
        
        StartCoroutine(WaitForArrival(agentState));
    }

    private IEnumerator WaitForArrival(AgentStateManager agentState)
    {
        while (navAgent.pathStatus != NavMeshPathStatus.PathComplete || 
               navAgent.remainingDistance > 0.5f)
        {
            yield return null;
        }
        
        navAgent.Stop();
        Complete(agentState);
    }
}
```

### Pattern 2: Event-Driven Actions

For actions that complete based on external events:

```csharp
public class WaitAction : GOAPActionDefault
{
    private float waitDuration;

    public WaitAction(GOAPActionData data) : base(data)
    {
    }

    protected override void OnExecute(AgentStateManager agentState)
    {
        waitDuration = 2f; // Can be configured via state
        StartCoroutine(Wait(agentState));
    }

    private IEnumerator Wait(AgentStateManager agentState)
    {
        yield return new WaitForSeconds(waitDuration);
        Complete(agentState);
    }
}
```

### Pattern 3: Conditional Actions

For actions that can succeed or fail:

```csharp
public class PickUpItemAction : GOAPActionDefault
{
    public PickUpItemAction(GOAPActionData data) : base(data)
    {
    }

    protected override void OnExecute(AgentStateManager agentState)
    {
        // Try to pick up item
        var item = FindItemInReach();
        
        if (item != null)
        {
            // Success path
            StartCoroutine(PickUpSuccess(agentState, item));
        }
        else
        {
            // Failure path — item not found
            Debug.Log("No item in reach");
            Complete(agentState);
        }
    }

    private IEnumerator PickUpSuccess(AgentStateManager agentState, Item item)
    {
        // Animation
        yield return new WaitForSeconds(0.5f);
        
        // Add to inventory
        inventory.AddItem(item);
        
        Complete(agentState);
    }
}
```

### Pattern 4: Interruptible Actions

For actions that can be stopped mid-execution:

```csharp
public class ChannelAction : GOAPActionDefault
{
    private float channelDuration;
    private bool isInterrupted;

    public ChannelAction(GOAPActionData data) : base(data)
    {
    }

    protected override void OnExecute(AgentStateManager agentState)
    {
        channelDuration = 3f;
        isInterrupted = false;

        StartCoroutine(Channel(agentState));
    }

    private IEnumerator Channel(AgentStateManager agentState)
    {
        float elapsed = 0f;
        
        while (elapsed < channelDuration && !isInterrupted)
        {
            // Check if still valid to continue
            if (!CanContinueChannel(agentState))
            {
                isInterrupted = true;
                break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (!isInterrupted)
        {
            Complete(agentState);
        }
        else
        {
            // Handle interruption
            OnActionFailed?.Invoke(this);
        }
    }

    public void Interrupt()
    {
        isInterrupted = true;
    }
}
```

## Action Events

GOAPAction provides events for tracking action lifecycle:

```csharp
public class MyAction : GOAPActionDefault
{
    public MyAction(GOAPActionData data) : base(data)
    {
        // Subscribe to events
        OnActionStart += OnStarted;
        OnActionComplete += OnCompleted;
        OnActionFailed += OnFailed;
    }

    private void OnStarted(GOAPAction action)
    {
        Debug.Log($"Action started: {action.ActionName}");
    }

    private void OnCompleted(GOAPAction action)
    {
        Debug.Log($"Action completed: {action.ActionName}");
    }

    private void OnFailed(GOAPAction action)
    {
        Debug.Log($"Action failed: {action.ActionName}");
    }
}
```

## Action Lifecycle Methods

| Method | Called When | Purpose |
|--------|-------------|---------|
| `OnExecute()` | Action starts | Your custom logic begins |
| `Complete()` | Action finishes | Signal success, apply effects |
| `Interrupt()` | Action stopped | Roll back effects, cleanup |
| `ApplyEffects()` | After completion | Modify state values |
| `RollbackEffects()` | On interruption | Restore previous values |
| `CanExecute()` | Before execution | Check if action is valid |

## Best Practices

### 1. Always Call Complete()

Forgetting to call `Complete()` will leave the action in an executing state:

```csharp
// Good
protected override void OnExecute(AgentStateManager agentState)
{
    DoWork();
    Complete(agentState);
}

// Bad — action never completes!
protected override void OnExecute(AgentStateManager agentState)
{
    DoWork();
    // Missing Complete()
}
```

### 2. Use Coroutines for Timing

Avoid blocking the main thread:

```csharp
// Bad — blocks Unity
void DoWait()
{
    System.Threading.Thread.Sleep(1000);
}

// Good — yields to Unity
IEnumerator DoWait()
{
    yield return new WaitForSeconds(1f);
}
```

### 3. Handle Null References

Always check for component existence:

```csharp
// Good — safe
if (animator != null)
{
    animator.SetTrigger("Attack");
}

// Bad — may throw NullReferenceException
animator.SetTrigger("Attack");
```

### 4. Clean Up on Interrupt

```csharp
public override void Interrupt(AgentStateManager agentState)
{
    // Stop coroutines
    StopAllCoroutines();
    
    // Roll back effects
    base.Interrupt(agentState);
}
```

## Debugging Custom Actions

### Print Action Info

```csharp
// In your action
PrintInfo();

// Output:
// [GOAPAction] MeleeAttack (weight: 1.5)
//   Preconditions: 2
//   Effects: 2
```

### Use the Debugger Window

The GOAP Debugger shows:
- Current action status
- Preconditions met/not met
- Effects that will be applied
- Plan progress

### Add Debug Logs

```csharp
protected override void OnExecute(AgentStateManager agentState)
{
    Debug.Log($"[MyAction] Starting execution");
    
    // Your logic
    
    Debug.Log($"[MyAction] Execution complete");
    Complete(agentState);
}
```

## Troubleshooting

### Action Never Completes

- Ensure `Complete()` is called
- Check for infinite coroutines
- Verify no exceptions are being swallowed

### Effects Not Applying

- Check `ApplyEffectsAutomatically` is enabled
- Verify effect state names match registered states
- Check that effects are properly configured

### CanExecute Returns False

- Verify all preconditions are met
- Check state names are correct
- Use debugger to see precondition status

### Null Reference Errors

- Check component references exist
- Verify agent has required components
- Use null-conditional operators (`?.`)

---

## Externally-Driven Actions (New Pattern)

### The Problem

In the standard pattern, all completion logic lives **inside** the action class (in [`OnExecute()`](Runtime/Actions/GOAPAction.cs:140) or a coroutine it starts). This forces you to write polling coroutines for actions whose completion depends on external events:

```csharp
// ❌ Clunky — polling every frame inside the action
protected override void OnExecute(AgentStateManager agentState)
{
    StartCoroutine(WaitForDoorToOpen(agentState));
}

private IEnumerator WaitForDoorToOpen(AgentStateManager agentState)
{
    while (!door.IsOpen)  // Polling every frame!
    {
        yield return null;
    }
    Complete(agentState);
}
```

### The Solution

The GOAPAgent now exposes [`CurrentAction`](Runtime/Agent/GOAPAgent.cs:61), [`CompleteCurrentAction()`](Runtime/Agent/GOAPAgent.cs:344), and [`InterruptCurrentAction()`](Runtime/Agent/GOAPAgent.cs:370) so external code can drive action completion directly.

**How the event chain works:**

```
External code (e.g. AI controller)        GOAPAgent                    GOAPAction
         │                                      │                          │
         ├── CompleteCurrentAction()───────────►│                          │
         │                                      ├── CurrentAction.Complete()►│
         │                                      │                          ├── isComplete = true
         │                                      │                          ├── OnActionComplete event
         │                                      │◄─────────────────────────┤
         │                                      ├── OnActionCompletedEvent()
         │                                      │   • fires OnActionCompleted
         │                                      │   • advances plan index
         │                                      │   • ExecuteNextAction()
         │◄─────────────────────────────────────┤
```

### Pattern 5: Event-Driven Action (No Polling!)

The action class just starts the interaction and returns immediately. External code calls `CompleteCurrentAction()` when done:

```csharp
// ====== Custom Action ======
public class OpenDoorAction : GOAPActionDefault
{
    public OpenDoorAction(GOAPActionData data) : base(data) { }

    protected override void OnExecute(AgentStateManager agentState)
    {
        // Just start the interaction — don't poll!
        // The AI movement controller handles the actual door opening.
        var agent = agentState.GetComponent<GOAPAgent>();
        var controller = agent.GetComponent<AIMovementController>();
        controller.InteractWithDoor("front_door");

        // ✅ OnExecute returns immediately.
        // External code will call agent.CompleteCurrentAction() when door opens.
    }
}

// ====== AI Movement Controller (completely separate from GOAP) ======
public class AIMovementController : MonoBehaviour
{
    private GOAPAgent goapAgent;

    void Awake()
    {
        goapAgent = GetComponent<GOAPAgent>();
    }

    public void InteractWithDoor(string doorId)
    {
        var door = DoorManager.GetDoor(doorId);
        StartCoroutine(MoveToAndOpen(door));
    }

    private IEnumerator MoveToAndOpen(Door door)
    {
        // Move to door position
        while (Vector3.Distance(transform.position, door.InteractPoint) > 1f)
        {
            yield return null;
        }

        // Play open animation
        door.Open();
        yield return new WaitForSeconds(0.5f);

        // ✅ Tell GOAP the action is complete!
        // Effects are applied automatically (if ApplyEffectsAutomatically is true).
        goapAgent.CompleteCurrentAction();
    }
}
```

### Pattern 6: Animation-Driven Action

When an animation event should signal completion:

```csharp
public class PlayAnimationAction : GOAPActionDefault
{
    public PlayAnimationAction(GOAPActionData data) : base(data) { }

    protected override void OnExecute(AgentStateManager agentState)
    {
        var agent = agentState.GetComponent<GOAPAgent>();
        var animator = agent.GetComponent<Animator>();

        // Play animation — it will tell us when it's done
        animator.SetTrigger("ExecuteAction");

        // Subscribe to animation event for completion
        var animEventHandler = agent.GetComponent<AnimationEventHandler>();
        animEventHandler.OnAnimationComplete += () =>
        {
            agent.CompleteCurrentAction();
        };
    }
}
```

### Pattern 7: Inspecting the Current Action from External Code

Use [`CurrentAction`](Runtime/Agent/GOAPAgent.cs:61) to inspect what the agent is doing:

```csharp
public class MyActionSystem : MonoBehaviour
{
    private GOAPAgent agent;

    void Update()
    {
        // Check what action the agent is currently executing
        if (agent.CurrentAction?.ActionName == "MoveToTarget")
        {
            // Manually handle this action's movement
            MoveAgent();

            if (HasArrived())
            {
                agent.CompleteCurrentAction();
            }
        }
    }
}
```

### Pattern 8: Interrupting an Externally-Driven Action

If conditions change while waiting for external completion (e.g., the agent takes damage, the target dies), call [`InterruptCurrentAction()`](Runtime/Agent/GOAPAgent.cs:370):

```csharp
public void OnDamageTaken()
{
    // Rolls back effects, clears the plan, and lets the agent re-plan
    goapAgent.InterruptCurrentAction();
}
```

### Important Notes

| Consideration | Detail |
|---------------|--------|
| **Thread safety** | Call `CompleteCurrentAction()` from the main thread (all Unity callbacks/events run on the main thread) |
| **Calling when idle** | If no action is executing, the method logs a warning and safely returns |
| **Effects** | If `ApplyEffectsAutomatically` is true on the action data asset, effects are applied automatically when `CompleteCurrentAction()` completes the action |
| **Rollback** | `InterruptCurrentAction()` automatically rolls back any effects the action may have already applied |
| **Re-planning** | After `InterruptCurrentAction()`, the agent will re-plan on the next Update cycle |
