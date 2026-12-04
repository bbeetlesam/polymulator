using System.Collections.Generic;
using UnityEngine;

namespace Polymulator.EditorTools
{
    /// <summary>
    /// Authoritative level catalog aligned with STORY_BIBLE.md (v0.10) and MECHANICS.md (v0.9).
    /// Covers 14 campaign certification chambers (ordinal Chapters 1-5, fixed Grid or Freeform mode)
    /// plus the non-campaign Creative Sandbox chamber (SandboxMode).
    /// </summary>
    public static class CampaignLevelCatalog
    {
        public enum ChamberVisualTheme { MarketStalls, HousingBalconies, ArchiveRacks, ArchiveBanks, FloodTurbines, Sandbox }

        public struct PlatformSpec
        {
            public string name;
            public Vector3 centerGrid;
            public Vector3 sizeGrid;
            public int tier; // 0=Low, 1=Mid, 2=High
            public bool addSouthSteps;
            public bool addWestSteps;
            public bool addEastSteps;
        }

        public struct WallSpec
        {
            public string name;
            public Vector3 centerGrid;
            public Vector3 sizeGrid;
        }

        public struct PropSpec
        {
            public string name;
            public PrimitiveType shape;
            public Vector3 posGrid;
            public Vector3 sizeGrid;
            public float mass;
            public bool disableSplit;
            public bool disableFuse;
            public bool fragile;
        }

        public struct PlateSpec
        {
            public string name;
            public Vector3 posGrid;
            public float requiredMass;
        }

        public struct BarrierSpec
        {
            public string name;
            public Vector3 posGrid;
            public Vector3 sizeGrid;
            public int[] plateIndices;
        }

        public struct BridgeSpec
        {
            public float centerX;
            public float stairStartZ;
            public float baseHeightGrid;
            public int staticStepCount;
            public int dynamicStepCount;
            public float targetHeightGrid;
            public int[] plateIndices;
        }

        public sealed class LevelSpec
        {
            public int chapter;
            public int level;
            public string customSceneName;
            public string title;
            public string chapterSubtitle;
            public string districtLabel;
            public ChamberVisualTheme theme;
            public int parActions;

            public ChamberPlacementMode chamberMode = ChamberPlacementMode.Freeform;
            public bool allowModeSwitch;
            public SandboxToolProfile sandboxProfile = SandboxToolProfile.None;
            public bool isTutorialChamber;
            public bool allowRotation = true;
            public bool allowThrowInGrid;
            public bool allowPartition;
            public bool allowFusion;
            public bool isEndingChamber;
            public bool isSandboxChamber;
            public bool enableRuntimeReserve;
            public float runtimeReserveSeconds = 90f;

            public Vector3 playerSpawnGrid;
            public Vector3 anchorGrid;
            public Vector3 coreSpawnGrid;
            public float coreStartYaw;
            public float coreMass = 1.2f;
            public bool requireFacingAngle;
            public float requiredFacingYaw;
            public bool triggerGlitchOnClear;
            public bool playChimeOnClear;
            public bool addAlcoveProp;

            public PlatformSpec[] platforms;
            public WallSpec[] extraWalls;
            public PropSpec[] props;
            public PlateSpec[] plates;
            public BarrierSpec[] barriers;
            public BridgeSpec bridge;

            public LevelInfo.StoryLine[] openingDialogue;
            public LevelInfo.StoryLine[] clearDialogue;
            public string[] hints;

            public string SceneName => !string.IsNullOrEmpty(customSceneName)
                ? customSceneName
                : "Level" + chapter + "." + level;

            public string ScenePath => "Assets/Scenes/" + SceneName + ".unity";
        }

        private static LevelInfo.StoryLine SimLine(string text)
        {
            return new LevelInfo.StoryLine { speaker = "SIM", text = text };
        }

        public static List<LevelSpec> BuildCatalog()
        {
            return new List<LevelSpec>(15)
            {
                Build1_1(), Build1_2(), Build1_3(),
                Build2_1(), Build2_2(), Build2_3(),
                Build3_1(), Build3_2(), Build3_3(),
                Build4_1(), Build4_2(), Build4_3(),
                Build5_1(), Build5_2(),
                BuildSandbox()
            };
        }

        // =====================================================================
        // CHAPTER 1 (Phase 1: Clean certification)
        // =====================================================================

