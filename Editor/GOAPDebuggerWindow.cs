using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;

namespace GOAP
{
    /// <summary>
    /// Unity Editor window for debugging GOAP agents at runtime.
    /// Shows all information simultaneously in collapsible sections with block-style UI.
    /// </summary>
    public class GOAPDebuggerWindow : EditorWindow
    {
        private List<GOAPAgent> agents = new List<GOAPAgent>();
        private GOAPAgent selectedAgent;
        private int selectedAgentIndex = -1;
        private float globalUpdateInterval = 0.5f;
        private float lastUpdateTime = 0f;

        private bool showGlobalStates = true;
        private bool showAgentStates = true;
        private bool showActions = true;
        private bool showPlan = true;
        
        private bool foldoutStatesReset = false;
        
        private Vector2 scrollView = Vector2.zero;

        [MenuItem("Window/GOAP Debugger")]
        public static void ShowWindow()
        {
            var window = GetWindow<GOAPDebuggerWindow>("GOAP Debugger");
            window.minSize = new Vector2(500, 700);
            window.Show();
        }

        private void OnEnable()
        {
            RefreshAgentList();
            ResetFoldoutStates();
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                ResetFoldoutStates();
            }
        }

        private void ResetFoldoutStates()
        {
            showGlobalStates = true;
            showAgentStates = true;
            showActions = true;
            showPlan = true;
        }

        private void Update()
        {
            if (Time.time - lastUpdateTime >= globalUpdateInterval)
            {
                RefreshAgentList();
                lastUpdateTime = Time.time;
                Repaint();
            }
        }

        private void RefreshAgentList()
        {
            agents.Clear();
            agents.AddRange(FindObjectsByType<GOAPAgent>(FindObjectsSortMode.None).ToList());
        }

