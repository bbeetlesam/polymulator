using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Polymulator
{
    /// <summary>
    /// Plays the chamber arrival sequence: locks all gameplay and camera controls while Rect
    /// rises from below the spawn pad on a recessed Catppuccin Mocha hydraulic lift platform,
    /// then unlocks controls cleanly once docked flush with the chamber floor.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ChamberSpawnLiftIntro : MonoBehaviour
    {
        private enum Stage { WaitingForFade, Ascending, Settling, Finished }

        public static event Action OnSpawnIntroFinished;

        [Header("Spawn Lift Timing")]
        [Min(0.1f)] public float ascendDuration = 0.88f;
        [Min(0f)] public float settleDuration = 0.10f;
        [Min(0.5f)] public float hiddenDepthGrid = 1.24f;

        private CharacterController characterController;
        private RectVisualRig visualRig;
        private Vector3 spawnPosition;
        private Renderer[] rectRenderers;
        private bool[] rectInitialEnabled;
        private ShadowCastingMode[] rectInitialShadowModes;
        private bool rectRenderersVisible = true;
        private bool rectShadowsRestored = true;

        private GameObject liftAssemblyRoot;
        private Transform liftCarriage;
        private LineRenderer shaftRimRing;
        private Material shaftWellMaterial;
        private Material shaftRimMaterial;
        private Material carriageRimMaterial;

        private Stage stage;
        private float stageElapsed;
        private bool introArmed;
        private bool liftSoundPlayed;

        private float hiddenRectY;
        private float hiddenLiftTopY;
        private float dockedLiftTopY;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            OnSpawnIntroFinished = null;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            visualRig = GetComponent<RectVisualRig>();

            spawnPosition = transform.position;
            hiddenRectY = spawnPosition.y - GridSettings.ToWorld(hiddenDepthGrid);
            hiddenLiftTopY = spawnPosition.y - GridSettings.ToWorld(hiddenDepthGrid - 0.04f);
            dockedLiftTopY = spawnPosition.y + GridSettings.ToWorld(0.048f);

            CacheRectRenderers();
            BuildSpawnLiftAssembly();
            ArmIntroState();
        }

        private void ArmIntroState()
        {
            introArmed = true;
            stage = Stage.WaitingForFade;
            stageElapsed = 0f;
            liftSoundPlayed = false;

            SimulationInputLock.SetIntroLocked(true);

            if (characterController != null)
                characterController.enabled = false;

            transform.position = new Vector3(spawnPosition.x, hiddenRectY, spawnPosition.z);
            SetRectRenderersVisible(false);
            SetRectShadowsEnabled(false);

            if (liftCarriage != null)
            {
                liftCarriage.localPosition = new Vector3(0f, hiddenLiftTopY - spawnPosition.y, 0f);
                liftCarriage.gameObject.SetActive(false);
            }
            UpdateShaftRimVisual(0.25f);
        }

        private void Update()
        {
            if (!introArmed || stage == Stage.Finished) return;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            bool reduceMotion = SimulationSettings.ReduceMotion;

            switch (stage)
            {
                case Stage.WaitingForFade:
                    stageElapsed += dt;
                    bool curtainReady = !SceneTransition.IsActive ||
                                        (!SceneTransition.IsOpaqueOrFadingOut && SceneTransition.CurrentAlpha <= 0.65f);
                    float minDelay = reduceMotion ? 0.02f : 0.08f;
                    if ((curtainReady && stageElapsed >= minDelay) || stageElapsed >= 1.25f)
                    {
                        stage = Stage.Ascending;
                        stageElapsed = 0f;
                        BeginAscentEffects();
                    }
                    break;

                case Stage.Ascending:
                    {
                        float duration = reduceMotion ? 0.12f : Mathf.Max(0.15f, ascendDuration);
                        stageElapsed += dt;
                        float u = Mathf.Clamp01(stageElapsed / duration);
                        float eased = 1f - Mathf.Pow(1f - u, 3f);

                        float rectY = Mathf.Lerp(hiddenRectY, spawnPosition.y, eased);
                        float liftTopY = Mathf.Lerp(hiddenLiftTopY, dockedLiftTopY, eased);

                        transform.position = new Vector3(spawnPosition.x, rectY, spawnPosition.z);

                        bool rectEmerging = rectY + GridSettings.ToWorld(1.12f) >= spawnPosition.y + GridSettings.ToWorld(0.03f);
                        if (rectEmerging && !rectRenderersVisible)
                            SetRectRenderersVisible(true);

                        bool rectNearSurface = rectY >= spawnPosition.y - GridSettings.ToWorld(0.22f);
                        if (rectNearSurface && !rectShadowsRestored)
                            SetRectShadowsEnabled(true);

                        if (liftCarriage != null)
                        {
                            bool carriageVisible = liftTopY >= spawnPosition.y - GridSettings.ToWorld(0.18f);
                            if (carriageVisible && !liftCarriage.gameObject.activeSelf)
                                liftCarriage.gameObject.SetActive(true);
                            liftCarriage.localPosition = new Vector3(0f, liftTopY - spawnPosition.y, 0f);
                        }

                        float rimGlow = Mathf.Lerp(0.90f, 0.45f, eased);
                        UpdateShaftRimVisual(rimGlow);

                        if (u >= 1f)
                        {
                            DockLiftAtSurface();
                            if (reduceMotion || settleDuration <= 0.001f)
                            {
                                CompleteIntro();
                            }
                            else
                            {
                                stage = Stage.Settling;
                                stageElapsed = 0f;
                            }
                        }
                        break;
                    }

                case Stage.Settling:
                    {
                        stageElapsed += dt;
                        float t = Mathf.Clamp01(stageElapsed / Mathf.Max(0.02f, settleDuration));
                        UpdateShaftRimVisual(Mathf.Lerp(0.45f, 0f, t));
                        if (t >= 1f)
                            CompleteIntro();
                        break;
                    }
            }
        }

        private void BeginAscentEffects()
        {
            if (liftSoundPlayed) return;
            liftSoundPlayed = true;
            SimulationAudio.PlaySpawnLiftRise(spawnPosition);
            SimulationVFX.PlaySpawnAperture(spawnPosition, PaletteSettings.Sapphire);
            UpdateShaftRimVisual(0.90f);
        }

        private void DockLiftAtSurface()
        {
            transform.position = spawnPosition;
            SetRectRenderersVisible(true);
            SetRectShadowsEnabled(true);

            if (liftCarriage != null)
            {
                liftCarriage.gameObject.SetActive(true);
                liftCarriage.localPosition = new Vector3(0f, dockedLiftTopY - spawnPosition.y, 0f);
            }

            SimulationAudio.PlaySpawnLiftLock(spawnPosition);
            SimulationVFX.Ring(spawnPosition, PaletteSettings.Sapphire, 2.0f, 0.45f);
            SimulationVisualBridge.TriggerFloorRipple(spawnPosition, PaletteSettings.Sapphire, 5.2f, 0.85f, 0.55f);
            if (visualRig != null && !SimulationSettings.ReduceMotion)
                visualRig.TriggerSquash(0.08f);
        }

        private void CompleteIntro()
        {
            if (stage == Stage.Finished) return;
            stage = Stage.Finished;
            introArmed = false;

            transform.position = spawnPosition;
            SetRectRenderersVisible(true);
            SetRectShadowsEnabled(true);
            UpdateShaftRimVisual(0f);

            if (characterController != null)
                characterController.enabled = true;

            SimulationInputLock.SetIntroLocked(false);
            OnSpawnIntroFinished?.Invoke();
        }

        private void CacheRectRenderers()
        {
            rectRenderers = GetComponentsInChildren<Renderer>(true);
            rectInitialEnabled = new bool[rectRenderers.Length];
            rectInitialShadowModes = new ShadowCastingMode[rectRenderers.Length];
            for (int i = 0; i < rectRenderers.Length; i++)
            {
                if (rectRenderers[i] == null) continue;
                rectInitialEnabled[i] = rectRenderers[i].enabled;
                rectInitialShadowModes[i] = rectRenderers[i].shadowCastingMode;
            }
        }

        private void SetRectRenderersVisible(bool visible)
        {
            rectRenderersVisible = visible;
            if (rectRenderers == null) return;
            for (int i = 0; i < rectRenderers.Length; i++)
            {
                Renderer r = rectRenderers[i];
                if (r == null) continue;
                r.enabled = visible && rectInitialEnabled[i];
            }
        }

        private void SetRectShadowsEnabled(bool enabled)
        {
            rectShadowsRestored = enabled;
            if (rectRenderers == null) return;
            for (int i = 0; i < rectRenderers.Length; i++)
            {
                Renderer r = rectRenderers[i];
                if (r == null) continue;
                r.shadowCastingMode = enabled ? rectInitialShadowModes[i] : ShadowCastingMode.Off;
            }
        }

        private void BuildSpawnLiftAssembly()
        {
            liftAssemblyRoot = new GameObject("Spawn Lift Assembly");
            liftAssemblyRoot.transform.position = spawnPosition;

            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader == null) unlitShader = Shader.Find("Sprites/Default");

            Mesh octagonMesh = FindLoadedMesh("OctagonPrism");

            // Opaque dark Crust well disc creates a recessed shaft opening without punching a collider hole in the floor.
            shaftWellMaterial = CreateOpaqueUnlitMaterial(unlitShader, PaletteSettings.Crust);
            GameObject wellGo = CreateLiftCylinder(
                "Lift Shaft Well", liftAssemblyRoot.transform, octagonMesh,
                new Vector3(0f, 0.036f, 0f), new Vector3(1.88f, 0.012f, 1.88f),
                shaftWellMaterial, false, false);
            wellGo.layer = 0;

            GameObject carriageGo = new GameObject("Lift Carriage");
            carriageGo.transform.SetParent(liftAssemblyRoot.transform, false);
            liftCarriage = carriageGo.transform;

            Material deckMat = InteractableObject.GetSharedSurfaceMaterial(PaletteSettings.Surface1);
            carriageRimMaterial = CreateOpaqueUnlitMaterial(unlitShader, PaletteSettings.Sapphire);

            CreateLiftCylinder(
                "Lift Deck", liftCarriage, octagonMesh,
                new Vector3(0f, -0.040f, 0f), new Vector3(1.72f, 0.080f, 1.72f),
                deckMat, false, true);

            CreateLiftCylinder(
                "Lift Rim Collar", liftCarriage, octagonMesh,
                new Vector3(0f, -0.018f, 0f), new Vector3(1.78f, 0.024f, 1.78f),
                carriageRimMaterial, false, false);

            GameObject ringGo = new GameObject("Lift Shaft Rim");
            ringGo.transform.SetParent(liftAssemblyRoot.transform, false);
            shaftRimRing = ringGo.AddComponent<LineRenderer>();
            shaftRimRing.useWorldSpace = false;
            shaftRimRing.loop = true;
            shaftRimRing.positionCount = 36;
            shaftRimRing.startWidth = GridSettings.ToWorld(0.042f);
            shaftRimRing.endWidth = GridSettings.ToWorld(0.042f);
            shaftRimRing.shadowCastingMode = ShadowCastingMode.Off;
            shaftRimRing.receiveShadows = false;

            shaftRimMaterial = CreateTransparentUnlitMaterial(unlitShader, PaletteSettings.Sapphire, 0.85f);
            shaftRimRing.sharedMaterial = shaftRimMaterial;

            float radius = GridSettings.ToWorld(0.95f);
            float y = GridSettings.ToWorld(0.050f);
            for (int i = 0; i < 36; i++)
            {
                float angle = (i / 36f) * Mathf.PI * 2f;
                shaftRimRing.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius));
            }
        }

        private void UpdateShaftRimVisual(float alpha)
        {
            if (shaftRimRing == null || shaftRimMaterial == null) return;
            bool visible = alpha > 0.01f;
            shaftRimRing.enabled = visible;
            if (!visible) return;

            Color c = PaletteSettings.Sapphire * 1.15f;
            c.a = Mathf.Clamp01(alpha);
            shaftRimMaterial.SetColor("_BaseColor", c);
            shaftRimMaterial.SetColor("_Color", c);
        }

        private static GameObject CreateLiftCylinder(
            string name, Transform parent, Mesh preferredMesh,
            Vector3 localPosGrid, Vector3 localSizeGrid, Material mat,
            bool castShadows, bool receiveShadows)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosGrid * GridSettings.Unit;
            go.transform.localScale = new Vector3(localSizeGrid.x, localSizeGrid.y * 0.5f, localSizeGrid.z) * GridSettings.Unit;

            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);

            if (preferredMesh != null)
            {
                MeshFilter mf = go.GetComponent<MeshFilter>();
                if (mf != null) mf.sharedMesh = preferredMesh;
            }

            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                if (mat != null) r.sharedMaterial = mat;
                r.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                r.receiveShadows = receiveShadows;
            }
            return go;
        }

        private static Material CreateOpaqueUnlitMaterial(Shader shader, Color color)
        {
            Material mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 1f);
            color.a = 1f;
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            return mat;
        }

        private static Material CreateTransparentUnlitMaterial(Shader shader, Color color, float alpha)
        {
            Material mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", (float)CullMode.Off);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            color.a = alpha;
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            return mat;
        }

        private static Mesh FindLoadedMesh(string meshName)
        {
            Mesh[] all = Resources.FindObjectsOfTypeAll<Mesh>();
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].name == meshName) return all[i];
            }
            return null;
        }

        private void OnDisable()
        {
            if (introArmed)
            {
                introArmed = false;
                SimulationInputLock.SetIntroLocked(false);
                if (characterController != null) characterController.enabled = true;
            }
        }

        private void OnDestroy()
        {
            if (introArmed)
            {
                introArmed = false;
                SimulationInputLock.SetIntroLocked(false);
            }
            if (liftAssemblyRoot != null) Destroy(liftAssemblyRoot);
            if (shaftWellMaterial != null) Destroy(shaftWellMaterial);
            if (shaftRimMaterial != null) Destroy(shaftRimMaterial);
            if (carriageRimMaterial != null) Destroy(carriageRimMaterial);
        }
    }
}