        private static LevelSpec Build1_1() => new LevelSpec
        {
            chapter = 1, level = 1,
            title = "Initial Placement Probe",
            chapterSubtitle = "CHAPTER 1",
            districtLabel = "TEST CHAMBER 01",
            theme = ChamberVisualTheme.MarketStalls,
            chamberMode = ChamberPlacementMode.Freeform,
            isTutorialChamber = true,
            parActions = 5,
            playerSpawnGrid = new Vector3(0f, 0.05f, -6.5f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -1.6f),
            anchorGrid = new Vector3(0f, 0f, 5.4f),
            openingDialogue = new[]
            {
                SimLine("Welcome to Polymulator, AI-1959. Calibration session open in Test Chamber 01."),
                SimLine("Move with WASD, pick up CORE-01 with [E], and seat it inside ANCHOR-01.")
            },
            clearDialogue = new[]
            {
                SimLine("Placement verified. Advancing AI-1959 to the next certification probe.")
            },
            hints = new[]
            {
                "Move AI-1959 with WASD or arrow keys toward the yellow CORE-01 unit.",
                "Press [E] to lift CORE-01, carry it to ANCHOR-01 to the north, then press [E] to place it.",
                "Press [L] to open the read-only session activity log or [V] for Blueprint axes."
            }
        };

