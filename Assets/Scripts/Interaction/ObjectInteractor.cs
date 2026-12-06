using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Polymulator
{
    /// <summary>
    /// Handles direct pickup/drop/rotate/throw interactions in both Freeform and Grid campaign modes,
    /// plus optional Telekinesis tethering [F] exclusively when the Sandbox Creative profile is active.
    /// </summary>
    public class ObjectInteractor : MonoBehaviour
    {
        [Header("Detection (grid units)")]
        [Tooltip("Direct interaction radius for pickup and inspection (logical grid units).")]
        public float interactionRange = 1.6f;
        [Tooltip("Extended detection range for Creative Sandbox telekinesis (logical grid units).")]
        public float flexibleRange = 7.5f;
        public float maxFacingAngle = 55f;
        public Transform interactionOrigin;
        public LayerMask detectionMask = ~0;

        [Header("References")]
        public ObjectCarryController carryController;
        public TelekinesisController telekinesisController;
        public SimulationModeController modeController;
        public PartitionFusionController partitionFusionController;

        private readonly Collider[] overlapBuffer = new Collider[64];
        private readonly List<InteractableObject> seenCandidates = new List<InteractableObject>(16);
        private InteractableObject currentTarget;
        private float worldInteractionRange;
        private float worldFlexibleRange;

        public InteractableObject CurrentTarget => currentTarget;
        public bool HasTarget => currentTarget != null;
        public bool TargetCanBePickedUp
        {
            get
            {
                if (currentTarget == null || !currentTarget.CanBePickedUp) return false;
                if (carryController != null && carryController.IsCarrying) return false;
                if (telekinesisController != null && telekinesisController.HasTether) return false;
                return true;
            }
        }
        public string TargetName => currentTarget != null ? currentTarget.displayName : string.Empty;
        public float WorldInteractionRange => CanUseTelekinesis ? worldFlexibleRange : worldInteractionRange;
        private bool CanUseTelekinesis => modeController != null && modeController.CanUseTelekinesis;

        private void Awake()
        {
            if (carryController == null) carryController = GetComponent<ObjectCarryController>();
            if (telekinesisController == null) telekinesisController = GetComponent<TelekinesisController>();
            if (modeController == null) modeController = GetComponent<SimulationModeController>();
            if (partitionFusionController == null) partitionFusionController = GetComponent<PartitionFusionController>();
            if (interactionOrigin == null) interactionOrigin = transform;
            worldInteractionRange = GridSettings.ToWorld(interactionRange);
            worldFlexibleRange = GridSettings.ToWorld(flexibleRange);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            if (SimulationInputLock.IsGameplayBlocked)
            {
                SetTarget(null);
                return;
            }
            if (partitionFusionController != null &&
                (partitionFusionController.IsFusionStaging || partitionFusionController.ConsumedCancelOrConfirmThisFrame))
            {
                SetTarget(null);
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            bool pointerOverHud = SimulationHUDController.IsPointerOverInteractiveUI;
            bool interactPressed = keyboard != null && keyboard.eKey.wasPressedThisFrame;
            bool leftClickPressed = !pointerOverHud && mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool specialPressed = keyboard != null && keyboard.fKey.wasPressedThisFrame;

            if (telekinesisController != null && telekinesisController.HasTether)
            {
                SetTarget(null);
                if (interactPressed || leftClickPressed)
                    telekinesisController.Release(false);
                return;
            }

            if (carryController != null && carryController.IsCarrying)
            {
                HandleCarryingInput(interactPressed, leftClickPressed, specialPressed, keyboard, mouse);
                return;
            }

            HandleIdleTargetSelection(interactPressed, specialPressed, leftClickPressed);
        }

        private void HandleCarryingInput(bool interactPressed, bool leftClickPressed, bool specialPressed,
            Keyboard keyboard, Mouse mouse)
        {
            SetTarget(null);

            bool isGrid = modeController != null && modeController.IsGridMode;
            bool allowRotate = modeController == null || modeController.CanUseRotation;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                if (allowRotate)
                    carryController.TryRotateStep(90f);
                else
                    NotifyRejected(L.T("ui.mode.rotation_locked"));
            }
            else if (!isGrid && allowRotate && keyboard != null && keyboard.rKey.isPressed)
            {
                carryController.ApplyContinuousRotation(Time.deltaTime);
            }

            if (specialPressed || leftClickPressed)
            {
                bool allowThrow = modeController == null || modeController.CanUseThrow;
                if (allowThrow)
                {
                    carryController.TryThrow();
                }
                else
                {
                    NotifyRejected(L.T("ui.mode.throw_disabled_grid"));
                }
                return;
            }

            float reachDelta = 0f;
            if (mouse != null)
            {
                float scrollY = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scrollY) > 0.01f) reachDelta += Mathf.Sign(scrollY) * 0.2f;
            }
            if (keyboard != null)
            {
                if (keyboard.qKey.wasPressedThisFrame) reachDelta += 0.25f;
                if (keyboard.zKey.wasPressedThisFrame) reachDelta -= 0.25f;
            }
            if (Mathf.Abs(reachDelta) > 0.001f)
                carryController.AdjustDropReach(reachDelta);

            if (interactPressed) carryController.BeginDrop();
        }

        private void HandleIdleTargetSelection(bool interactPressed, bool telekinesisPressed, bool leftClickPressed)
        {
            InteractableObject directTarget = FindBestDirectTarget();
            InteractableObject tetherCandidate = CanUseTelekinesis ? FindBestTelekinesisTarget() : null;
            InteractableObject displayedTarget = directTarget != null ? directTarget : tetherCandidate;
            SetTarget(displayedTarget);

            if (interactPressed && directTarget != null && carryController != null)
            {
                if (directTarget.CanBePickedUp)
                {
                    if (carryController.TryPickup(directTarget)) SetTarget(null);
                }
                else
                {
                    SimulationVFX.Ring(directTarget.transform.position, PaletteSettings.Peach, 1.5f, 0.35f);
                    modeController?.NotifyBanner(L.T("ui.object.static_anchor", directTarget.displayName), PaletteSettings.Peach);
                }
                return;
            }

            if (CanUseTelekinesis && (telekinesisPressed || (leftClickPressed && directTarget == null)) &&
                tetherCandidate != null && telekinesisController != null)
            {
                if (tetherCandidate.CanBePickedUp && tetherCandidate.canTelekinesis)
                {
                    if (telekinesisController.TryLockTarget(tetherCandidate)) SetTarget(null);
                }
                else
                {
                    SimulationVFX.Ring(tetherCandidate.transform.position, PaletteSettings.Peach, 1.5f, 0.35f);
                    modeController?.NotifyBanner(L.T("ui.object.cannot_tether", tetherCandidate.displayName), PaletteSettings.Peach);
                }
            }
        }

        private void NotifyRejected(string message)
        {
            SimulationAudio.PlayAnchorReject(transform.position);
            modeController?.NotifyBanner(message, PaletteSettings.Peach);
        }

        private InteractableObject FindBestDirectTarget()
        {
            if (interactionOrigin == null) return null;

            seenCandidates.Clear();
            int count = Physics.OverlapSphereNonAlloc(interactionOrigin.position, worldInteractionRange,
                overlapBuffer, detectionMask, QueryTriggerInteraction.Ignore);

            InteractableObject best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider candidateCollider = overlapBuffer[i];
                if (candidateCollider == null) continue;

                InteractableObject candidate = candidateCollider.GetComponentInParent<InteractableObject>();
                if (candidate == null || !candidate.isActiveAndEnabled) continue;
                if (carryController != null && candidate == carryController.CarriedObject) continue;
                if (seenCandidates.Contains(candidate)) continue;
                seenCandidates.Add(candidate);

                Vector3 toCandidate = candidate.transform.position - transform.position;
                toCandidate.y = 0f;
                if (toCandidate.sqrMagnitude < 0.0001f) continue;

                float angle = Vector3.Angle(transform.forward, toCandidate.normalized);
                if (angle > maxFacingAngle) continue;

                Vector3 targetPoint = candidate.transform.position;
                if (!HasLineOfSight(interactionOrigin.position, targetPoint, candidate)) continue;

                float distance = Vector3.Distance(transform.position, targetPoint);
                float score = distance + angle * 0.02f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }
            return best;
        }

        private InteractableObject FindBestTelekinesisTarget()
        {
            Mouse mouse = Mouse.current;
            Camera cam = Camera.main;
            if (mouse != null && cam != null)
            {
                Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
                if (Physics.Raycast(ray, out RaycastHit hit, 250f, detectionMask, QueryTriggerInteraction.Ignore))
                {
                    InteractableObject aimed = hit.collider.GetComponentInParent<InteractableObject>();
                    if (aimed != null && aimed.isActiveAndEnabled &&
                        Vector3.Distance(transform.position, aimed.transform.position) <= worldFlexibleRange)
                    {
                        return aimed;
                    }
                }
            }

            if (interactionOrigin == null) return null;

            seenCandidates.Clear();
            int count = Physics.OverlapSphereNonAlloc(interactionOrigin.position, worldFlexibleRange,
                overlapBuffer, detectionMask, QueryTriggerInteraction.Ignore);

            InteractableObject best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider col = overlapBuffer[i];
                if (col == null) continue;

                InteractableObject candidate = col.GetComponentInParent<InteractableObject>();
                if (candidate == null || !candidate.isActiveAndEnabled || !candidate.CanBePickedUp) continue;
                if (seenCandidates.Contains(candidate)) continue;
                seenCandidates.Add(candidate);

                Vector3 toCandidate = candidate.transform.position - transform.position;
                toCandidate.y = 0f;
                if (toCandidate.sqrMagnitude < 0.0001f) continue;

                float angle = Vector3.Angle(transform.forward, toCandidate.normalized);
                if (angle > 95f) continue;

                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                float score = distance + angle * 0.025f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }
            return best;
        }

        private bool HasLineOfSight(Vector3 origin, Vector3 targetPoint, InteractableObject candidate)
        {
            RaycastHit hit;
            if (!Physics.Linecast(origin, targetPoint, out hit, detectionMask, QueryTriggerInteraction.Ignore))
                return true;

            InteractableObject hitObject = hit.collider.GetComponentInParent<InteractableObject>();
            return hitObject == candidate;
        }

        private void SetTarget(InteractableObject nextTarget)
        {
            if (currentTarget == nextTarget) return;

            if (currentTarget != null) currentTarget.SetHighlight(false, false);
            currentTarget = nextTarget;
            if (currentTarget != null) currentTarget.SetHighlight(true, currentTarget.CanBePickedUp);
        }

        private void OnDisable()
        {
            if (currentTarget != null)
            {
                currentTarget.SetHighlight(false, false);
                currentTarget = null;
            }
        }
    }
}
