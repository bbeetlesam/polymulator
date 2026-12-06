using System;
using System.Collections.Generic;
using UnityEngine;

namespace Polymulator
{
    /// <summary>
    /// Runtime evaluator for a chamber's authored sub-objectives, dependency graph,
    /// and clear condition. Chambers with no authored data fall back to the legacy
    /// anchor-driven clear so existing levels keep working unchanged.
    /// </summary>
    public sealed class ChamberObjectiveTracker
    {
        private readonly LevelInfo info;
        private readonly HashSet<string> completed = new HashSet<string>();
        private readonly Dictionary<string, bool> states = new Dictionary<string, bool>();
        private readonly Dictionary<string, float> holdTimers = new Dictionary<string, float>();

        public event Action<string> OnObjectiveCompleted;
        public event Action<string> OnObjectiveRejected;

        public ChamberObjectiveTracker(LevelInfo info)
        {
            this.info = info;
        }

        public bool HasAuthoredObjectives
        {
            get
            {
                if (info == null) return false;
                if (info.Objectives != null && info.Objectives.Length > 0) return true;
                LevelInfo.ClearCondition rule = info.Clear;
                return (rule.requiredObjectiveIds != null && rule.requiredObjectiveIds.Length > 0) ||
                       (rule.simultaneousStates != null && rule.simultaneousStates.Length > 0);
            }
        }

        public void Tick(float deltaTime)
        {
            if (info == null) return;
            LevelInfo.ClearCondition rule = info.Clear;
            if (rule.simultaneousStates == null) return;
            for (int i = 0; i < rule.simultaneousStates.Length; i++)
            {
                LevelInfo.StatePredicate predicate = rule.simultaneousStates[i];
                if (predicate.maintainSeconds <= 0f) continue;
                bool active;
                if (!states.TryGetValue(predicate.id, out active) || !active)
                {
                    holdTimers[predicate.id] = 0f;
                    continue;
                }
                float held;
                holdTimers.TryGetValue(predicate.id, out held);
                holdTimers[predicate.id] = held + Mathf.Max(0f, deltaTime);
            }
        }

        public void MarkObjective(string id)
        {
            if (string.IsNullOrEmpty(id) || completed.Contains(id)) return;
            if (!PrerequisitesMet(id))
            {
                OnObjectiveRejected?.Invoke(id);
                return;
            }
            completed.Add(id);
            OnObjectiveCompleted?.Invoke(id);
        }

        public void SetWorldState(string id, bool active)
        {
            if (string.IsNullOrEmpty(id)) return;
            states[id] = active;
            if (!active && holdTimers.ContainsKey(id)) holdTimers[id] = 0f;
        }

        public bool CanClear(out string reason)
        {
            reason = string.Empty;
            if (info == null) return true;

            LevelInfo.ClearCondition rule = info.Clear;
            LevelInfo.SubObjective[] objectives = info.Objectives;
            bool hasRule = (rule.requiredObjectiveIds != null && rule.requiredObjectiveIds.Length > 0) ||
                           (rule.simultaneousStates != null && rule.simultaneousStates.Length > 0);
            if (!hasRule && (objectives == null || objectives.Length == 0)) return true;

            List<string> required = new List<string>();
            if (rule.requiredObjectiveIds != null && rule.requiredObjectiveIds.Length > 0)
            {
                required.AddRange(rule.requiredObjectiveIds);
            }
            else if (objectives != null)
            {
                for (int i = 0; i < objectives.Length; i++)
                    if (objectives[i].required) required.Add(objectives[i].id);
            }
            for (int i = 0; i < required.Count; i++)
            {
                if (!completed.Contains(required[i]))
                {
                    reason = "SYSTEM // OBJECTIVE PENDING: " + required[i];
                    return false;
                }
            }

            if (rule.simultaneousStates != null)
            {
                for (int i = 0; i < rule.simultaneousStates.Length; i++)
                {
                    LevelInfo.StatePredicate predicate = rule.simultaneousStates[i];
                    bool active;
                    if (!states.TryGetValue(predicate.id, out active) || !active)
                    {
                        reason = "SYSTEM // STATE PENDING: " + predicate.id;
                        return false;
                    }
                    if (predicate.maintainSeconds > 0f)
                    {
                        float held;
                        holdTimers.TryGetValue(predicate.id, out held);
                        if (held + 0.0001f < predicate.maintainSeconds)
                        {
                            reason = "SYSTEM // STATE NOT STABLE: " + predicate.id;
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private bool PrerequisitesMet(string id)
        {
            LevelInfo.ObjectiveDependency[] dependencies = info.ObjectiveDependencies;
            if (dependencies == null) return true;
            for (int i = 0; i < dependencies.Length; i++)
            {
                LevelInfo.ObjectiveDependency dependency = dependencies[i];
                if (dependency.objectiveId != id || dependency.prerequisites == null) continue;
                for (int j = 0; j < dependency.prerequisites.Length; j++)
                    if (!completed.Contains(dependency.prerequisites[j])) return false;
            }
            return true;
        }
    }
}
