using UnityEditor;
using UnityEngine;

namespace Polymulator.EditorTools
{
    [CustomEditor(typeof(InteractableObject))]
    [CanEditMultipleObjects]
    public sealed class InteractableObjectEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            InteractableObject obj = (InteractableObject)target;
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            bool isMovable = obj.canBePickedUp && rb != null;
            bool isCore = !string.IsNullOrEmpty(obj.displayName) &&
                          obj.displayName.StartsWith("CORE", System.StringComparison.OrdinalIgnoreCase);

            string roleLabel = isMovable
                ? "Movable Interactive Prop"
                : "Static / Non-Interactable Fixture";

            string weightReadout = rb != null ? rb.mass.ToString("0.0") + " t" : "STATIC";
            float yaw = Mathf.Repeat(Mathf.Round(obj.transform.eulerAngles.y), 360f);
            string fragilityReadout = obj.fragile ? "INTACT (Fragile)" : "STABLE";

            string abilities = BuildAbilitySummary(obj, isMovable);

            EditorGUILayout.HelpBox(
                "Object Role: " + roleLabel + "\n" +
                "Scan Preview: " + obj.displayName + " | WEIGHT " + weightReadout +
                " | FACING " + yaw.ToString("0") + " deg | FRAGILITY " + fragilityReadout + "\n" +
                "Capabilities: " + abilities,
                isMovable ? MessageType.Info : MessageType.None);

            if (obj.canBePickedUp && rb == null)
            {
                EditorGUILayout.HelpBox(
                    "Can Be Picked Up is enabled, but this GameObject has no Rigidbody. Add a Rigidbody or switch to the Static Decor preset.",
                    MessageType.Warning);
            }

            if (isCore && obj.fragile)
            {
                EditorGUILayout.HelpBox(
                    "CORE-01 is always non-fragile at runtime so the primary objective cannot be soft-locked.",
                    MessageType.Info);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Preset: Movable Prop"))
            {
                ApplyMovablePreset(targets);
            }
            if (GUILayout.Button("Preset: Static / Non-Interactable"))
            {
                ApplyStaticPreset(targets);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4f);
            DrawDefaultInspector();
        }

        private static string BuildAbilitySummary(InteractableObject obj, bool isMovable)
        {
            if (!isMovable) return "None (Scan reports STATIC)";
            var list = new System.Collections.Generic.List<string>(6);
            if (obj.canBePickedUp) list.Add("Carry [E]");
            if (obj.canRotate) list.Add("Rotate [R]");
            if (obj.canThrow) list.Add("Throw [F/LMB]");
            if (obj.canPartition) list.Add("Partition [1]");
            if (obj.canFuse) list.Add("Fusion [2]");
            if (obj.canTelekinesis) list.Add("Telekinesis [Sandbox]");
            return list.Count > 0 ? string.Join(", ", list) : "None";
        }

        private static void ApplyMovablePreset(Object[] selected)
        {
            for (int i = 0; i < selected.Length; i++)
            {
                InteractableObject io = selected[i] as InteractableObject;
                if (io == null) continue;

                Undo.RecordObject(io, "Set Movable Prop Preset");
                Undo.RecordObject(io.gameObject, "Unmark Static");

                io.gameObject.isStatic = false;
                io.canBePickedUp = true;
                io.canRotate = true;
                io.canThrow = true;
                io.canTelekinesis = true;
                io.canPartition = true;
                io.canFuse = true;

                Rigidbody body = io.GetComponent<Rigidbody>();
                if (body == null)
                {
                    body = Undo.AddComponent<Rigidbody>(io.gameObject);
                    body.mass = 1.2f;
                    body.linearDamping = 0.14f;
                    body.angularDamping = 0.08f;
                    body.interpolation = RigidbodyInterpolation.Interpolate;
                    body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                }
                else if (body.isKinematic)
                {
                    Undo.RecordObject(body, "Enable Dynamic Rigidbody");
                    body.isKinematic = false;
                }

                EditorUtility.SetDirty(io);
            }
        }