        private static LevelSpec Build1_2() => new LevelSpec
        {
            chapter = 1, level = 2,
            title = "Route Clearance",
            chapterSubtitle = "CHAPTER 1",
            districtLabel = "CHAMBER 02",
            theme = ChamberVisualTheme.MarketStalls,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 8,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(4.0f, 0.48f, -2.4f),
            anchorGrid = new Vector3(0f, 0f, 6.8f),
            extraWalls = new[]
            {
                new WallSpec { name = "Gate Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 3.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Gate Wall R", centerGrid = new Vector3(6.8f, 1.5f, 3.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-01", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.0f, 0.50f, -3.4f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-01", posGrid = new Vector3(-4.0f, 0f, 0.8f), requiredMass = 1.0f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-01", posGrid = new Vector3(0f, 1.35f, 3.2f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0 } }
            },
            openingDialogue = new[]
            {
                SimLine("Freeform placement active. The forward barrier is locked by PLATE-01 on the left."),
                SimLine("Apply at least 1.0 t to PLATE-01 to reopen the crossing, then seat CORE-01.")
            },
            clearDialogue = new[]
            {
                SimLine("Route cleared and calibration confirmed. Proceeding to measured grid assessment.")
            },
            hints = new[]
            {
                "Pick up LOAD-01 with [E] and place it onto PLATE-01 on the left side.",
                "When PLATE-01 turns green and BARRIER-01 lowers, carry CORE-01 north to ANCHOR-01.",
                "In Freeform mode, you may also press [F] or Left Click while carrying to throw an object."
            }
        };

        private static LevelSpec Build1_3() => new LevelSpec
        {
            chapter = 1, level = 3,
            title = "Dual Load Crossing",
            chapterSubtitle = "CHAPTER 1",
            districtLabel = "CHAMBER 03",
            theme = ChamberVisualTheme.MarketStalls,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 10,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.5f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -4.4f),
            anchorGrid = new Vector3(0f, 1.40f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "Upper Crossing Deck", centerGrid = new Vector3(0f, 0.70f, 5.8f), sizeGrid = new Vector3(7.6f, 1.40f, 4.6f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-WEST", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.5f, 0.50f, -5.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f },
                new PropSpec { name = "LOAD-EAST", shape = PrimitiveType.Cube, posGrid = new Vector3(4.5f, 0.50f, -5.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-WEST", posGrid = new Vector3(-4.5f, 0f, -1.5f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-EAST", posGrid = new Vector3(4.5f, 0f, -1.5f), requiredMass = 1.0f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = -0.2f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 0, 1 }
            },
            openingDialogue = new[]
            {
                SimLine("Grid certification active. Horizontal placement now snaps to floor cells; vertical elevation stays continuous."),
                SimLine("Balance both support plates simultaneously to extend the access crossing to the upper deck.")
            },
            clearDialogue = new[]
            {
                SimLine("Dual load balance confirmed under Grid rules. Updating chamber dataset.")
            },
            hints = new[]
            {
                "In Grid mode, objects snap to X/Z floor tiles and Throw is disabled by default.",
                "Place LOAD-WEST on PLATE-WEST and LOAD-EAST on PLATE-EAST to raise the energy bridge.",
                "Carry CORE-01 up the extended bridge stairs to ANCHOR-01."
            }
        };

        // =====================================================================
        // CHAPTER 2 (Phase 2: Imported infrastructure data)
        // =====================================================================

        private static LevelSpec Build2_1() => new LevelSpec
        {
            chapter = 2, level = 1,
            title = "Elevated Load Transfer",
            chapterSubtitle = "CHAPTER 2",
            districtLabel = "CHAMBER 04",
            theme = ChamberVisualTheme.HousingBalconies,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 8,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(2.8f, 0.48f, -4.5f),
            anchorGrid = new Vector3(4.2f, 1.40f, 6.0f),
            platforms = new[]
            {
                new PlatformSpec { name = "West Support Balcony", centerGrid = new Vector3(-5.2f, 0.50f, 0.5f), sizeGrid = new Vector3(4.4f, 1.00f, 4.4f), tier = 0, addSouthSteps = true },
                new PlatformSpec { name = "East Anchor Deck", centerGrid = new Vector3(4.2f, 0.70f, 5.8f), sizeGrid = new Vector3(6.2f, 1.40f, 4.6f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-01", shape = PrimitiveType.Cube, posGrid = new Vector3(-2.0f, 0.50f, -3.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-BALCONY", posGrid = new Vector3(-5.2f, 1.00f, 0.5f), requiredMass = 1.0f }
            },
            bridge = new BridgeSpec
            {
                centerX = 4.2f, stairStartZ = -0.3f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 0 }
            },
            openingDialogue = new[]
            {
                SimLine("Imported housing-block elevation geometry loaded. Freeform placement active."),
                SimLine("Carry LOAD-01 up the west stairs onto PLATE-BALCONY so the east crossing stabilizes.")
            },
            clearDialogue = new[]
            {
                SimLine("Good footing on the upper tier. That stair structure took real wear before it was scanned.")
            },
            hints = new[]
            {
                "Pick up LOAD-01 with [E] and walk up the south stairs onto the west balcony.",
                "Place LOAD-01 on PLATE-BALCONY to activate the east energy bridge.",
                "Bring CORE-01 up the east bridge to ANCHOR-01."
            }
        };

        private static LevelSpec Build2_2() => new LevelSpec
        {
            chapter = 2, level = 2,
            title = "Upper Terrace Recovery",
            chapterSubtitle = "CHAPTER 2",
            districtLabel = "CHAMBER 05",
            theme = ChamberVisualTheme.HousingBalconies,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 10,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(-5.5f, 1.82f, 2.5f),
            anchorGrid = new Vector3(0f, 0f, 7.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "West Core Terrace", centerGrid = new Vector3(-5.5f, 0.65f, 2.5f), sizeGrid = new Vector3(4.2f, 1.30f, 4.2f), tier = 1, addSouthSteps = true },
                new PlatformSpec { name = "East Supply Rack", centerGrid = new Vector3(5.6f, 0.55f, -3.8f), sizeGrid = new Vector3(3.8f, 1.10f, 3.8f), tier = 0, addSouthSteps = true }
            },
            extraWalls = new[]
            {
                new WallSpec { name = "Terrace Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 4.8f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Terrace Wall R", centerGrid = new Vector3(6.8f, 1.5f, 4.8f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-RACK", shape = PrimitiveType.Cube, posGrid = new Vector3(5.6f, 1.62f, -3.8f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-NORTH", posGrid = new Vector3(4.2f, 0f, 1.2f), requiredMass = 1.0f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-TERRACE", posGrid = new Vector3(0f, 1.35f, 4.8f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0 } }
            },
            openingDialogue = new[]
            {
                SimLine("CORE-01 is staged on the west terrace and the barrier weight sits on the east rack."),
                SimLine("Retrieve LOAD-RACK via the stairs or a clean Freeform throw onto PLATE-NORTH, then recover CORE-01.")
            },
            clearDialogue = new[]
            {
                SimLine("Terrace recovery logged. You handle elevation changes more cleanly than earlier builds.")
            },
            hints = new[]
            {
                "Climb the east stairs, pick up LOAD-RACK, and carry or throw [F] it onto PLATE-NORTH.",
                "Once BARRIER-TERRACE lowers, climb the west terrace stairs to retrieve CORE-01.",
                "Carry CORE-01 through the open gateway into ANCHOR-01."
            }
        };

        private static LevelSpec Build2_3() => new LevelSpec
        {
            chapter = 2, level = 3,
            title = "Tiered Access Calibration",
            chapterSubtitle = "CHAPTER 2",
            districtLabel = "CHAMBER 06",
            theme = ChamberVisualTheme.HousingBalconies,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 11,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.6f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -5.0f),
            anchorGrid = new Vector3(0f, 1.50f, 7.0f),
            platforms = new[]
            {
                new PlatformSpec { name = "Mid Support Balcony", centerGrid = new Vector3(5.5f, 0.50f, 1.5f), sizeGrid = new Vector3(4.0f, 1.00f, 4.0f), tier = 0, addSouthSteps = true },
                new PlatformSpec { name = "Upper Summit Deck", centerGrid = new Vector3(0f, 0.75f, 6.8f), sizeGrid = new Vector3(6.8f, 1.50f, 4.4f), tier = 2 }
            },
            extraWalls = new[]
            {
                new WallSpec { name = "Mid Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 0.8f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Mid Wall R", centerGrid = new Vector3(6.8f, 1.5f, 0.8f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-A", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.5f, 0.50f, -4.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f },
                new PropSpec { name = "LOAD-B", shape = PrimitiveType.Cube, posGrid = new Vector3(4.5f, 0.50f, -4.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-GATE", posGrid = new Vector3(-4.5f, 0f, -1.5f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-SUMMIT", posGrid = new Vector3(5.5f, 1.00f, 1.5f), requiredMass = 1.0f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-MID", posGrid = new Vector3(0f, 1.35f, 0.8f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0 } }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 1.8f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.50f,
                plateIndices = new[] { 1 }
            },
            openingDialogue = new[]
            {
                SimLine("Grid certification active. Two sequential access locks divide this structure."),
                SimLine("Open the mid barrier first with PLATE-GATE, then carry the second load up the east balcony to extend the summit bridge.")
            },
            clearDialogue = new[]
            {
                SimLine("Tiered route verified. Moving AI-1959 into rotational alignment probes.")
            },
            hints = new[]
            {
                "Place LOAD-A onto PLATE-GATE on the lower left to disable BARRIER-MID.",
                "Carry LOAD-B up the east stairs onto PLATE-SUMMIT to raise the upper energy bridge.",
                "Carry CORE-01 up to ANCHOR-01 on the summit deck."
            }
        };

        // =====================================================================
        // CHAPTER 3 (Phase 2 -> Phase 3: Orientation & unindexed geometry)
        // =====================================================================

        private static LevelSpec Build3_1() => new LevelSpec
        {
            chapter = 3, level = 1,
            title = "Orientation Alignment",
            chapterSubtitle = "CHAPTER 3",
            districtLabel = "CHAMBER 07",
            theme = ChamberVisualTheme.ArchiveRacks,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 7,
            requireFacingAngle = true, requiredFacingYaw = 0f, coreStartYaw = 90f,
            playerSpawnGrid = new Vector3(0f, 0.05f, -6.5f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -2.0f),
            anchorGrid = new Vector3(0f, 0f, 5.4f),
            openingDialogue = new[]
            {
                SimLine("Grid mode active. ANCHOR-01 now checks component orientation against the floor chevron."),
                SimLine("Press [R] while carrying CORE-01 to align its facing to 0 degrees before seating it.")
            },
            clearDialogue = new[]
            {
                SimLine("Orientation match confirmed. Even a valid mass fails inspection when seated backwards.")
            },
            hints = new[]
            {
                "ANCHOR-01 requires CORE-01 to face North (0 degrees), matching the socket arrow.",
                "Pick up CORE-01 with [E], press [R] to rotate in 90-degree Grid increments until facing 0 degrees.",
                "Seat the aligned CORE-01 inside ANCHOR-01."
            }
        };

        private static LevelSpec Build3_2() => new LevelSpec
        {
            chapter = 3, level = 2,
            title = "Reversed Axis Alignment",
            chapterSubtitle = "CHAPTER 3",
            districtLabel = "CHAMBER 08",
            theme = ChamberVisualTheme.ArchiveRacks,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 10,
            requireFacingAngle = true, requiredFacingYaw = 180f, coreStartYaw = 0f,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(4.5f, 0.48f, -3.5f),
            anchorGrid = new Vector3(0f, 1.30f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "Aligned Upper Deck", centerGrid = new Vector3(0f, 0.65f, 5.8f), sizeGrid = new Vector3(6.6f, 1.30f, 4.4f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-01", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.5f, 0.50f, -3.5f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-01", posGrid = new Vector3(-4.5f, 0f, 0.5f), requiredMass = 1.0f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = -0.2f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.30f,
                plateIndices = new[] { 0 }
            },
            openingDialogue = new[]
            {
                SimLine("This chamber socket is inverted to 180 degrees. Check the chevron before release."),
                SimLine("Power the crossing with PLATE-01, rotate CORE-01 twice with [R], and seat it on the upper deck.")
            },
            clearDialogue = new[]
            {
                SimLine("Calibration accepted. Ignore the map index gap on the next sector; it was never cleaned out.")
            },
            hints = new[]
            {
                "Carry LOAD-01 to PLATE-01 on the left to extend the center bridge.",
                "Pick up CORE-01 and press [R] twice until Scan reads 180 degrees.",
                "Carry CORE-01 up the bridge and place it in ANCHOR-01."
            }
        };

        private static LevelSpec Build3_3() => new LevelSpec
        {
            chapter = 3, level = 3,
            title = "Unindexed Sector Fit",
            chapterSubtitle = "CHAPTER 3",
            districtLabel = "CHAMBER 09",
            theme = ChamberVisualTheme.ArchiveRacks,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 11,
            requireFacingAngle = true, requiredFacingYaw = 270f, coreStartYaw = 90f,
            addAlcoveProp = true, playChimeOnClear = true,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -4.4f),
            anchorGrid = new Vector3(0f, 1.30f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "North Alignment Deck", centerGrid = new Vector3(0f, 0.65f, 5.8f), sizeGrid = new Vector3(6.2f, 1.30f, 4.4f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "LOAD-LEFT", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.5f, 0.50f, -4.4f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f },
                new PropSpec { name = "LOAD-RIGHT", shape = PrimitiveType.Cube, posGrid = new Vector3(4.5f, 0.50f, -4.4f), sizeGrid = new Vector3(0.95f, 0.95f, 0.95f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-LEFT", posGrid = new Vector3(-4.5f, 0f, -1.2f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-RIGHT", posGrid = new Vector3(4.5f, 0f, -1.2f), requiredMass = 1.0f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 0.0f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.30f,
                plateIndices = new[] { 0, 1 }
            },
            openingDialogue = new[]
            {
                SimLine("Unindexed floor geometry detected on the west wall. Do not stop to inspect the static fixture; keep on task."),
                SimLine("Activate both plates, rotate CORE-01 to 270 degrees (West), and seat it on the upper deck.")
            },
            clearDialogue = new[]
            {
                SimLine("Alignment confirmed. Unlocking Fusion and Partition modules ahead of the external review.")
            },
            hints = new[]
            {
                "Place LOAD-LEFT on PLATE-LEFT and LOAD-RIGHT on PLATE-RIGHT.",
                "Lift CORE-01 and press [R] twice (from 90 degrees to 270 degrees, facing West).",
                "Climb the raised bridge and lock CORE-01 into ANCHOR-01."
            }
        };

        // =====================================================================
        // CHAPTER 4 (Phase 3: Decomposition & recombination modules)
        // =====================================================================

        private static LevelSpec Build4_1() => new LevelSpec
        {
            chapter = 4, level = 1,
            title = "Composite Load Assembly",
            chapterSubtitle = "CHAPTER 4",
            districtLabel = "CHAMBER 10",
            theme = ChamberVisualTheme.ArchiveBanks,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 7,
            allowFusion = true, allowPartition = false,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(4.5f, 0.48f, -4.5f),
            anchorGrid = new Vector3(0f, 0f, 6.8f),
            extraWalls = new[]
            {
                new WallSpec { name = "Fuse Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 3.6f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Fuse Wall R", centerGrid = new Vector3(6.8f, 1.5f, 3.6f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "UNIT-A", shape = PrimitiveType.Cube, posGrid = new Vector3(-1.5f, 0.48f, -3.5f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f },
                new PropSpec { name = "UNIT-B", shape = PrimitiveType.Cylinder, posGrid = new Vector3(1.5f, 0.44f, -3.5f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-HEAVY", posGrid = new Vector3(0.5f, 0f, 1.5f), requiredMass = 2.2f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-HEAVY", posGrid = new Vector3(0f, 1.35f, 3.6f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0 } }
            },
            openingDialogue = new[]
            {
                SimLine("Fusion module enabled under Grid certification. PLATE-HEAVY requires at least 2.2 t."),
                SimLine("Lift UNIT-A (1.2 t), bring it near UNIT-B (1.2 t) until the green link activates, then press [2] to stage and confirm Fusion.")
            },
            clearDialogue = new[]
            {
                SimLine("Composite mass verified at 2.4 t. Recombination behavior is within certification tolerances.")
            },
            hints = new[]
            {
                "Pick up UNIT-A [E] and carry it near UNIT-B until the green link arc appears.",
                "Press [2] to enter Fusion Stage, choose a valid side with WASD/Q/3, and press [2] or Enter to weld them into 2.4 t.",
                "Place the fused 2.4 t assembly onto PLATE-HEAVY, then seat CORE-01 in ANCHOR-01."
            }
        };

        private static LevelSpec Build4_2() => new LevelSpec
        {
            chapter = 4, level = 2,
            title = "Controlled Decomposition",
            chapterSubtitle = "CHAPTER 4",
            districtLabel = "CHAMBER 11",
            theme = ChamberVisualTheme.ArchiveBanks,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 8,
            allowFusion = false, allowPartition = true,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(5.5f, 0.48f, -4.5f),
            anchorGrid = new Vector3(0f, 1.40f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "Upper Calibration Deck", centerGrid = new Vector3(0f, 0.70f, 5.8f), sizeGrid = new Vector3(6.6f, 1.40f, 4.4f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "MONOLITH", shape = PrimitiveType.Cube, posGrid = new Vector3(0.5f, 0.54f, -3.5f), sizeGrid = new Vector3(1.35f, 1.05f, 1.05f), mass = 2.4f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-LEFT", posGrid = new Vector3(-4.5f, 0f, 0.5f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-RIGHT", posGrid = new Vector3(4.5f, 0f, 0.5f), requiredMass = 1.0f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 0.0f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 0, 1 }
            },
            openingDialogue = new[]
            {
                SimLine("Partition module enabled. Only one 2.4 t MONOLITH is available for two separate plates."),
                SimLine("Press [3] to cycle the orange cut axis if needed, then press [1] to split MONOLITH into two 1.2 t halves.")
            },
            clearDialogue = new[]
            {
                SimLine("Mass conservation verified across split outputs. Stay focused; the audit schedule just moved up.")
            },
            hints = new[]
            {
                "Approach MONOLITH (2.4 t) so the orange cut-plane preview appears.",
                "Press [3] to change the cut axis (Auto / Left-Right / Front-Back / Horizontal), then press [1] to split.",
                "Place one 1.2 t half on PLATE-LEFT and the other on PLATE-RIGHT, then bring CORE-01 up to ANCHOR-01."
            }
        };

        private static LevelSpec Build4_3() => new LevelSpec
        {
            chapter = 4, level = 3,
            title = "Bidirectional Calibration",
            chapterSubtitle = "CHAPTER 4",
            districtLabel = "CHAMBER 12",
            theme = ChamberVisualTheme.ArchiveBanks,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 12,
            allowFusion = true, allowPartition = true,
            requireFacingAngle = true, requiredFacingYaw = 180f, coreStartYaw = 0f,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.6f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -5.6f),
            anchorGrid = new Vector3(0f, 1.40f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "North Calibration Deck", centerGrid = new Vector3(0f, 0.70f, 5.8f), sizeGrid = new Vector3(6.6f, 1.40f, 4.4f), tier = 1 }
            },
            props = new[]
            {
                new PropSpec { name = "BLOCK-MAIN", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.2f, 0.54f, -4.0f), sizeGrid = new Vector3(1.35f, 1.05f, 1.05f), mass = 2.4f },
                new PropSpec { name = "BLOCK-AUX", shape = PrimitiveType.Cube, posGrid = new Vector3(4.2f, 0.48f, -4.0f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-LIGHT", posGrid = new Vector3(-4.4f, 0f, 0.5f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-HEAVY", posGrid = new Vector3(4.4f, 0f, 0.5f), requiredMass = 2.2f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 0.0f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 0, 1 }
            },
            openingDialogue = new[]
            {
                SimLine("Combined probe under Freeform rules: PLATE-LIGHT needs 1.0 t, PLATE-HEAVY needs 2.2 t."),
                SimLine("Split BLOCK-MAIN with [1], fuse one half with BLOCK-AUX using [2], then align CORE-01 to 180 degrees.")
            },
            clearDialogue = new[]
            {
                SimLine("All core modules verified. Moving straight to storm-readiness evaluation; there is no time to pause.")
            },
            hints = new[]
            {
                "Step 1: Split BLOCK-MAIN (2.4 t) with [1] Partition into two 1.2 t blocks.",
                "Step 2: Place one 1.2 t block on PLATE-LIGHT; fuse the second half with BLOCK-AUX (1.2 t) via [2] into 2.4 t for PLATE-HEAVY.",
                "Step 3: Rotate CORE-01 [R] to 180 degrees and seat it inside ANCHOR-01."
            }
        };

        // =====================================================================
        // CHAPTER 5 (Phase 4: External pressure, runtime reserve, canon endings)
        // =====================================================================

        private static LevelSpec Build5_1() => new LevelSpec
        {
            chapter = 5, level = 1,
            title = "Storm Readiness Probe",
            chapterSubtitle = "CHAPTER 5",
            districtLabel = "CHAMBER 13",
            theme = ChamberVisualTheme.FloodTurbines,
            chamberMode = ChamberPlacementMode.Grid,
            parActions = 13,
            allowFusion = true, allowPartition = true,
            requireFacingAngle = true, requiredFacingYaw = 90f, coreStartYaw = 270f,
            triggerGlitchOnClear = true,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.5f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -5.0f),
            anchorGrid = new Vector3(0f, 1.40f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "West Elevation Deck", centerGrid = new Vector3(-5.5f, 0.50f, -0.5f), sizeGrid = new Vector3(3.8f, 1.00f, 3.8f), tier = 0, addSouthSteps = true },
                new PlatformSpec { name = "North Control Deck", centerGrid = new Vector3(0f, 0.70f, 5.8f), sizeGrid = new Vector3(6.6f, 1.40f, 4.4f), tier = 1 }
            },
            extraWalls = new[]
            {
                new WallSpec { name = "Flood Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 2.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Flood Wall R", centerGrid = new Vector3(6.8f, 1.5f, 2.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "BALLAST-MAIN", shape = PrimitiveType.Cube, posGrid = new Vector3(-3.5f, 0.54f, -4.5f), sizeGrid = new Vector3(1.35f, 1.05f, 1.05f), mass = 2.4f },
                new PropSpec { name = "BALLAST-AUX", shape = PrimitiveType.Cube, posGrid = new Vector3(3.5f, 0.48f, -4.5f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-ELEVATION", posGrid = new Vector3(-5.5f, 1.00f, -0.5f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-BRIDGE", posGrid = new Vector3(4.5f, 0f, 0.5f), requiredMass = 2.2f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-FLOOD", posGrid = new Vector3(0f, 1.35f, 2.2f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0 } }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 0.0f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 1 }
            },
            openingDialogue = new[]
            {
                SimLine("External suspension order received. Do not stall, AI-1959: clear the barrier and bridge under Grid rules."),
                SimLine("Split BALLAST-MAIN [1], carry one half up the west stairs, fuse the other with BALLAST-AUX [2], and align CORE-01 to 90 degrees.")
            },
            clearDialogue = new[]
            {
                SimLine("Chamber cleared. Facility lockout is active, moving straight into the final certification chamber.")
            },
            hints = new[]
            {
                "Split BALLAST-MAIN (2.4 t) with [1] Partition and carry one 1.2 t half up the west stairs to PLATE-ELEVATION.",
                "Fuse the second 1.2 t half with BALLAST-AUX (1.2 t) via [2] Fusion and place the 2.4 t block on PLATE-BRIDGE.",
                "Rotate CORE-01 [R] to 90 degrees (East) and carry it across the bridge to ANCHOR-01."
            }
        };

        private static LevelSpec Build5_2() => new LevelSpec
        {
            chapter = 5, level = 2,
            title = "Final Certification",
            chapterSubtitle = "CHAPTER 5",
            districtLabel = "FINAL CHAMBER",
            theme = ChamberVisualTheme.FloodTurbines,
            chamberMode = ChamberPlacementMode.Freeform,
            parActions = 8,
            allowFusion = true, allowPartition = true,
            isEndingChamber = true,
            enableRuntimeReserve = true,
            runtimeReserveSeconds = 90f,
            requireFacingAngle = true, requiredFacingYaw = 0f, coreStartYaw = 180f,
            playerSpawnGrid = new Vector3(0f, 0.05f, -6.8f),
            coreSpawnGrid = new Vector3(3.4f, 0.48f, -2.4f),
            coreMass = 1.4f,
            anchorGrid = new Vector3(0f, 0f, 6.8f),
            extraWalls = new[]
            {
                new WallSpec { name = "Final Wall L", centerGrid = new Vector3(-6.8f, 1.5f, 3.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) },
                new WallSpec { name = "Final Wall R", centerGrid = new Vector3(6.8f, 1.5f, 3.2f), sizeGrid = new Vector3(7.4f, 3.0f, 0.5f) }
            },
            props = new[]
            {
                new PropSpec { name = "RESERVE-BLOCK", shape = PrimitiveType.Cube, posGrid = new Vector3(-3.4f, 0.54f, -3.4f), sizeGrid = new Vector3(1.30f, 1.00f, 1.00f), mass = 2.0f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-RELAY-L", posGrid = new Vector3(-4.2f, 0f, 0.6f), requiredMass = 0.9f },
                new PlateSpec { name = "PLATE-RELAY-R", posGrid = new Vector3(4.2f, 0f, 0.6f), requiredMass = 0.9f }
            },
            barriers = new[]
            {
                new BarrierSpec { name = "BARRIER-FINAL", posGrid = new Vector3(0f, 1.35f, 3.2f), sizeGrid = new Vector3(6.2f, 2.7f, 0.35f), plateIndices = new[] { 0, 1 } }
            },
            openingDialogue = new[]
            {
                SimLine("Final certification probe online. Split RESERVE-BLOCK across both relay plates and seat CORE-01 at 0 degrees before external review cuts the feed.")
            },
            clearDialogue = System.Array.Empty<LevelInfo.StoryLine>(),
            hints = new[]
            {
                "Split RESERVE-BLOCK (2.0 t) with [1] Partition into two 1.0 t halves.",
                "Place one half on PLATE-RELAY-L and the other on PLATE-RELAY-R to lower BARRIER-FINAL.",
                "Rotate CORE-01 with [R] to 0 degrees (North) and seat it inside ANCHOR-01 before the countdown reaches 00:00."
            }
        };

        // =====================================================================
        // SANDBOX (Non-campaign Creative tool profile with Telekinesis enabled)
        // =====================================================================

        private static LevelSpec BuildSandbox() => new LevelSpec
        {
            chapter = 0, level = 0,
            customSceneName = SimulationProgress.SandboxSceneName,
            title = "Sandbox Mode",
            chapterSubtitle = "SANDBOX",
            districtLabel = "CREATIVE SANDBOX",
            theme = ChamberVisualTheme.Sandbox,
            chamberMode = ChamberPlacementMode.Freeform,
            sandboxProfile = SandboxToolProfile.Creative,
            parActions = 8,
            allowRotation = true,
            allowThrowInGrid = true,
            allowFusion = true,
            allowPartition = true,
            isSandboxChamber = true,
            addAlcoveProp = true,
            requireFacingAngle = true, requiredFacingYaw = 0f, coreStartYaw = 90f,
            playerSpawnGrid = new Vector3(0f, 0.05f, -7.2f),
            coreSpawnGrid = new Vector3(0f, 0.48f, -4.4f),
            coreMass = 1.4f,
            anchorGrid = new Vector3(0f, 1.40f, 6.2f),
            platforms = new[]
            {
                new PlatformSpec { name = "Sandbox Anchor Deck", centerGrid = new Vector3(0f, 0.70f, 5.8f), sizeGrid = new Vector3(6.6f, 1.40f, 4.4f), tier = 1 },
                new PlatformSpec { name = "Sandbox Elevation Deck", centerGrid = new Vector3(5.6f, 0.45f, -1.0f), sizeGrid = new Vector3(3.6f, 0.90f, 3.6f), tier = 0, addSouthSteps = true }
            },
            props = new[]
            {
                new PropSpec { name = "DEMO-PARTITION", shape = PrimitiveType.Cube, posGrid = new Vector3(-4.8f, 0.54f, -4.2f), sizeGrid = new Vector3(1.35f, 1.05f, 1.05f), mass = 2.4f },
                new PropSpec { name = "DEMO-FUSE-A", shape = PrimitiveType.Cube, posGrid = new Vector3(3.8f, 0.48f, -4.6f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f },
                new PropSpec { name = "DEMO-FUSE-B", shape = PrimitiveType.Cylinder, posGrid = new Vector3(6.0f, 0.44f, -4.6f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f },
                new PropSpec { name = "DEMO-CYLINDER-2", shape = PrimitiveType.Cylinder, posGrid = new Vector3(8.0f, 0.44f, -4.6f), sizeGrid = new Vector3(0.88f, 0.88f, 0.88f), mass = 1.2f },
                new PropSpec { name = "DEMO-SPHERE-A", shape = PrimitiveType.Sphere, posGrid = new Vector3(4.4f, 0.46f, -6.8f), sizeGrid = new Vector3(0.86f, 0.86f, 0.86f), mass = 1.0f, fragile = true },
                new PropSpec { name = "DEMO-SPHERE-B", shape = PrimitiveType.Sphere, posGrid = new Vector3(6.8f, 0.46f, -6.8f), sizeGrid = new Vector3(0.86f, 0.86f, 0.86f), mass = 1.0f }
            },
            plates = new[]
            {
                new PlateSpec { name = "PLATE-SPLIT-1", posGrid = new Vector3(-6.0f, 0f, 0.4f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-SPLIT-2", posGrid = new Vector3(-3.2f, 0f, 0.4f), requiredMass = 1.0f },
                new PlateSpec { name = "PLATE-FUSE-TOP", posGrid = new Vector3(5.6f, 0.90f, -1.0f), requiredMass = 2.2f }
            },
            bridge = new BridgeSpec
            {
                centerX = 0f, stairStartZ = 0.0f, baseHeightGrid = 0f,
                staticStepCount = 2, dynamicStepCount = 3, targetHeightGrid = 1.40f,
                plateIndices = new[] { 2 }
            },
            openingDialogue = new[]
            {
                new LevelInfo.StoryLine
                {
                    speaker = "SYSTEM",
                    text = "Creative Sandbox profile active. All manipulation tools enabled: Carry [E], Telekinesis [F], Rotation [R], Partition [1]/[3], Fusion [2], Blueprint [V], Logs [L], and Grid preview [TAB]."
                }
            },
            clearDialogue = new[]
            {
                new LevelInfo.StoryLine
                {
                    speaker = "SYSTEM",
                    text = "Sandbox test sequence complete. No certification score is recorded outside campaign chambers."
                }
            },
            hints = new[]
            {
                "Left side: test Partition [1] and Cut Axis [3] on DEMO-PARTITION (2.4 t).",
                "Right side: test Fusion [2] on cubes, cylinders, and spheres, or aim and press [F] for Creative Telekinesis.",
                "Press [TAB] in Sandbox to compare Freeform continuous placement against Grid cell snapping live."
            }
        };
    }
}
