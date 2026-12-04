using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class WhiteStillMapGenerator
{
    const float S = 0.02f;
    const float WallThick = 0.32f;
    const float WallH = 4.0f;
    const float UpperH = 3.2f;
    const float FloorWallH = 2.9f;

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Transform wallsT, floorsT, trackT, propsT, itemsT, actorsT;

    [MenuItem("Tools/Generate Station1 & Station2 Maps (From SVG)")]
    public static void GenerateMaps()
    {
        bool ok = EditorUtility.DisplayDialog(
            "Генерація мап Station1 та Station2",
            "Будуть створені/оновлені сцени за твоїми SVG-схемами:\n\n" +
            "• Assets/Scenes/Station1.unity (2-га локація: Міст, два яруси, стрілка + паливо)\n" +
            "• Assets/Scenes/Station2.unity (Фінал: Аварія поїзда, пошук ключа, зал Куратора й Ліри)\n\n" +
            "Сцена Train_Hub (1-ша локація) НЕ буде змінена!",
            "Згенерувати Station1 і Station2",
            "Скасувати");

        if (!ok) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        mats.Clear();
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Material");
        EnsureFolder("Assets/Material", "Stations");

        BuildStation1_Bridge();
        BuildStation2_Finale();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string hub = "Assets/Scenes/Train_Hub.unity";
        if (System.IO.File.Exists(hub))
            EditorSceneManager.OpenScene(hub);

        EditorUtility.DisplayDialog("Готово!",
            "Мапи Station1 (2-га локація) та Station2 (фінал) успішно згенеровані за SVG-схемами та додані в Build Settings!\n\n" +
            "Перевір у Train_Hub, що важіль відправлення веде на сцену 'Station1'.",
            "Чудово");
    }

    // =========================================================================
    //  STATION 1 (2-ГА ЛОКАЦІЯ — ЗА СХЕМАМИ level_02_floor_1.svg + level_02_floor_2.svg)
    // =========================================================================
    static void BuildStation1_Bridge()
    {
        string sceneName = "Station1";
        BeginScene("S1_Bridge", new Color(0.18f, 0.19f, 0.21f), new Color(0.48f, 0.49f, 0.52f), 0.02f, 0.75f);

        Material floorMat = Mat("Floor_Light", new Color(0.50f, 0.51f, 0.53f));
        Material wallMat = Mat("Wall_Gray", new Color(0.28f, 0.30f, 0.33f));
        Material coverMat = Mat("Cover_Rust", new Color(0.42f, 0.25f, 0.18f));
        Material upperMat = Mat("Floor_Upper", new Color(0.41f, 0.43f, 0.46f));
        Material railMat = Mat("Railing", new Color(0.56f, 0.56f, 0.60f));

        // Ярус 1 (level_02_floor_1.svg)
        Slab("Room_Line", 100, 550, 1750, 200, 0.05f, 0.05f, floorMat, false);
        Slab("Room_Corridor_North", 800, 400, 850, 150, 0.05f, 0.05f, floorMat, false);
        Slab("Room_West_Storage", 350, 750, 450, 350, 0.05f, 0.05f, floorMat, false);
        Slab("Room_South_Hall", 800, 750, 1000, 150, 0.05f, 0.05f, floorMat, false);

        Walls(StationLayouts.L2F1Walls, 0f, FloorWallH, wallMat, "F1_Wall");
        Walls(StationLayouts.L2Barrier, 0f, 3.0f, Mat("Barrier", new Color(0.55f, 0.14f, 0.12f)), "TrackBarrier");

        for (int i = 0; i < StationLayouts.L2Track.Length; i++)
            Track(StationLayouts.L2Track[i], "Track");

        // Поїзд на колії
        TrainBlock(400, 600, 250, 100, "Train_Bridge", 0f);

        // Ярус 2 (level_02_floor_2.svg)
        Slab("F2_Strip_North", 1650, 250, 450, 50, UpperH, 0.3f, upperMat, true);
        Slab("F2_RightOfStairsA", 1850, 300, 250, 250, UpperH, 0.3f, upperMat, true);
        Slab("F2_ControlRoom", 1650, 550, 450, 350, UpperH, 0.3f, upperMat, true);
        Slab("F2_RightOfStairsB", 1900, 900, 200, 250, UpperH, 0.3f, upperMat, true);
        Slab("F2_LandingSouth", 1650, 1100, 250, 50, UpperH, 0.3f, upperMat, true);

        // Сходи на 2-й поверх (Stairs A та Stairs B)
        Ramp("Stairs_North_A", P(1650, 425, 0f), P(1850, 425, UpperH), 4.8f, floorMat);
        Ramp("Stairs_South_B", P(1775, 900, 0f), P(1775, 1100, UpperH), 4.8f, floorMat);

        Walls(StationLayouts.L2F2Walls, UpperH, 3.0f, wallMat, "F2_Wall");

        // Огородження сходових прорізів на 2-му поверсі
        Wall(1650, 300, 1850, 300, UpperH, 1.0f, railMat, "Rail_StairsA");
        Wall(1650, 900, 1900, 900, UpperH, 1.0f, railMat, "Rail_StairsB_N");
        Wall(1900, 900, 1900, 1100, UpperH, 1.0f, railMat, "Rail_StairsB_E");

        Pillar(1670, 270);
        Pillar(2075, 275);
        Pillar(2075, 650);
        Pillar(2075, 1125);
        Pillar(1975, 1125);

        // Укриття в диспетчерській (2-й поверх, заштрихований прямокутник на level_02_floor_2.svg)
        Cover("Cover_ControlRoom_F2", 1850, 600, 200, 100, UpperH, 1.3f, coverMat);

        BakeNavMesh(sceneName);

        // Спавн гравця біля поїзда (фіолетова капсула на level_02_floor_1.svg)
        Transform spawn = Spawn(200, 650, 0f, 90f);
        GameObject setup = new GameObject("SceneSetup");
        PlayerSpawner spawner = setup.AddComponent<PlayerSpawner>();
        spawner.spawnPoint = spawn;

        GameObject music = new GameObject("SceneMusic");
        music.AddComponent<SceneMusic>();

        GameObject ctrlGo = new GameObject("Station1_BridgeController");
        Station1_BridgeController bridge = ctrlGo.AddComponent<Station1_BridgeController>();

        // Поїзд: важіль відправлення (веде на Station2) та паливний бак
        TrainTravelController lever = TravelLever("TravelLever", 525, 590, 0.15f, "Station2");
        bridge.travelLever = lever;

        GameObject tankGo = Cube(propsT, "FuelTank", P(610, 590, 0.75f), new Vector3(0.8f, 1.2f, 0.5f),
            Quaternion.identity, Mat("FuelTank", new Color(0.2f, 0.35f, 0.55f)), true);
        FuelPort port = tankGo.AddComponent<FuelPort>();
        port.travel = lever;
        port.requiredCanisters = 2;
        tankGo.AddComponent<Station1FuelBridge>();

        // Вороги за червоними точками на SVG
        Enemy("Whisperer", 1575, 475, 0f);
        Enemy("Sculptor", 1575, 825, 0f);
        Enemy("Whisperer", 1775, 725, UpperH);

        // Предмети Ярус 1 (зелена, жовта, синя точки на level_02_floor_1.svg)
        Medkit("Medkit_F1", 475, 1025, 0f);
        AdaptedItem("SwitchLever_Item", 625, 1025, 0f, WhiteStillItemAdapter.AdapterType.SwitchLever,
            "lever_switch", "Важіль стрілочного переводу",
            "Важка сталева рукоятка з 1-го поверху. Підходить до пульта стрілки на 2-му поверсі диспетчерської.",
            "Icon_Lever");
        Canister("FuelCanister_F1", 875, 875, 0f);
        AmmoBox("AmmoBox_BridgeStart", 250, 700, 0f);

        // Предмети Ярус 2 (зелена, жовта, синя точки + пульт стрілки на level_02_floor_2.svg)
        Medkit("Medkit_F2", 1975, 325, UpperH);
        Canister("FuelCanister_F2", 2025, 1025, UpperH);
        AdaptedItem("Cassette_Bridge", 2025, 825, UpperH, WhiteStillItemAdapter.AdapterType.Cassette,
            "cassette_bridge", "Касета диспетчера мосту",
            "Запис чергового: «Південна гілка обвалилася в Море Попелу. Щоб пустити потяг на північ, переведіть стрілку на другому ярусі. Важіль ми сховали в західній коморі внизу, щоб солдати Куратора не відрізали шлях...»",
            "Icon_Cassette");

        // Стрілочний пост на 2-му поверсі
        GameObject postGo = Cube(propsT, "SwitchPost", P(2025, 925, UpperH + 0.75f), new Vector3(1.2f, 1.5f, 0.6f),
            Quaternion.identity, Mat("SwitchPost", new Color(0.85f, 0.68f, 0.12f)), true);
        SwitchPost post = postGo.AddComponent<SwitchPost>();
        post.requiredItemId = "lever_switch";
        post.bridgeController = bridge;
        post.travel = lever;

        SaveScene(sceneName);
    }

    // =========================================================================
    //  STATION 2 (3-ТЯ ФІНАЛЬНА ЛОКАЦІЯ — ЗА СХЕМОЮ level_03.svg)
    // =========================================================================
    static void BuildStation2_Finale()
    {
        string sceneName = "Station2";
        BeginScene("S2_Finale", new Color(0.82f, 0.85f, 0.90f), new Color(0.78f, 0.82f, 0.88f), 0.012f, 1.0f);

        Material floorMat = Mat("Floor_Snow", new Color(0.70f, 0.72f, 0.76f));
        Material wallMat = Mat("Wall_Concrete", new Color(0.36f, 0.38f, 0.42f));
        Material coverMat = Mat("Cover_Rust", new Color(0.42f, 0.25f, 0.18f));
        Material railMat = Mat("Railing", new Color(0.55f, 0.56f, 0.60f));

        // Підлога будівлі станції (level_03.svg: верхня зала з апсидою, центральна зала, бічні крила, перон)
        Slab("Room_Apse_Core", 600, 200, 1000, 250, 0.05f, 0.05f, floorMat, false);
        Slab("Room_Apse_Top", 700, 100, 800, 100, 0.05f, 0.05f, floorMat, false);
        Slab("Room_MainHall_And_Wings", 350, 450, 1500, 500, 0.05f, 0.05f, floorMat, false);
        Slab("Platform_Snow", 550, 950, 1150, 100, 0.05f, 0.05f, floorMat, false);

        Walls(StationLayouts.L3Walls, 0f, WallH, wallMat, "Wall");
        Walls(StationLayouts.L3Rail, 0f, 1.0f, railMat, "PlatformRail");

        for (int i = 0; i < StationLayouts.L3Track.Length; i++)
            Track(StationLayouts.L3Track[i], "Track");

        // Укриття за заштрихованими блоками на level_03.svg
        Cover("Cover_Apse_Left", 700, 250, 150, 100, 0f, 1.3f, coverMat);
        Cover("Cover_Platform_West", 750, 1000, 150, 50, 0f, 1.1f, coverMat);
        Cover("Cover_Platform_East", 1300, 1000, 150, 50, 0f, 1.1f, coverMat);

        // 1. Цілий інтер'єр вагона для кат-сцени діалогу з Лірою до аварії (у повітрі/окремій зоні або вимикається при аварії)
        GameObject intactTrain = new GameObject("IntactTrain_Cutscene");
        intactTrain.transform.SetParent(propsT, false);
        Cube(intactTrain.transform, "CabinFloor", P(1150, 1200, 0.2f), new Vector3(9.0f, 0.2f, 2.4f), Quaternion.identity, Mat("Train_Floor", new Color(0.25f, 0.22f, 0.20f)), true);
        Cube(intactTrain.transform, "CabinRoof", P(1150, 1200, 2.8f), new Vector3(9.0f, 0.2f, 2.4f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), false);
        Cube(intactTrain.transform, "CabinWallN", P(1150, 1140, 1.5f), new Vector3(9.0f, 2.6f, 0.15f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), true);
        Cube(intactTrain.transform, "CabinWallS", P(1150, 1260, 1.5f), new Vector3(9.0f, 2.6f, 0.15f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), true);

        GameObject liraSeat = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        liraSeat.name = "Lira_InTrain";
        liraSeat.transform.SetParent(intactTrain.transform, false);
        liraSeat.transform.position = P(1180, 1200, 1.2f);
        liraSeat.GetComponent<Renderer>().sharedMaterial = Mat("NPC_Lira", new Color(0.15f, 0.35f, 0.75f));

        // 2. Перевернутий поїзд після аварії на колії (level_03.svg: нахилений прямокутник на рейках)
        GameObject wreckedTrain = new GameObject("WreckedTrain_AfterCrash");
        wreckedTrain.transform.SetParent(propsT, false);
        Cube(wreckedTrain.transform, "WreckedBody", P(1175, 1180, 1.45f), new Vector3(9.0f, 3.2f, 2.2f),
            Quaternion.Euler(14f, 6f, 26f), Mat("Train_Body", new Color(0.16f, 0.19f, 0.18f)), true);

        // Точки спавну для кат-сцени і пробудження після аварії
        GameObject seatPt = new GameObject("PlayerSeatPoint");
        seatPt.transform.position = P(1110, 1200, 1.2f);
        seatPt.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        GameObject wakePt = new GameObject("CrashWakeUpPoint");
        wakePt.transform.position = P(300, 1200, 1.0f);
        wakePt.transform.rotation = Quaternion.Euler(0f, 75f, 0f);

        BakeNavMesh(sceneName);

        GameObject setup = new GameObject("SceneSetup");
        PlayerSpawner spawner = setup.AddComponent<PlayerSpawner>();
        spawner.spawnPoint = wakePt.transform;

        GameObject music = new GameObject("SceneMusic");
        music.AddComponent<SceneMusic>();

        GameObject finaleCtrlGo = new GameObject("Station2_CrashAndFinaleController");
        Station2_CrashAndFinaleController finaleCtrl = finaleCtrlGo.AddComponent<Station2_CrashAndFinaleController>();
        finaleCtrl.intactTrainInterior = intactTrain;
        finaleCtrl.wreckedTrainExterior = wreckedTrain;
        finaleCtrl.playerSeatPoint = seatPt.transform;
        finaleCtrl.crashWakeUpPoint = wakePt.transform;

        // ЗАМКНЕНІ ДВЕРІ У ГОЛОВНИЙ ЗАЛ (прохід між центральною залою і залою з апсидою на x=900..1100, y=450)
        GameObject doorPivot = new GameObject("CuratorHallDoor_Pivot");
        doorPivot.transform.SetParent(propsT, false);
        doorPivot.transform.position = P(900, 450, 0f);

        GameObject doorMesh = Cube(doorPivot.transform, "LockedHallDoor", new Vector3(2.0f, 1.9f, 0f),
            new Vector3(4.0f, 3.8f, 0.35f), Quaternion.identity,
            Mat("LockedDoor_Steel", new Color(0.22f, 0.16f, 0.14f)), true);

        LockedStationDoor lockedDoor = doorMesh.AddComponent<LockedStationDoor>();
        lockedDoor.requiredKeyId = "curator_hall_key";
        lockedDoor.doorPivot = doorPivot.transform;

        // Вороги за червоними точками на level_03.svg
        Enemy("Whisperer", 1375, 325, 0f);
        Enemy("Whisperer", 1775, 525, 0f);

        // NPC Куратор та Ліра у головному залі за замкненими дверима (level_03.svg: чорна капсула в апсиді)
        Npc("Curator", 925, 165, 0f, new Color(0.12f, 0.12f, 0.16f), LoadDialogue("Act3_Final"), "Поговорити з Куратором");
        Npc("Lira", 1030, 175, 0f, new Color(0.15f, 0.35f, 0.75f), null, "");

        // КЛЮЧ ВІД ГОЛОВНОГО ЗАЛУ (у правому приміщенні за green-точкою на level_03.svg, охороняється ворогом!)
        AdaptedItem("CuratorHallKey_Item", 1500, 585, 0f, WhiteStillItemAdapter.AdapterType.HallKey,
            "curator_hall_key", "Ключ від головного залу (Апсида)",
            "Важкий латунний ключ із биркою «Зал ретрансляції №1». Відмикає двері, за якими Куратор тримає Ліру.",
            "Icon_Key");

        // Інші предмети за level_03.svg
        Medkit("Medkit_Finale_1", 1725, 780, 0f);
        AdaptedItem("Gift_WestWing", 425, 575, 0f, WhiteStillItemAdapter.AdapterType.GiftForLira,
            "gift_lira", "Подарунок для Ліри",
            "Маленька пам'ятна річ, яку Артур зберіг попри аварію поїзда.",
            "Icon_Notebook");
        AmmoBox("AmmoBox_Platform", 500, 1100, 0f);

        SaveScene(sceneName);
    }

    // =========================================================================
    //  ДОПОМІЖНІ МЕТОДИ ГЕНЕРАЦІЇ
    // =========================================================================
    static void BeginScene(string key, Color ground, Color fog, float density, float sunIntensity)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fog;
        RenderSettings.fogDensity = density;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.Lerp(fog, Color.black, 0.5f);

        GameObject lightGo = new GameObject("Directional Light");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(0.78f, 0.82f, 0.95f);
        light.intensity = sunIntensity;
        light.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.sun = light;

        wallsT = Group("Walls");
        floorsT = Group("Floors");
        trackT = Group("Track");
        propsT = Group("Props");
        itemsT = Group("Items");
        actorsT = Group("Actors");

        Cube(floorsT, "Ground", P(1100f, 700f, -0.25f),
            new Vector3(2100f * S, 0.5f, 1300f * S), Quaternion.identity,
            Mat("Ground_" + key, ground), true);

        Material perimeter = Mat("Perimeter", new Color(0.1f, 0.1f, 0.11f));
        Wall(50, 50, 2150, 50, 0f, 6f, perimeter, "Perimeter_N");
        Wall(50, 1350, 2150, 1350, 0f, 6f, perimeter, "Perimeter_S");
        Wall(50, 50, 50, 1350, 0f, 6f, perimeter, "Perimeter_W");
        Wall(2150, 50, 2150, 1350, 0f, 6f, perimeter, "Perimeter_E");
    }

    static void SaveScene(string sceneName)
    {
        string path = "Assets/Scenes/" + sceneName + ".unity";
        Scene scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
        AddToBuildSettings(path);
    }

    static void AddToBuildSettings(string path)
    {
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].path == path) return;
        }
        list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    static void BakeNavMesh(string sceneName)
    {
        Type surfaceType = FindType("Unity.AI.Navigation.NavMeshSurface");
        if (surfaceType == null) return;

        GameObject host = new GameObject("NavMesh");
        Component surface = host.AddComponent(surfaceType);

        try
        {
            MethodInfo build = surfaceType.GetMethod("BuildNavMesh", Type.EmptyTypes);
            if (build != null) build.Invoke(surface, null);

            PropertyInfo prop = surfaceType.GetProperty("navMeshData");
            if (prop != null)
            {
                UnityEngine.Object data = prop.GetValue(surface, null) as UnityEngine.Object;
                if (data != null)
                {
                    string path = "Assets/Scenes/" + sceneName + "_NavMesh.asset";
                    AssetDatabase.DeleteAsset(path);
                    AssetDatabase.CreateAsset(data, path);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("NavMesh warning: " + e.Message);
        }
    }

    static Type FindType(string fullName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            Type t = assemblies[i].GetType(fullName);
            if (t != null) return t;
        }
        return null;
    }

    static Vector3 P(float x, float y, float h)
    {
        return new Vector3(x * S, h, -y * S);
    }

    static Transform Group(string name)
    {
        return new GameObject(name).transform;
    }

    static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size,
        Quaternion rot, Material m, bool collider)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.rotation = rot;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = m;
        if (!collider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static void Slab(string name, float x, float y, float w, float h, float topY, float thick,
        Material m, bool collider)
    {
        Vector3 c = P(x + w * 0.5f, y + h * 0.5f, topY - thick * 0.5f);
        Cube(floorsT, name, c, new Vector3(w * S, thick, h * S), Quaternion.identity, m, collider);
    }

    static void Wall(float x1, float y1, float x2, float y2, float baseY, float height,
        Material m, string name)
    {
        Vector3 a = P(x1, y1, 0f);
        Vector3 b = P(x2, y2, 0f);
        Vector3 dir = b - a;
        if (dir.magnitude < 0.001f) return;

        float len = dir.magnitude + WallThick;
        Vector3 mid = (a + b) * 0.5f;
        mid.y = baseY + height * 0.5f;
        Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
        Cube(wallsT, name, mid, new Vector3(WallThick, height, len), rot, m, true);
    }

    static void Walls(float[][] segs, float baseY, float height, Material m, string name)
    {
        for (int i = 0; i < segs.Length; i++)
            Wall(segs[i][0], segs[i][1], segs[i][2], segs[i][3], baseY, height, m, name);
    }

    static void Cover(string name, float x, float y, float w, float h, float baseY, float height, Material m)
    {
        Vector3 c = P(x + w * 0.5f, y + h * 0.5f, baseY + height * 0.5f);
        Cube(propsT, name, c, new Vector3(w * S, height, h * S), Quaternion.identity, m, true);
    }

    static void Pillar(float x, float y)
    {
        Vector3 c = P(x, y, (UpperH - 0.3f) * 0.5f);
        Cube(propsT, "Pillar", c, new Vector3(0.5f, UpperH - 0.3f, 0.5f), Quaternion.identity,
            Mat("Wall_Concrete", new Color(0.38f, 0.39f, 0.42f)), true);
    }

    static void TrainBlock(float x, float y, float w, float h, string name, float tiltZ)
    {
        Vector3 c = P(x + w * 0.5f, y + h * 0.5f, 0.15f + 1.6f);
        if (Mathf.Abs(tiltZ) > 0.01f) c.y += 0.8f;
        Cube(propsT, name, c, new Vector3(w * S, 3.2f, h * S), Quaternion.Euler(0f, 0f, tiltZ),
            Mat("Train_Body", new Color(0.18f, 0.22f, 0.2f)), true);
    }

    static void Ramp(string name, Vector3 low, Vector3 high, float width, Material m)
    {
        Vector3 dir = (high - low).normalized;
        float len = (high - low).magnitude;
        Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
        float thick = 0.3f;
        Vector3 mid = (low + high) * 0.5f - (rot * Vector3.up) * (thick * 0.5f);
        Cube(propsT, name, mid, new Vector3(width, thick, len), rot, m, true);
    }

    static void Track(float[] pts, string name)
    {
        Material ballast = Mat("Track_Ballast", new Color(0.3f, 0.28f, 0.26f));
        Material rail = Mat("Track_Rail", new Color(0.5f, 0.5f, 0.52f));
        Material sleeper = Mat("Track_Sleeper", new Color(0.2f, 0.14f, 0.1f));

        for (int i = 0; i + 3 < pts.Length; i += 2)
        {
            Vector3 a = P(pts[i], pts[i + 1], 0f);
            Vector3 b = P(pts[i + 2], pts[i + 3], 0f);
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.01f) continue;

            Quaternion rot = Quaternion.LookRotation(d.normalized, Vector3.up);
            Vector3 mid = (a + b) * 0.5f;
            Vector3 right = rot * Vector3.right;

            Cube(trackT, name + "_Ballast", new Vector3(mid.x, 0.075f, mid.z),
                new Vector3(2.4f, 0.15f, len + 0.04f), rot, ballast, true);
            Cube(trackT, name + "_RailL", mid + right * 0.72f + Vector3.up * 0.21f,
                new Vector3(0.1f, 0.12f, len + 0.04f), rot, rail, false);
            Cube(trackT, name + "_RailR", mid - right * 0.72f + Vector3.up * 0.21f,
                new Vector3(0.1f, 0.12f, len + 0.04f), rot, rail, false);

            int n = Mathf.Max(1, Mathf.FloorToInt(len));
            for (int k = 0; k < n; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, (k + 0.5f) / n);
                Cube(trackT, name + "_Sleeper", p + Vector3.up * 0.17f,
                    new Vector3(2f, 0.06f, 0.3f), rot, sleeper, false);
            }
        }
    }

    static Transform Spawn(float x, float y, float baseH, float yaw)
    {
        GameObject go = new GameObject("PlayerSpawnPoint");
        go.transform.position = P(x, y, baseH + 1f);
        go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        return go.transform;
    }

    static TrainTravelController TravelLever(string name, float x, float y, float baseH, string nextScene)
    {
        GameObject go = Cube(propsT, name, P(x, y, baseH + 0.6f), new Vector3(0.4f, 1.2f, 0.3f),
            Quaternion.identity, Mat("Lever", new Color(0.75f, 0.15f, 0.15f)), true);

        TrainTravelController t = go.AddComponent<TrainTravelController>();
        t.nextSceneName = nextScene;
        t.conditionMet = false;

        AudioSource src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        t.audioSource = src;
        return t;
    }

    static GameObject SmallCube(string name, float x, float y, float baseH, Vector3 size, Color color)
    {
        return Cube(itemsT, name, P(x, y, baseH + size.y * 0.5f), size, Quaternion.identity,
            Mat("Item_" + name.Split('_')[0], color), true);
    }

    static void Canister(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.4f, 0.5f, 0.3f), new Color(0.12f, 0.35f, 0.92f));
        go.AddComponent<FuelCanister>();
    }

    static void Medkit(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.4f, 0.25f, 0.3f), new Color(0.12f, 0.68f, 0.28f));
        HealthPickup hp = go.AddComponent<HealthPickup>();
        hp.icon = FindSprite("Icon_Medkit");
    }

    static void AmmoBox(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.35f, 0.2f, 0.25f), new Color(0.92f, 0.78f, 0.12f));
        AmmoPickup ammo = go.AddComponent<AmmoPickup>();
        ammo.ammoAmount = 6;
    }

    static void AdaptedItem(string name, float x, float y, float baseH,
        WhiteStillItemAdapter.AdapterType type, string id, string title, string desc, string iconName)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.32f, 0.32f, 0.32f), new Color(0.98f, 0.82f, 0.10f));
        WhiteStillItemAdapter adapter = go.AddComponent<WhiteStillItemAdapter>();
        adapter.itemType = type;
        adapter.itemId = id;
        adapter.itemTitle = title;
        adapter.descriptionOrTranscript = desc;
        adapter.icon = FindSprite(iconName);
    }

    static Sprite FindSprite(string spriteName)
    {
        string[] guids = AssetDatabase.FindAssets(spriteName + " t:Sprite");
        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guids[0]));
        return null;
    }

    static void Npc(string name, float x, float y, float baseH, Color color, DialogueData dialogue, string prompt)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "NPC_" + name;
        go.transform.SetParent(actorsT, false);
        go.transform.position = P(x, y, baseH + 1f);
        go.GetComponent<Renderer>().sharedMaterial = Mat("NPC_" + name, color);

        if (dialogue == null) return;

        DialogueTrigger trigger = go.AddComponent<DialogueTrigger>();
        trigger.dialogue = dialogue;
        trigger.prompt = prompt;
        trigger.onlyOnce = false;
    }

    static void Enemy(string kind, float x, float y, float baseH)
    {
        Type enemyType = FindType(kind);
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = kind;
        go.transform.SetParent(actorsT, false);
        go.transform.position = P(x, y, baseH + 1f);

        if (kind == "Whisperer")
        {
            go.GetComponent<Renderer>().sharedMaterial = Mat("Enemy_Whisperer", new Color(0.08f, 0.08f, 0.1f));
            if (enemyType != null) go.AddComponent(enemyType);
            NavMeshAgent agent = go.GetComponent<NavMeshAgent>();
            if (agent != null) agent.baseOffset = 1f;
        }
        else
        {
            go.GetComponent<Renderer>().sharedMaterial = Mat("Enemy_Sculptor", new Color(0.55f, 0.55f, 0.5f));
            if (enemyType != null) go.AddComponent(enemyType);
        }
    }

    static DialogueData LoadDialogue(string file)
    {
        return AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogues/" + file + ".asset");
    }

    static Material Mat(string key, Color c)
    {
        Material m;
        if (mats.TryGetValue(key, out m) && m != null) return m;

        string path = "Assets/Material/Stations/" + key + ".mat";
        m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            m.SetColor("_BaseColor", c);
            m.color = c;
            AssetDatabase.CreateAsset(m, path);
        }

        mats[key] = m;
        return m;
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