        private static void ApplyStaticPreset(Object[] selected)
        {
            for (int i = 0; i < selected.Length; i++)
            {
                InteractableObject io = selected[i] as InteractableObject;
                if (io == null) continue;

                Undo.RecordObject(io, "Set Static Decor Preset");
                io.canBePickedUp = false;
                io.canRotate = false;
                io.canThrow = false;
                io.canTelekinesis = false;
                io.canPartition = false;
                io.canFuse = false;
                io.fragile = false;

                Rigidbody body = io.GetComponent<Rigidbody>();
                if (body != null)
                {
                    Undo.RecordObject(body, "Set Kinematic Rigidbody");
                    body.isKinematic = true;
                }

                EditorUtility.SetDirty(io);
            }
        }
    }

    [CustomEditor(typeof(PartitionFusionController))]
    public sealed class PartitionFusionControllerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            PartitionFusionController ctrl = (PartitionFusionController)target;
            SerializedProperty cutAxisProp = serializedObject.FindProperty("cutAxisMode");

            int maxPieces = 1 << Mathf.Clamp(ctrl.maxPartitionDepth, 1, 3);
            string axisLabel = cutAxisProp != null
                ? ((PartitionAxisMode)cutAxisProp.enumValueIndex).ToString()
                : "Auto";

            EditorGUILayout.HelpBox(
                "Partition [1] / Cut Axis [3]:\n" +
                "  Cut Axis: " + axisLabel + " (Auto follows Rect facing; manual X / Z / Y)\n" +
                "  Max Partition Depth: " + ctrl.maxPartitionDepth + " (up to " + maxPieces + " pieces from 1 block)\n" +
                "  Minimum Split Mass: " + ctrl.minimumSplitMass.ToString("0.00") + " t | Minimum Half Extent: " +
                ctrl.minimumHalfExtent.ToString("0.00") + " GU\n\n" +
                "Fusion [2]:\n" +
                "  Pair Range: " + ctrl.fusionPairRange.ToString("0.0") + " GU | Max Compound Sub-Parts: 4\n" +
                "  Interactive Faces: Right (+X), Front (+Z), Left (-X), Back (-Z), Top (+Y)",
                MessageType.Info);

            if (cutAxisProp != null)
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Axis: Auto")) cutAxisProp.enumValueIndex = (int)PartitionAxisMode.Auto;
                if (GUILayout.Button("X (Left/Right)")) cutAxisProp.enumValueIndex = (int)PartitionAxisMode.LeftRight;
                if (GUILayout.Button("Z (Front/Back)")) cutAxisProp.enumValueIndex = (int)PartitionAxisMode.FrontBack;
                if (GUILayout.Button("Y (Top/Bottom)")) cutAxisProp.enumValueIndex = (int)PartitionAxisMode.Horizontal;
                EditorGUILayout.EndHorizontal();
                serializedObject.ApplyModifiedProperties();
            }

            EditorGUILayout.Space(4f);
            DrawDefaultInspector();
        }
    }

    [CustomEditor(typeof(SimulationModeController))]
    public sealed class SimulationModeControllerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty modeProp = serializedObject.FindProperty("placementMode");
            SerializedProperty allowSwitchProp = serializedObject.FindProperty("allowModeSwitch");
            SerializedProperty sandboxProp = serializedObject.FindProperty("isSandboxChamber");
            SerializedProperty profileProp = serializedObject.FindProperty("sandboxProfile");
            SerializedProperty overrideProp = serializedObject.FindProperty("overrideLevelAsset");
            SerializedProperty rotProp = serializedObject.FindProperty("allowRotation");
            SerializedProperty throwGridProp = serializedObject.FindProperty("allowThrowInGrid");
            SerializedProperty partProp = serializedObject.FindProperty("allowPartition");
            SerializedProperty fuseProp = serializedObject.FindProperty("allowFusion");

            ChamberPlacementMode mode = modeProp != null ? (ChamberPlacementMode)modeProp.enumValueIndex : ChamberPlacementMode.Freeform;
            bool canSwitch = allowSwitchProp == null || allowSwitchProp.boolValue;
            bool isSandbox = sandboxProp != null && sandboxProp.boolValue;
            bool isCreative = isSandbox && profileProp != null && (SandboxToolProfile)profileProp.enumValueIndex == SandboxToolProfile.Creative;
            bool overrideAsset = overrideProp != null && overrideProp.boolValue;

            bool allowRot = isCreative || (rotProp != null && rotProp.boolValue);
            bool allowThrow = mode == ChamberPlacementMode.Freeform || (throwGridProp != null && throwGridProp.boolValue);
            bool allowPart = isCreative || (partProp != null && partProp.boolValue);
            bool allowFuse = isCreative || (fuseProp != null && fuseProp.boolValue);
            bool allowTk = isCreative && mode == ChamberPlacementMode.Freeform;

            string sourceText = overrideAsset
                ? "Using Inspector overrides below (ignores LevelInfo asset)"
                : "Synced from Assets/Resources/Levels/<Scene>.asset on Play (tick Override Level Asset to test custom mode directly)";

            string placementDetail = mode == ChamberPlacementMode.Grid
                ? "Grid (X/Z snaps to 1x1 GU floor tiles, Y continuous, 90 deg rotation)"
                : "Freeform (continuous X/Y/Z placement, hold [R] for continuous spin)";

            EditorGUILayout.HelpBox(
                "Starting Mode: " + placementDetail + "\n" +
                "Live [TAB] Mode Switch: " + OnOff(canSwitch) + " | Sandbox Profile: " + (isCreative ? "Creative (Telekinesis in Freeform)" : "Campaign") + "\n" +
                "Active Gates: Carry [E]=ON | Rotate=" + OnOff(allowRot) + " | Throw=" + OnOff(allowThrow) +
                " | Partition=" + OnOff(allowPart) + " | Fusion=" + OnOff(allowFuse) + " | Telekinesis=" + OnOff(allowTk) + "\n" +
                "Config Source: " + sourceText,
                MessageType.Info);

            DrawDefaultInspector();
        }

        private static string OnOff(bool enabled) => enabled ? "ON" : "OFF";
    }

    [CustomEditor(typeof(LevelInfo))]
    public sealed class LevelInfoEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            LevelInfo info = (LevelInfo)target;
            string modeSummary = info.PlacementMode == ChamberPlacementMode.Grid
                ? "GRID (Fixed)"
                : "FREEFORM (Fixed)";
            if (info.IsSandboxChamber && info.SandboxProfile == SandboxToolProfile.Creative)
                modeSummary += " + CREATIVE SANDBOX";

            EditorGUILayout.HelpBox(
                "Chamber: " + info.name + " | Mode: " + modeSummary + "\n" +
                "Modules: Rotate=" + (info.AllowRotation ? "ON" : "OFF") +
                " | ThrowInGrid=" + (info.AllowThrowInGrid ? "ON" : "OFF") +
                " | Partition=" + (info.AllowPartition ? "ON" : "OFF") +
                " | Fusion=" + (info.AllowFusion ? "ON" : "OFF") + "\n" +
                "Runtime Reserve: " + (info.EnableRuntimeReserve ? info.RuntimeReserveSeconds.ToString("0") + "s countdown" : "Disabled"),
                MessageType.Info);

            DrawDefaultInspector();
        }
    }
}
