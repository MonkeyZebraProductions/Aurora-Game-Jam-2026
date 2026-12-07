// Builds the Aurora control-desk background scene from the Blender export.
// Everything this script creates or edits lives under Assets/3D Scene/.
// Menu: Tools > Aurora > Rebuild Control Desk Scene   (batch: -executeMethod AuroraControlDesk.ControlDeskSceneBuilder.BuildBatch)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AuroraControlDesk
{
    public static class ControlDeskSceneBuilder
    {
        const string Root = "Assets/3D Scene";
        const string ModelPath = Root + "/Models/Aurora Manager - Control Desk.fbx";
        const string RigPath = Root + "/Editor/scene_rig.json";
        const string MatDir = Root + "/Materials";
        const string TexDir = Root + "/Textures";
        const string PrefabPath = Root + "/Prefabs/ControlDesk.prefab";
        const string ProfilePath = Root + "/Settings/ControlDesk_VolumeProfile.asset";
        const string ScenePath = Root + "/Scenes/ControlDesk.unity";
        const string ShotPath = Root + "/Screenshots/ControlDesk_UnityRender.png";

        // ---- light tuning (Blender area-light watts -> URP intensity). Derived from inverse-square parity:
        // Cycles pixel = albedo * P / (pi^2 d_bu^2), URP pixel = albedo * I / d_m^2, d_m = 0.1 d_bu  =>  I = P * 0.01 / pi^2
        const float WattsToIntensity = 0.01f / (Mathf.PI * Mathf.PI);
        const float KeyGain = 0.8f, FillGain = 0.7f;
        static readonly Color AmbientSky = new Color(0.13f, 0.12f, 0.19f);
        static readonly Color AmbientEquator = new Color(0.11f, 0.09f, 0.13f);
        static readonly Color AmbientGround = new Color(0.08f, 0.06f, 0.08f);

        [System.Serializable] class V3 { public float x, y, z; }
        [System.Serializable] class CamData { public string name; public float[] pos, fwd, up, clip; public float lens, sensor_w, shift_x, shift_y, exposure; public int[] res; }
        [System.Serializable] class LightData { public string name, type, shape; public float energy, size, size_y; public float[] color, pos, fwd, up; }
        [System.Serializable] class MatData { public string name; public float[] base_, em; public float rough, metal, coat, ems; public string tex_base, tex_em; }
        [System.Serializable] class Link { public string child, parent; }
        [System.Serializable] class Rig { public Link[] hierarchy; public CamData camera; public LightData[] lights; public MatData[] materials; public float unit_to_m; public float[] world; public float world_strength; }

        [MenuItem("Tools/Aurora/Rebuild Control Desk (keep existing prefabs and scene)")]
        public static void BuildMenu() { Build(false, false); }

        [MenuItem("Tools/Aurora/Rebuild Control Desk (OVERWRITE prefabs and scene)")]
        public static void BuildMenuOverwrite()
        {
            if (EditorUtility.DisplayDialog("Overwrite Control Desk",
                "This regenerates every prefab under Assets/3D Scene/Prefabs and the ControlDesk scene.\nAny scripts, animators or effects you added to them will be lost.", "Overwrite", "Cancel"))
                Build(true, true);
        }

        public static void BuildBatch()
        {
            Build(true, true);
            RenderShot(ShotPath, 1920, 1080);
            EditorApplication.Exit(0);
        }

        // regenerate the modular prefabs only; the existing scene (and its hand-tuned lights) is kept and picks the prefab up by GUID
        public static void RestructureBatch()
        {
            Build(true, false);
            EditorSceneManager.OpenScene(ScenePath);
            RenderShot(ShotPath, 1920, 1080);
            EditorApplication.Exit(0);
        }

        public static void ShotBatch()
        {
            EditorSceneManager.OpenScene(ScenePath);
            RenderShot(ShotPath, 1920, 1080);
            EditorApplication.Exit(0);
        }

        static Vector3 ToUnity(float[] b, float s) => new Vector3(-b[0], b[2], -b[1]) * s;   // Blender Z-up RH -> Unity Y-up LH (FBX -Z fwd / Y up)
        static Color Gamma(float[] lin, float mul = 1f) => new Color(lin[0] * mul, lin[1] * mul, lin[2] * mul, 1f).gamma;

        static void EnsureFolders()
        {
            foreach (var f in new[] { "Models", "Materials", "Textures", "Prefabs", "Scenes", "Settings", "Screenshots", "Editor" })
                if (!AssetDatabase.IsValidFolder(Root + "/" + f)) AssetDatabase.CreateFolder(Root, f);
        }

        public static void Build(bool overwritePrefabs, bool overwriteScene)
        {
            EnsureFolders();
            var rig = JsonUtility.FromJson<Rig>(File.ReadAllText(RigPath).Replace("\"base\"", "\"base_\""));
            float s = rig.unit_to_m;

            // ---------- textures
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                var ti = (TextureImporter)AssetImporter.GetAtPath(p);
                ti.sRGBTexture = true; ti.mipmapEnabled = true; ti.wrapMode = TextureWrapMode.Clamp;
                ti.maxTextureSize = 4096; ti.textureCompression = TextureImporterCompression.CompressedHQ;
                ti.anisoLevel = 4; ti.SaveAndReimport();
            }

            // ---------- materials (URP Lit, one per Blender material, linear -> gamma colour conversion)
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var mats = new Dictionary<string, Material>();
            foreach (var md in rig.materials)
            {
                string file = MatDir + "/" + Safe(md.name) + ".mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(file);
                if (m == null) { m = new Material(lit); AssetDatabase.CreateAsset(m, file); }
                m.shader = lit;
                // Blender coat adds a glossy layer; URP Lit has none, so nudge smoothness up a little for coated enamels
                float smooth = Mathf.Clamp01(1f - md.rough + md.coat * 0.15f);
                m.SetFloat("_Smoothness", smooth);
                m.SetFloat("_Metallic", md.metal);
                m.SetFloat("_EnvironmentReflections", 1f);
                m.SetFloat("_SpecularHighlights", 1f);
                if (!string.IsNullOrEmpty(md.tex_base))
                {
                    var t = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + md.tex_base);
                    m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", Color.white);
                }
                else
                {
                    m.SetTexture("_BaseMap", null);
                    m.SetColor("_BaseColor", Gamma(md.base_));
                }
                bool emissive = md.ems > 0.001f || !string.IsNullOrEmpty(md.tex_em);
                if (emissive)
                {
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    if (!string.IsNullOrEmpty(md.tex_em))
                    {
                        m.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + md.tex_em));
                        m.SetColor("_EmissionColor", Color.white); // bake already contains colour * strength
                    }
                    else
                    {
                        var e = new Color(md.em[0] * md.ems, md.em[1] * md.ems, md.em[2] * md.ems, 1f);
                        m.SetColor("_EmissionColor", e); // HDR emission colour is stored linear
                    }
                }
                else
                {
                    m.DisableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", Color.black);
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                }
                EditorUtility.SetDirty(m);
                mats[md.name] = m;
            }
            AssetDatabase.SaveAssets();

            // ---------- FBX import settings + remap embedded material slots to the URP materials above
            var mi = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            mi.globalScale = 1f; mi.useFileScale = true; mi.bakeAxisConversion = false;
            mi.importCameras = false; mi.importLights = false; mi.importVisibility = false;
            mi.importBlendShapes = false; mi.importAnimation = false; mi.animationType = ModelImporterAnimationType.None;
            mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.None;
            mi.meshCompression = ModelImporterMeshCompression.Off; mi.optimizeMeshPolygons = true; mi.optimizeMeshVertices = true;
            mi.isReadable = false; mi.addCollider = false; mi.generateSecondaryUV = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            mi.SaveAndReimport();
            // FBX material slots arrive with '/', '|' etc. sanitised, so match by a normalised key and remap the exact embedded names
            var byKey = mats.ToDictionary(kv => Norm(kv.Key), kv => kv.Value);
            int remapped = 0;
            foreach (var em in AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Material>())
                if (byKey.TryGetValue(Norm(em.name), out var target)) { mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), em.name), target); remapped++; }
                else Debug.LogWarning("[ControlDesk] no URP material for FBX slot " + em.name);
            mi.SaveAndReimport();
            Debug.Log("[ControlDesk] remapped FBX materials: " + remapped);

            // ---------- prefabs (modular, nested). Existing prefabs are kept unless overwritePrefabs is set,
            // so hand-made changes (scripts, animators, VFX) survive a rebuild from the menu.
            BuildPrefabs(overwritePrefabs);

            // ---------- volume profile (new asset, project defaults untouched)
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile != null && !overwriteScene) { Debug.Log("[ControlDesk] volume profile kept"); }
            else {
            if (profile != null) AssetDatabase.DeleteAsset(ProfilePath);
            profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, ProfilePath);
            var tm = profile.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.None); // Blender "Standard" view transform
            var ca = profile.Add<ColorAdjustments>(true); ca.postExposure.Override(rig.camera.exposure + 0.0f);
            var bl = profile.Add<Bloom>(true); bl.threshold.Override(1.0f); bl.intensity.Override(0.35f); bl.scatter.Override(0.55f); bl.highQualityFiltering.Override(true);
            foreach (var c in profile.components) { c.name = c.GetType().Name; if (!AssetDatabase.IsSubAsset(c)) AssetDatabase.AddObjectToAsset(c, profile); }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            }

            // ---------- scene
            if (!overwriteScene && File.Exists(ScenePath)) { Debug.Log("[ControlDesk] scene kept (exists): " + ScenePath); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var desk = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            desk.name = "ControlDesk";

            // camera (Blender perspective camera, 37.73 mm on 36 mm horizontal sensor, vertical lens shift)
            var cd = rig.camera;
            var camGo = new GameObject("CAM | Operator view");
            camGo.tag = "MainCamera";
            camGo.transform.SetPositionAndRotation(ToUnity(cd.pos, s), Quaternion.LookRotation(ToUnity(cd.fwd, 1), ToUnity(cd.up, 1)));
            var cam = camGo.AddComponent<Camera>();
            float aspect = (float)cd.res[0] / cd.res[1];
            cam.usePhysicalProperties = true;
            cam.sensorSize = new Vector2(cd.sensor_w, cd.sensor_w / aspect);
            cam.gateFit = Camera.GateFitMode.Horizontal;
            cam.focalLength = cd.lens;
            cam.lensShift = new Vector2(cd.shift_x, cd.shift_y * aspect);   // Blender shift is relative to the larger (horizontal) side
            cam.nearClipPlane = 0.05f; cam.farClipPlane = 20f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Gamma(rig.world, 1f) * 0.24f;
            cam.allowHDR = true; cam.allowMSAA = true;
            var acd = camGo.AddComponent<UniversalAdditionalCameraData>();
            acd.renderPostProcessing = true;
            acd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            acd.antialiasingQuality = AntialiasingQuality.High;
            acd.renderShadows = true;

            // lights
            var lightRoot = new GameObject("Lighting");
            foreach (var ld in rig.lights)
            {
                var go = new GameObject(ld.name);
                go.transform.SetParent(lightRoot.transform, false);
                go.transform.SetPositionAndRotation(ToUnity(ld.pos, s), Quaternion.LookRotation(ToUnity(ld.fwd, 1), ToUnity(ld.up, 1)));
                var l = go.AddComponent<Light>();
                l.color = new Color(ld.color[0], ld.color[1], ld.color[2]).gamma;
                bool key = ld.name.Contains("apricot key");
                if (key)
                {
                    // key light becomes the main directional light: soft shadows, unlimited reach
                    l.type = LightType.Directional;
                    l.intensity = ld.energy * WattsToIntensity * KeyGain;
                    l.shadows = LightShadows.Soft; l.shadowStrength = 0.85f;
                    l.shadowBias = 0.02f; l.shadowNormalBias = 0.25f;
                }
                else
                {
                    // Blender area lights -> wide spot lights (area lights are realtime-unsupported in URP)
                    l.type = LightType.Spot;
                    l.spotAngle = 150f; l.innerSpotAngle = 60f;
                    l.range = 6f;
                    l.intensity = ld.energy * WattsToIntensity * FillGain;
                    if (ld.name.Contains("canopy")) l.intensity = 0.08f;   // hand-tuned in the editor by Angela (was ~0.48)
                    bool shadowed = ld.name.Contains("canopy") || ld.name.Contains("lavender");
                    l.shadows = shadowed ? LightShadows.Soft : LightShadows.None;
                    l.shadowStrength = 0.6f;
                }
                var uld = go.AddComponent<UniversalAdditionalLightData>();
                uld.softShadowQuality = SoftShadowQuality.High;
            }
            // practical glow of the crown luminaire & telltales (Blender gets this from emissive meshes via path tracing)
            AddPoint(lightRoot.transform, "Practical | crown lamp", desk.transform, "Crown | Instrument luminaire", new Vector3(0, -0.02f, 0.06f), new Color(1f, 0.72f, 0.42f), 0.02f, 0.8f);   // hand-tuned in the editor (was 0.35)

            // ambient: Blender world (0.24,0.23,0.33)*0.24 + path-traced bounce approximated by a trilight gradient
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = AmbientSky;
            RenderSettings.ambientEquatorColor = AmbientEquator;
            RenderSettings.ambientGroundColor = AmbientGround;
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.reflectionIntensity = 0.45f;
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            var sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var l in sun) if (l.type == LightType.Directional) RenderSettings.sun = l;

            // a reflection probe gives the enamels/alloys something cabin-coloured to reflect
            var probeGo = new GameObject("Reflection Probe | cabin");
            probeGo.transform.position = new Vector3(0f, 0.55f, 0.1f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime; probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = new Vector3(4f, 2.5f, 2f); probe.resolution = 256; probe.hdr = true;
            probe.boxProjection = true; probe.importance = 1; probe.clearFlags = ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = new Color(0.16f, 0.13f, 0.2f);

            var vol = new GameObject("Global Volume | ControlDesk");
            var v = vol.AddComponent<Volume>(); v.isGlobal = true; v.priority = 10; v.sharedProfile = profile;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[ControlDesk] scene built: " + ScenePath);
        }

        // ================================================================== modular prefabs
        const string PrefabDir = Root + "/Prefabs";
        const StaticEditorFlags EnvStatic = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic;
        // VFX anchor points measured in the Blender export (Unity world space, metres)
        static readonly Vector3 SteamPointWorld = new Vector3(-0.4594f, 0.3203f, 0.3756f);   // top of the coffee surface
        static readonly Vector3 OnAirPointWorld = new Vector3(0.5009f, 0.3641f, 0.2891f);    // radio ON-AIR lens

        static Dictionary<string, Transform> src;   // flat FBX children by name

        static GameObject NewRootAt(string name, Transform pose)
        {
            var go = new GameObject(name);
            if (pose) go.transform.SetPositionAndRotation(pose.position, pose.rotation);
            return go;
        }

        // copies one FBX mesh object (mesh + materials) as a plain child, at its exact world pose
        static GameObject MeshChild(string srcName, Transform parent, bool castShadows = true)
        {
            var s = src[srcName];
            var go = new GameObject(srcName);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(s.position, s.rotation);
            go.AddComponent<MeshFilter>().sharedMesh = s.GetComponent<MeshFilter>().sharedMesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = s.GetComponent<MeshRenderer>().sharedMaterials;
            r.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.receiveShadows = true; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
            return go;
        }

        static GameObject Anchor(string name, Transform parent, Vector3 worldPos, Quaternion? localRot = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.localRotation = localRot ?? Quaternion.identity;
            return go;
        }

        static void FitBox(GameObject holder, GameObject meshGo, float minThickness = 0.004f)
        {
            var mesh = meshGo.GetComponent<MeshFilter>().sharedMesh;
            var b = mesh.bounds;   // mesh-local; transform into holder space (holder == meshGo parent or itself)
            var toHolder = holder.transform.worldToLocalMatrix * meshGo.transform.localToWorldMatrix;
            var c = toHolder.MultiplyPoint3x4(b.center);
            var e = b.extents; var size = Vector3.zero;
            for (int i = 0; i < 3; i++) { var ax = Vector3.zero; ax[i] = 1; var w = toHolder.MultiplyVector(ax) * e[i]; size += new Vector3(Mathf.Abs(w.x), Mathf.Abs(w.y), Mathf.Abs(w.z)); }
            size *= 2f;
            for (int i = 0; i < 3; i++) size[i] = Mathf.Max(size[i], minThickness);
            var box = holder.AddComponent<BoxCollider>(); box.center = c; box.size = size;
        }

        // saves 'go' as a prefab at path with its root reset to the origin; returns the prefab asset
        static GameObject Save(GameObject go, string path, bool overwrite)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null && !overwrite) { Object.DestroyImmediate(go); return existing; }
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var asset = PrefabUtility.SaveAsPrefabAsset(go, path);   // same path => same GUID
            Object.DestroyImmediate(go);
            return asset;
        }

        // places a prefab instance under parent at the world pose of an FBX object
        static GameObject Place(GameObject prefab, Transform parent, Transform pose)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent, false);
            inst.transform.SetPositionAndRotation(pose.position, pose.rotation);
            return inst;
        }

        static void EnsureFolder(string parent, string name) { if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name); }

        static void BuildPrefabs(bool overwrite)
        {
            foreach (var f in new[] { "Environment", "Interactive", "Displays", "Props" }) EnsureFolder(PrefabDir, f);
            EnsureFolder(MatDir, "Screens");

            var model = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath));
            model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            src = model.GetComponentsInChildren<Transform>(true).Where(t => t.GetComponent<MeshFilter>()).ToDictionary(t => t.name, t => t);

            // --- Interactive: root = pivot (hinge / press origin), rotation 0 in the prefab.
            // Lever: rotate root around local X. Keys & PULSE: move root along local -Z (into the deck). Knob: rotate root around local Y.
            GameObject Interactive(string name, string meshName)
            {
                var root = NewRootAt(name, src[meshName]);
                var m = MeshChild(meshName, root.transform);
                FitBox(root, m);
                GameObjectUtility.SetStaticEditorFlags(root, (StaticEditorFlags)0); GameObjectUtility.SetStaticEditorFlags(m, (StaticEditorFlags)0);
                return Save(root, $"{PrefabDir}/Interactive/{name}.prefab", overwrite);
            }
            var lever = Interactive("FluxLever", "INPUT.Flux | lever");
            var keyUp = Interactive("FieldUpKey", "INPUT.FieldUp | keycap");
            var keyDown = Interactive("FieldDownKey", "INPUT.FieldDown | keycap");
            var pulse = Interactive("PulseButton", "INPUT.Pulse | red push cap");
            var knob = Interactive("TuningKnob", "INPUT.Receiver | tuning knob");

            // --- Console deck: the sloped panel (local +Z = deck normal) holding the four controls
            var deckRoot = NewRootAt("ConsoleDeck", src["Console | Deck"]);
            MeshChild("Console | Deck", deckRoot.transform);
            Place(lever, deckRoot.transform, src["INPUT.Flux | lever"]);
            Place(keyUp, deckRoot.transform, src["INPUT.FieldUp | keycap"]);
            Place(keyDown, deckRoot.transform, src["INPUT.FieldDown | keycap"]);
            Place(pulse, deckRoot.transform, src["INPUT.Pulse | red push cap"]);
            var deck = Save(deckRoot, $"{PrefabDir}/Interactive/ConsoleDeck.prefab", overwrite);

            // --- Displays: frame + screen (own material instance, collider, ScreenUI anchor facing the camera)
            GameObject Display(string name, string frameName, string screenName, string srcMatName)
            {
                var root = NewRootAt(name, src[frameName]);
                MeshChild(frameName, root.transform);
                var scr = MeshChild(screenName, root.transform, false);
                string matPath = $"{MatDir}/Screens/{name}_Screen.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null) { mat = new Material(AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{srcMatName}.mat")); AssetDatabase.CreateAsset(mat, matPath); }
                scr.GetComponent<MeshRenderer>().sharedMaterial = mat;
                FitBox(scr, scr);
                var mb = scr.GetComponent<MeshFilter>().sharedMesh.bounds;
                // a world-space Canvas placed under ScreenUI reads correctly from the operator camera (Canvas faces its -Z)
                var ui = Anchor("ScreenUI", scr.transform, scr.transform.TransformPoint(mb.center + new Vector3(0, 0, mb.extents.z + 0.002f)), Quaternion.Euler(0, 180, 0));
                return Save(root, $"{PrefabDir}/Displays/{name}.prefab", overwrite);
            }
            var mainScreen = Display("MainScreen", "Main monitor | frame", "DISPLAY.Main", "Main monitor - idle glass");
            var calScreen = Display("CalendarScreen", "Calendar monitor | frame", "DISPLAY.Calendar", "Calendar monitor - idle glass");

            // --- Props
            var mugRoot = NewRootAt("OrbitMug", src["Props | Orbit mug"]);
            MeshChild("Props | Orbit mug", mugRoot.transform);
            Anchor("SteamAnchor", mugRoot.transform, SteamPointWorld);
            var mug = Save(mugRoot, $"{PrefabDir}/Props/OrbitMug.prefab", overwrite);

            var radioRoot = NewRootAt("ShortwaveRadio", src["Props | Shortwave receiver"]);
            MeshChild("Props | Shortwave receiver", radioRoot.transform);
            Place(knob, radioRoot.transform, src["INPUT.Receiver | tuning knob"]);
            Anchor("OnAirLight", radioRoot.transform, OnAirPointWorld);
            var radio = Save(radioRoot, $"{PrefabDir}/Props/ShortwaveRadio.prefab", overwrite);

            var dockRoot = NewRootAt("StylusDock", src["Props | Stylus dock"]);
            MeshChild("Props | Stylus dock", dockRoot.transform);
            var dock = Save(dockRoot, $"{PrefabDir}/Props/StylusDock.prefab", overwrite);

            // --- Environment: the static cabin shell (only place with static flags)
            var shell = new GameObject("CabinShell");
            foreach (var n in new[] { "Cabin | Bulkhead", "Cabin | Port porthole", "Cabin | Starboard porthole", "Cabin | Service lines", "Crown | Instrument luminaire", "Desk | Work surface" })
                GameObjectUtility.SetStaticEditorFlags(MeshChild(n, shell.transform), EnvStatic);
            GameObjectUtility.SetStaticEditorFlags(shell, EnvStatic);
            var cabin = Save(shell, $"{PrefabDir}/Environment/CabinShell.prefab", overwrite);

            // --- ControlDesk: nests everything at the original poses
            var desk = new GameObject("ControlDesk");
            var cabinInst = (GameObject)PrefabUtility.InstantiatePrefab(cabin); cabinInst.transform.SetParent(desk.transform, false);
            Place(deck, desk.transform, src["Console | Deck"]);
            Place(mainScreen, desk.transform, src["Main monitor | frame"]);
            Place(calScreen, desk.transform, src["Calendar monitor | frame"]);
            var props = new GameObject("Props"); props.transform.SetParent(desk.transform, false);
            Place(mug, props.transform, src["Props | Orbit mug"]);
            Place(radio, props.transform, src["Props | Shortwave receiver"]);
            Place(dock, props.transform, src["Props | Stylus dock"]);
            Save(desk, PrefabPath, overwrite);

            Object.DestroyImmediate(model);
            src = null;
            AssetDatabase.SaveAssets();
        }

        static void AddPoint(Transform parent, string name, Transform deskRoot, string anchor, Vector3 offset, Color c, float intensity, float range)
        {
            Transform a = null;
            foreach (var t in deskRoot.GetComponentsInChildren<Transform>()) if (t.name == anchor) a = t;
            if (a == null) return;
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var r = a.GetComponent<Renderer>();
            go.transform.position = (r ? r.bounds.center : a.position) + offset;
            var l = go.AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.intensity = intensity; l.range = range; l.shadows = LightShadows.None;
            go.AddComponent<UniversalAdditionalLightData>();
        }

        static string Norm(string n) => new string(n.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        static string Safe(string n)
        {
            foreach (var ch in Path.GetInvalidFileNameChars()) n = n.Replace(ch, '-');
            return n.Replace(" | ", " - ").Replace(" / ", " - ").Replace(" • ", " - ").Replace("•", "-").Replace("|", "-");
        }

        public static void RenderShot(string path, int w, int h)
        {
            var cam = Camera.main ?? Object.FindFirstObjectByType<Camera>();
            foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None)) p.RenderProbe();
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            for (int i = 0; i < 3; i++) cam.Render();   // a few frames so probe/SSAO history settle
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = prev;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex); rt.Release();
            AssetDatabase.ImportAsset(path);
            // log bounds for scale verification
            var b = new Bounds(); bool init = false;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { if (!init) { b = r.bounds; init = true; } else b.Encapsulate(r.bounds); }
            Debug.Log($"[ControlDesk] screenshot {path}; scene bounds center {b.center} size {b.size}");
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                Debug.Log($"[ControlDesk] renderer {r.name} center {r.bounds.center} size {r.bounds.size} submeshes {r.sharedMaterials.Length} mats {string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "NULL"))}");
        }
    }
}