        private void OnGUI()
        {
            if (EditorApplication.isPlaying && Event.current.type == EventType.Repaint)
            {
                if (!foldoutStatesReset)
                {
                    ResetFoldoutStates();
                    foldoutStatesReset = true;
                }
            }
            
            if (!EditorApplication.isPlaying)
            {
                foldoutStatesReset = false;
            }

            if (selectedAgent != null && !selectedAgent)
            {
                selectedAgent = null;
                selectedAgentIndex = -1;
            }

            EditorGUILayout.Space(10);
            
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.LabelField("GOAP Debugger", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Agent:", EditorStyles.miniLabel, GUILayout.Width(55));
            
            var agentNames = new List<string>();
            agentNames.Add("None");
            for (int i = 0; i < agents.Count; i++)
            {
                agentNames.Add(agents[i].name);
            }

            var newIndex = EditorGUILayout.Popup(selectedAgentIndex + 1, agentNames.ToArray(), GUILayout.MaxWidth(250));
            if (newIndex != selectedAgentIndex + 1)
            {
                selectedAgentIndex = newIndex - 1;
                selectedAgent = selectedAgentIndex >= 0 ? agents[selectedAgentIndex] : null;
            }

            if (GUILayout.Button("Refresh", GUILayout.Width(60)))
            {
                RefreshAgentList();
                if (selectedAgent == null && agents.Count > 0)
                {
                    selectedAgentIndex = 0;
                    selectedAgent = agents[0];
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Update:", EditorStyles.miniLabel, GUILayout.Width(55));
            globalUpdateInterval = EditorGUILayout.FloatField(globalUpdateInterval, GUILayout.Width(70));
            EditorGUILayout.LabelField("sec", GUILayout.Width(25));
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(10);

            if (selectedAgent == null)
            {
                EditorGUILayout.HelpBox("No GOAP agents found in the scene. Select an agent from the dropdown above.", MessageType.Info);
                return;
            }

            scrollView = EditorGUILayout.BeginScrollView(scrollView, GUILayout.ExpandHeight(true));
            
            DrawAgentInfoHeader();
            EditorGUILayout.Space(10);

            DrawGlobalStatesSection();
            EditorGUILayout.Space(5);

            DrawAgentStatesSection();
            EditorGUILayout.Space(5);

            DrawActionsSection();
            EditorGUILayout.Space(5);

            DrawPlanSection();
            EditorGUILayout.Space(10);

            DrawActionButtons();
            
            EditorGUILayout.EndScrollView();
        }

        private void DrawAgentInfoHeader()
        {
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Agent:", EditorStyles.miniLabel, GUILayout.Width(60));
            EditorGUILayout.LabelField(selectedAgent.name, EditorStyles.boldLabel);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Goal:", EditorStyles.miniLabel, GUILayout.Width(60));
            var goalName = selectedAgent.ActiveGoal != null ? selectedAgent.ActiveGoal.ResolvedTargetStateName : "None";
            EditorGUILayout.LabelField(goalName);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Status:", EditorStyles.miniLabel, GUILayout.Width(60));
            var status = selectedAgent.IsExecutingAction ? "Executing" : selectedAgent.IsPlanning ? "Planning" : "Idle";
            var statusColor = status == "Executing" ? Color.yellow : status == "Planning" ? Color.cyan : Color.green;
            var originalColor = GUI.contentColor;
            GUI.contentColor = statusColor;
            EditorGUILayout.LabelField(status);
            GUI.contentColor = originalColor;
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        private void DrawGlobalStatesSection()
        {
            var globalStates = GlobalStateManager.Instance?.GetAllStates();
            var count = globalStates?.Count ?? 0;
            
            showGlobalStates = EditorGUILayout.Foldout(showGlobalStates, $"Global States ({count})");
            
            if (showGlobalStates)
            {
                if (globalStates == null || globalStates.Count == 0)
                {
                    DrawEmptyBox("No global states registered.");
                }
                else
                {
                    foreach (var state in globalStates)
                    {
                        if (state != null)
                            DrawStateBlock(state, isCurrent: false);
                    }
                }
            }
        }

        private void DrawAgentStatesSection()
        {
            var agentStates = selectedAgent.StateManager?.GetAllStates();
            var count = agentStates?.Count ?? 0;
            
            showAgentStates = EditorGUILayout.Foldout(showAgentStates, $"Agent States ({count})");
            
            if (showAgentStates)
            {
                if (agentStates == null || agentStates.Count == 0)
                {
                    DrawEmptyBox("No agent states registered.");
                }
                else
                {
                    foreach (var state in agentStates)
                    {
                        if (state != null)
                            DrawStateBlock(state, isCurrent: false);
                    }
                }
            }
        }

        private void DrawActionsSection()
        {
            var actions = selectedAgent.AvailableActions;
            var count = actions?.Count ?? 0;
            
            showActions = EditorGUILayout.Foldout(showActions, $"Available Actions ({count})");
            
            if (showActions)
            {
                if (actions == null || actions.Count == 0)
                {
                    DrawEmptyBox("No actions available.");
                }
                else
                {
                    foreach (var action in actions)
                    {
                        if (action != null)
                            DrawActionBlock(action, isCurrent: false, isDone: false);
                    }
                }
            }
        }

        private void DrawPlanSection()
        {
            var plan = selectedAgent.CurrentPlan;
            var planCount = plan?.Count ?? 0;
            
            showPlan = EditorGUILayout.Foldout(showPlan, $"Current Plan ({planCount} actions)");
            
            if (showPlan)
            {
                if (plan == null || plan.Count == 0)
                {
                    DrawEmptyBox("No active plan. Start planning to generate a plan.");
                }
                else
                {
                    var progress = planCount > 0 ? (float)selectedAgent.CurrentPlanIndex / planCount : 0f;
                    var progressBarRect = GUILayoutUtility.GetRect(1f, 20f, GUILayout.ExpandWidth(true));
                    EditorGUI.ProgressBar(progressBarRect, progress, $"Plan Progress: {selectedAgent.CurrentPlanIndex}/{planCount}");
                    EditorGUILayout.Space(5);

                    for (int i = 0; i < plan.Count; i++)
                    {
                        var action = plan[i];
                        if (action == null) continue;

                        var isCurrent = i == selectedAgent.CurrentPlanIndex;
                        var isDone = i < selectedAgent.CurrentPlanIndex;
                        
                        DrawActionBlock(action, isCurrent, isDone);
                    }
                }
            }
        }

        private void DrawActionButtons()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Print Info", GUILayout.Height(30)))
            {
                selectedAgent.PrintInfo();
            }
            if (GUILayout.Button("Start Planning", GUILayout.Height(30)))
            {
                selectedAgent.StartPlanning();
            }
            if (GUILayout.Button("Stop Planning", GUILayout.Height(30)))
            {
                selectedAgent.StopPlanning();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawEmptyBox(string message)
        {
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.HelpBox(message, MessageType.Info);
            EditorGUILayout.EndVertical();
        }

        private void DrawStateBlock(GOAPState state, bool isCurrent)
        {
            var borderColor = isCurrent ? Color.yellow : new Color(0.5f, 0.5f, 0.5f);
            
            EditorGUILayout.BeginVertical("helpBox");
            var originalBG = GUI.backgroundColor;
            GUI.backgroundColor = new Color(borderColor.r, borderColor.g, borderColor.b, 0.3f);
            EditorGUILayout.BeginVertical();
            GUI.backgroundColor = originalBG;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(state.StateName, EditorStyles.boldLabel, GUILayout.Width(150));
            
            var valueColor = GetStateValueColor(state);
            var originalColor = GUI.contentColor;
            GUI.contentColor = valueColor;
            EditorGUILayout.LabelField($"= {state.Value?.ToString() ?? "null"}", EditorStyles.boldLabel);
            GUI.contentColor = originalColor;
            
            var typeColor = GetTypeColor(state.GetValueType());
            GUI.contentColor = typeColor;
            EditorGUILayout.LabelField($"[{state.GetValueType().Name}]", EditorStyles.miniLabel, GUILayout.Width(80));
            GUI.contentColor = originalColor;
            
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("ID:", EditorStyles.miniLabel, GUILayout.Width(30));
            EditorGUILayout.LabelField(state.StateId.Substring(0, Math.Min(12, state.StateId.Length)), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }

        private void DrawActionBlock(GOAPAction action, bool isCurrent, bool isDone)
        {
            var status = action.IsExecuting ? "Running" : isDone ? "Done" : "Ready";
            var statusColor = status == "Running" ? Color.yellow : status == "Done" ? Color.green : Color.white;
            var borderColor = isCurrent ? Color.yellow : isDone ? Color.green : new Color(0.5f, 0.5f, 0.5f);

            EditorGUILayout.BeginVertical("helpBox");
            var originalBG = GUI.backgroundColor;
            GUI.backgroundColor = new Color(borderColor.r, borderColor.g, borderColor.b, 0.2f);
            EditorGUILayout.BeginVertical();
            GUI.backgroundColor = originalBG;

            EditorGUILayout.BeginHorizontal();
            
            if (isCurrent)
                EditorGUILayout.LabelField(">>> ", EditorStyles.boldLabel, GUILayout.Width(30));
            else if (isDone)
                EditorGUILayout.LabelField("    ", GUILayout.Width(30));
            else
                EditorGUILayout.LabelField("    ", GUILayout.Width(30));

            EditorGUILayout.LabelField(action.ActionName, EditorStyles.boldLabel, GUILayout.Width(150));
            
            var originalColor = GUI.contentColor;
            GUI.contentColor = statusColor;
            EditorGUILayout.LabelField(status, EditorStyles.boldLabel, GUILayout.Width(70));
            GUI.contentColor = originalColor;

            EditorGUILayout.LabelField($"W:{action.ActionWeight:F1}", EditorStyles.miniLabel, GUILayout.Width(50));

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Preconditions:", EditorStyles.miniLabel, GUILayout.Width(90));
            
            if (action.Preconditions != null)
            {
                foreach (var req in action.Preconditions)
                {
                    if (req != null)
                    {
                        var reqMet = isCurrent ? req.IsMet(selectedAgent.StateManager) : true;
                        var reqColor = reqMet ? Color.green : Color.red;
                        GUI.contentColor = reqColor;
                        EditorGUILayout.LabelField($"[{req.ResolvedStateName}]", EditorStyles.miniLabel, GUILayout.Width(100));
                    }
                }
            }
            GUI.contentColor = originalColor;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Effects:", EditorStyles.miniLabel, GUILayout.Width(90));
            
            if (action.Effects != null)
            {
                foreach (var eff in action.Effects)
                {
                    if (eff != null)
                    {
                        GUI.contentColor = Color.cyan;
                        EditorGUILayout.LabelField($"[{eff.ResolvedStateName}={eff.NewValue}]", EditorStyles.miniLabel, GUILayout.Width(120));
                    }
                }
            }
            GUI.contentColor = originalColor;
            EditorGUILayout.EndHorizontal();

            if (action.IsCoroutineAction)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Coroutine:", EditorStyles.miniLabel, GUILayout.Width(90));
                EditorGUILayout.LabelField($"{action.CoroutineDuration}s", EditorStyles.miniLabel);
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndVertical();
        }

        private Color GetStateValueColor(GOAPState state)
        {
            return state.Value switch
            {
                bool b => b ? Color.green : Color.red,
                _ => GUI.contentColor
            };
        }

        private Color GetTypeColor(Type type)
        {
            return type.Name switch
            {
                "Boolean" => Color.cyan,
                "Int32" => Color.yellow,
                "Int64" => Color.yellow,
                "Single" => Color.yellow,
                "Double" => Color.yellow,
                "String" => Color.magenta,
                "Vector3" => Color.green,
                _ => Color.white
            };
        }
    }
}
