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
    const float S = 0.032f;
    const float WallThick = 0.36f;
    const float WallH = 4.2f;
    const float UpperH = 3.4f;
    const float FloorWallH = 3.1f;

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Transform wallsT, floorsT, trackT, propsT, itemsT, actorsT;

    [MenuItem("Tools/1. Generate MainMenu, Station1 & Station2")]
    public static void GenerateAllMenusAndMaps()
    {
        bool ok = EditorUtility.DisplayDialog(
            "Генерація Головного Меню, Station1 та Station2",
            "Будуть створені/оновлені:\n\n" +
            "• Assets/Scenes/MainMenu.unity (Головне меню: Почати, Продовжити, Налаштування, Кредити, Вийти)\n" +
            "• Assets/Scenes/Station1.unity (2-га локація з прохідним вагоном з Лірою, рацією та стрілкою)\n" +
            "• Assets/Scenes/Station2.unity (Фінал з аварією поїзда, ключем і залом Куратора)\n\n" +
            "Твій Train_Hub НЕ буде перезаписаний!",
            "Згенерувати все",
            "Скасувати");

        if (!ok) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        mats.Clear();
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Material");
        EnsureFolder("Assets/Material", "Stations");

        DialogueImporter.ImportAll();

        BuildMainMenuScene();
        BuildStation1_Bridge();
        BuildStation2_Finale();
        EnsureBuildOrder();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string hub = "Assets/Scenes/Train_Hub.unity";
        if (System.IO.File.Exists(hub))
            EditorSceneManager.OpenScene(hub);

        EditorUtility.DisplayDialog("Готово!",
            "MainMenu, Station1 та Station2 успішно згенеровані!\n\n" +
            "Щоб у твоїй 1-й сцені (Train_Hub) теж працювала пауза по ESC та автозбереження — натисни в меню:\n" +
            "Tools -> 2. Add Pause (ESC) & AutoSave to Current Scene.",
            "Чудово!");
    }

    [MenuItem("Tools/2. Add Pause (ESC) & AutoSave to Current Scene")]
    public static void AddPauseAndSaveToCurrentScene()
    {
        if (UnityEngine.Object.FindAnyObjectByType<PauseMenuController>() == null)
        {
            GameObject p = new GameObject("PauseMenuController");
            p.AddComponent<PauseMenuController>();
        }
        if (UnityEngine.Object.FindAnyObjectByType<LevelAutoSaveHook>() == null)
        {
            GameObject s = new GameObject("LevelAutoSaveHook");
            s.AddComponent<LevelAutoSaveHook>();
        }

        Scene active = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(active);
        EditorSceneManager.SaveScene(active);
        EnsureBuildOrder();

        EditorUtility.DisplayDialog("Підключено!",
            "У сцену '" + active.name + "' додано меню паузи (ESC з попередженням про збереження) та автозбереження при переході на локацію!",
            "ОК");
    }

    static void BuildMainMenuScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new GameObject("Main Camera");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.06f, 0.07f);
        camGo.tag = "MainCamera";

        GameObject menuGo = new GameObject("MainMenuController");
        MainMenuUI ui = menuGo.AddComponent<MainMenuUI>();
        ui.firstLevelSceneName = "Train_Hub";

        SaveScene("MainMenu");
    }

    // =========================================================================
    //  STATION 1 (2-ГА ЛОКАЦІЯ — ШИРОКІ КОРИДОРИ + ПРОХІДНИЙ ПОЇЗД З ЛІРОЮ)
    // =========================================================================
    static void BuildStation1_Bridge()
    {
        string sceneName = "Station1";
        BeginScene("S1_Bridge", new Color(0.18f, 0.19f, 0.21f), new Color(0.48f, 0.49f, 0.52f), 0.016f, 0.78f);

        Material floorMat = Mat("Floor_Light", new Color(0.50f, 0.51f, 0.53f));
        Material wallMat = Mat("Wall_Gray", new Color(0.28f, 0.30f, 0.33f));
        Material coverMat = Mat("Cover_Rust", new Color(0.42f, 0.25f, 0.18f));
        Material upperMat = Mat("Floor_Upper", new Color(0.41f, 0.43f, 0.46f));
        Material railMat = Mat("Railing", new Color(0.56f, 0.56f, 0.60f));

        Slab("Room_Line", 100, 520, 1750, 260, 0.05f, 0.05f, floorMat, false);
        Slab("Room_Corridor_North", 800, 340, 850, 180, 0.05f, 0.05f, floorMat, false);
        Slab("Room_West_Storage", 350, 780, 450, 370, 0.05f, 0.05f, floorMat, false);
        Slab("Room_South_Hall", 800, 780, 1000, 160, 0.05f, 0.05f, floorMat, false);

        Walls(StationLayouts.L2F1Walls, 0f, FloorWallH, wallMat, "F1_Wall");
        Walls(StationLayouts.L2Barrier, 0f, 3.1f, Mat("Barrier", new Color(0.55f, 0.14f, 0.12f)), "TrackBarrier");

        for (int i = 0; i < StationLayouts.L2Track.Length; i++)
            Track(StationLayouts.L2Track[i], "Track");

        TrainTravelController lever = BuildEnterableTrainWithLira(420, 650, "Station2");

        Slab("F2_Strip_North", 1650, 200, 470, 60, UpperH, 0.3f, upperMat, true);
        Slab("F2_RightOfStairsA", 1850, 260, 270, 260, UpperH, 0.3f, upperMat, true);
        Slab("F2_ControlRoom", 1650, 520, 470, 420, UpperH, 0.3f, upperMat, true);
        Slab("F2_RightOfStairsB", 1920, 940, 200, 260, UpperH, 0.3f, upperMat, true);
        Slab("F2_LandingSouth", 1650, 1140, 270, 60, UpperH, 0.3f, upperMat, true);

        Ramp("Stairs_North_A", P(1650, 390, 0f), P(1850, 390, UpperH), 6.2f, floorMat);
        Ramp("Stairs_South_B", P(1785, 940, 0f), P(1785, 1140, UpperH), 6.2f, floorMat);

        Walls(StationLayouts.L2F2Walls, UpperH, 3.1f, wallMat, "F2_Wall");

        Wall(1650, 260, 1850, 260, UpperH, 1.0f, railMat, "Rail_StairsA");
        Wall(1650, 940, 1920, 940, UpperH, 1.0f, railMat, "Rail_StairsB_N");
        Wall(1920, 940, 1920, 1140, UpperH, 1.0f, railMat, "Rail_StairsB_E");

        Pillar(1675, 225);
        Pillar(2090, 225);
        Pillar(2090, 650);
        Pillar(2090, 1170);
        Pillar(1985, 1170);

        Cover("Cover_ControlRoom_F2", 1860, 580, 180, 90, UpperH, 1.3f, coverMat);

        BakeNavMesh(sceneName);

        Transform spawn = Spawn(220, 650, 0f, 90f);
        GameObject setup = new GameObject("SceneSetup");
        PlayerSpawner spawner = setup.AddComponent<PlayerSpawner>();
        spawner.spawnPoint = spawn;
        setup.AddComponent<LevelAutoSaveHook>();
        setup.AddComponent<PauseMenuController>();

        GameObject music = new GameObject("SceneMusic");
        music.AddComponent<SceneMusic>();

        GameObject ctrlGo = new GameObject("Station1_BridgeController");
        Station1_BridgeController bridge = ctrlGo.AddComponent<Station1_BridgeController>();
        bridge.travelLever = lever;

        GameObject tankGo = Cube(propsT, "FuelTank", P(595, 585, 0.75f), new Vector3(0.9f, 1.2f, 0.6f),
            Quaternion.identity, Mat("FuelTank", new Color(0.2f, 0.35f, 0.55f)), true);
        FuelPort port = tankGo.AddComponent<FuelPort>();
        port.travel = lever;
        port.requiredCanisters = 2;
        tankGo.AddComponent<Station1FuelBridge>();

        Npc("Mark", 650, 860, 0f, new Color(0.88f, 0.52f, 0.16f), LoadDialogue("Mark"), "Поговорити з Марком");

        Enemy("Whisperer", 1560, 440, 0f);
        Enemy("Sculptor", 1560, 850, 0f);
        Enemy("Whisperer", 1780, 720, UpperH);

        Medkit("Medkit_F1", 450, 1070, 0f);
        AdaptedItem("SwitchLever_Item", 620, 1070, 0f, WhiteStillItemAdapter.AdapterType.SwitchLever,
            "lever_switch", "Важіль стрілочного переводу",
            "Важка сталева рукоятка з 1-го поверху. Підходить до пульта стрілки на 2-му поверсі диспетчерської.",
            "Icon_Lever");
        Canister("FuelCanister_F1", 890, 870, 0f);
        AmmoBox("AmmoBox_BridgeStart", 260, 720, 0f);

        Medkit("Medkit_F2", 1980, 310, UpperH);
        Canister("FuelCanister_F2", 2040, 1080, UpperH);
        AdaptedItem("Cassette_Bridge", 2040, 810, UpperH, WhiteStillItemAdapter.AdapterType.Cassette,
            "cassette_bridge", "Касета диспетчера мосту",
            "Запис чергового: «Південна гілка обвалилася в Море Попелу. Щоб пустити потяг на північ, переведіть стрілку на другому ярусі. Важіль ми сховали в західній коморі внизу, щоб солдати Куратора не відрізали шлях...»",
            "Icon_Cassette");

        GameObject postGo = Cube(propsT, "SwitchPost", P(2030, 940, UpperH + 0.75f), new Vector3(1.3f, 1.5f, 0.65f),
            Quaternion.identity, Mat("SwitchPost", new Color(0.85f, 0.68f, 0.12f)), true);
        SwitchPost post = postGo.AddComponent<SwitchPost>();
        post.requiredItemId = "lever_switch";
        post.bridgeController = bridge;
        post.travel = lever;

        SaveScene(sceneName);
    }

    static TrainTravelController BuildEnterableTrainWithLira(float centerX, float centerY, string nextScene)
    {
        GameObject trainRoot = new GameObject("EnterableTrain_Station1");
        trainRoot.transform.SetParent(propsT, false);

        Material bodyMat = Mat("Train_Body", new Color(0.18f, 0.22f, 0.21f));
        Material floorMat = Mat("Train_InteriorFloor", new Color(0.28f, 0.24f, 0.21f));
        Material seatMat = Mat("Train_Seat", new Color(0.45f, 0.18f, 0.16f));

        Vector3 center = P(centerX, centerY, 0f);
        float len = 11.5f;
        float width = 3.4f;
        float floorY = 0.45f;

        Cube(trainRoot.transform, "Train_Floor", center + new Vector3(0f, floorY, 0f),
            new Vector3(len, 0.2f, width), Quaternion.identity, floorMat, true);
        Cube(trainRoot.transform, "Train_StepSouth", center + new Vector3(-2.6f, 0.22f, -width * 0.5f - 0.35f),
            new Vector3(2.2f, 0.2f, 0.7f), Quaternion.identity, floorMat, true);
        Cube(trainRoot.transform, "Train_StepNorth", center + new Vector3(-2.6f, 0.22f, width * 0.5f + 0.35f),
            new Vector3(2.2f, 0.2f, 0.7f), Quaternion.identity, floorMat, true);

        Cube(trainRoot.transform, "Train_Roof", center + new Vector3(0f, floorY + 2.8f, 0f),
            new Vector3(len, 0.2f, width), Quaternion.identity, bodyMat, false);

        Cube(trainRoot.transform, "Train_BackWall", center + new Vector3(-len * 0.5f, floorY + 1.4f, 0f),
            new Vector3(0.2f, 2.8f, width), Quaternion.identity, bodyMat, true);
        Cube(trainRoot.transform, "Train_Nose", center + new Vector3(len * 0.5f + 1.4f, floorY + 1.3f, 0f),
            new Vector3(2.8f, 2.7f, width), Quaternion.identity, bodyMat, true);

        Cube(trainRoot.transform, "Train_WallS_Right", center + new Vector3(1.6f, floorY + 1.4f, -width * 0.5f),
            new Vector3(7.6f, 2.8f, 0.18f), Quaternion.identity, bodyMat, true);
        Cube(trainRoot.transform, "Train_WallS_Left", center + new Vector3(-4.7f, floorY + 1.4f, -width * 0.5f),
            new Vector3(2.1f, 2.8f, 0.18f), Quaternion.identity, bodyMat, true);

        Cube(trainRoot.transform, "Train_WallN_Right", center + new Vector3(1.6f, floorY + 1.4f, width * 0.5f),
            new Vector3(7.6f, 2.8f, 0.18f), Quaternion.identity, bodyMat, true);
        Cube(trainRoot.transform, "Train_WallN_Left", center + new Vector3(-4.7f, floorY + 1.4f, width * 0.5f),
            new Vector3(2.1f, 2.8f, 0.18f), Quaternion.identity, bodyMat, true);

        Cube(trainRoot.transform, "Seat_Lira", center + new Vector3(0.5f, floorY + 0.35f, 1.05f),
            new Vector3(2.4f, 0.5f, 0.8f), Quaternion.identity, seatMat, true);
        Cube(trainRoot.transform, "Seat_Opposite", center + new Vector3(0.5f, floorY + 0.35f, -1.05f),
            new Vector3(2.4f, 0.5f, 0.8f), Quaternion.identity, seatMat, true);

        GameObject lightObj = new GameObject("Train_InteriorLight");
        lightObj.transform.SetParent(trainRoot.transform, false);
        lightObj.transform.position = center + new Vector3(0.5f, floorY + 2.3f, 0f);
        Light l = lightObj.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1.0f, 0.82f, 0.55f);
        l.range = 8.5f;
        l.intensity = 2.2f;

        GameObject liraGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        liraGo.name = "NPC_Lira_InTrain";
        liraGo.transform.SetParent(trainRoot.transform, false);
        liraGo.transform.position = center + new Vector3(0.6f, floorY + 1.0f, 0.75f);
        liraGo.GetComponent<Renderer>().sharedMaterial = Mat("NPC_Lira", new Color(0.16f, 0.38f, 0.78f));

        DialogueTrigger liraDlg = liraGo.AddComponent<DialogueTrigger>();
        liraDlg.dialogue = LoadDialogue("Lira_Train_Station1");
        liraDlg.prompt = "Поговорити з Лірою";
        liraDlg.onlyOnce = false;

        GameObject leverGo = Cube(trainRoot.transform, "TravelLever", center + new Vector3(4.5f, floorY + 0.7f, 0f),
            new Vector3(0.45f, 1.2f, 0.35f), Quaternion.identity, Mat("Lever", new Color(0.78f, 0.16f, 0.16f)), true);
        TrainTravelController travel = leverGo.AddComponent<TrainTravelController>();
        travel.nextSceneName = nextScene;
        travel.conditionMet = false;
        AudioSource src = leverGo.AddComponent<AudioSource>();
        src.playOnAwake = false;
        travel.audioSource = src;

        return travel;
    }

    // =========================================================================
    //  STATION 2 (3-ТЯ ФІНАЛЬНА ЛОКАЦІЯ — АВАРІЯ, ПОШУК КЛЮЧА, ЗАЛ КУРАТОРА)
    // =========================================================================
    static void BuildStation2_Finale()
    {
        string sceneName = "Station2";
        BeginScene("S2_Finale", new Color(0.82f, 0.85f, 0.90f), new Color(0.78f, 0.82f, 0.88f), 0.011f, 1.0f);

        Material floorMat = Mat("Floor_Snow", new Color(0.70f, 0.72f, 0.76f));
        Material wallMat = Mat("Wall_Concrete", new Color(0.36f, 0.38f, 0.42f));
        Material coverMat = Mat("Cover_Rust", new Color(0.42f, 0.25f, 0.18f));
        Material railMat = Mat("Railing", new Color(0.55f, 0.56f, 0.60f));

        Slab("Room_Apse_Core", 580, 200, 1040, 250, 0.05f, 0.05f, floorMat, false);
        Slab("Room_Apse_Top", 700, 80, 800, 120, 0.05f, 0.05f, floorMat, false);
        Slab("Room_MainHall_And_Wings", 320, 450, 1560, 510, 0.05f, 0.05f, floorMat, false);
        Slab("Platform_Snow", 520, 960, 1200, 110, 0.05f, 0.05f, floorMat, false);

        Walls(StationLayouts.L3Walls, 0f, WallH, wallMat, "Wall");
        Walls(StationLayouts.L3Rail, 0f, 1.0f, railMat, "PlatformRail");

        for (int i = 0; i < StationLayouts.L3Track.Length; i++)
            Track(StationLayouts.L3Track[i], "Track");

        Cover("Cover_Apse_Left", 680, 250, 150, 90, 0f, 1.3f, coverMat);
        Cover("Cover_Platform_West", 740, 1010, 140, 50, 0f, 1.1f, coverMat);
        Cover("Cover_Platform_East", 1320, 1010, 140, 50, 0f, 1.1f, coverMat);

        GameObject intactTrain = new GameObject("IntactTrain_Cutscene");
        intactTrain.transform.SetParent(propsT, false);
        Cube(intactTrain.transform, "CabinFloor", P(1150, 1210, 0.2f), new Vector3(10.0f, 0.2f, 3.0f), Quaternion.identity, Mat("Train_Floor", new Color(0.25f, 0.22f, 0.20f)), true);
        Cube(intactTrain.transform, "CabinRoof", P(1150, 1210, 3.0f), new Vector3(10.0f, 0.2f, 3.0f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), false);
        Cube(intactTrain.transform, "CabinWallN", P(1150, 1165, 1.6f), new Vector3(10.0f, 2.8f, 0.15f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), true);
        Cube(intactTrain.transform, "CabinWallS", P(1150, 1255, 1.6f), new Vector3(10.0f, 2.8f, 0.15f), Quaternion.identity, Mat("Train_Body", new Color(0.18f, 0.22f, 0.20f)), true);

        GameObject liraSeat = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        liraSeat.name = "Lira_InTrain";
        liraSeat.transform.SetParent(intactTrain.transform, false);
        liraSeat.transform.position = P(1190, 1210, 1.25f);
        liraSeat.GetComponent<Renderer>().sharedMaterial = Mat("NPC_Lira", new Color(0.16f, 0.38f, 0.78f));

        GameObject wreckedTrain = new GameObject("WreckedTrain_AfterCrash");
        wreckedTrain.transform.SetParent(propsT, false);
        Cube(wreckedTrain.transform, "WreckedBody", P(1175, 1210, 1.55f), new Vector3(10.5f, 3.4f, 2.6f),
            Quaternion.Euler(16f, 7f, 28f), Mat("Train_Body", new Color(0.16f, 0.19f, 0.18f)), true);

        GameObject seatPt = new GameObject("PlayerSeatPoint");
        seatPt.transform.position = P(1115, 1210, 1.25f);
        seatPt.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        GameObject wakePt = new GameObject("CrashWakeUpPoint");
        wakePt.transform.position = P(320, 1210, 1.0f);
        wakePt.transform.rotation = Quaternion.Euler(0f, 78f, 0f);

        BakeNavMesh(sceneName);

        GameObject setup = new GameObject("SceneSetup");
        PlayerSpawner spawner = setup.AddComponent<PlayerSpawner>();
        spawner.spawnPoint = wakePt.transform;
        setup.AddComponent<LevelAutoSaveHook>();
        setup.AddComponent<PauseMenuController>();

        GameObject music = new GameObject("SceneMusic");
        music.AddComponent<SceneMusic>();

        GameObject finaleCtrlGo = new GameObject("Station2_CrashAndFinaleController");
        Station2_CrashAndFinaleController finaleCtrl = finaleCtrlGo.AddComponent<Station2_CrashAndFinaleController>();
        finaleCtrl.intactTrainInterior = intactTrain;
        finaleCtrl.wreckedTrainExterior = wreckedTrain;
        finaleCtrl.playerSeatPoint = seatPt.transform;
        finaleCtrl.crashWakeUpPoint = wakePt.transform;

        GameObject doorPivot = new GameObject("CuratorHallDoor_Pivot");
        doorPivot.transform.SetParent(propsT, false);
        doorPivot.transform.position = P(920, 450, 0f);

        float doorWidth = (1080f - 920f) * S;
        GameObject doorMesh = Cube(doorPivot.transform, "LockedHallDoor", new Vector3(doorWidth * 0.5f, 2.0f, 0f),
            new Vector3(doorWidth, 4.0f, 0.38f), Quaternion.identity,
            Mat("LockedDoor_Steel", new Color(0.22f, 0.16f, 0.14f)), true);

        LockedStationDoor lockedDoor = doorMesh.AddComponent<LockedStationDoor>();
        lockedDoor.requiredKeyId = "curator_hall_key";
        lockedDoor.doorPivot = doorPivot.transform;

        Enemy("Whisperer", 1380, 320, 0f);
        Enemy("Whisperer", 1770, 530, 0f);

        Npc("Curator", 950, 155, 0f, new Color(0.12f, 0.12f, 0.16f), LoadDialogue("Act3_Final"), "Поговорити з Куратором");
        Npc("Lira", 1060, 165, 0f, new Color(0.16f, 0.38f, 0.78f), null, "");

        AdaptedItem("CuratorHallKey_Item", 1500, 585, 0f, WhiteStillItemAdapter.AdapterType.HallKey,
            "curator_hall_key", "Ключ від головного залу (Апсида)",
            "Важкий латунний ключ із биркою «Зал ретрансляції №1». Відмикає двері, за якими Куратор тримає Ліру.",
            "Icon_Key");

        Medkit("Medkit_Finale_1", 1740, 790, 0f);
        AdaptedItem("Gift_WestWing", 420, 580, 0f, WhiteStillItemAdapter.AdapterType.GiftForLira,
            "gift_lira", "Подарунок для Ліри",
            "Маленька пам'ятна річ, яку Артур зберіг попри аварію поїзда.",
            "Icon_Notebook");
        AmmoBox("AmmoBox_Platform", 480, 1110, 0f);

        SaveScene(sceneName);
    }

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
            new Vector3(2200f * S, 0.5f, 1400f * S), Quaternion.identity,
            Mat("Ground_" + key, ground), true);

        Material perimeter = Mat("Perimeter", new Color(0.1f, 0.1f, 0.11f));
        Wall(50, 50, 2180, 50, 0f, 6f, perimeter, "Perimeter_N");
        Wall(50, 1380, 2180, 1380, 0f, 6f, perimeter, "Perimeter_S");
        Wall(50, 50, 50, 1380, 0f, 6f, perimeter, "Perimeter_W");
        Wall(2180, 50, 2180, 1380, 0f, 6f, perimeter, "Perimeter_E");
    }

    static void SaveScene(string sceneName)
    {
        string path = "Assets/Scenes/" + sceneName + ".unity";
        Scene scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
    }

    static void EnsureBuildOrder()
    {
        string[] orderedPaths = new[]
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Train_Hub.unity",
            "Assets/Scenes/Station1.unity",
            "Assets/Scenes/Station2.unity"
        };

        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        for (int i = 0; i < orderedPaths.Length; i++)
        {
            if (System.IO.File.Exists(orderedPaths[i]))
                list.Add(new EditorBuildSettingsScene(orderedPaths[i], true));
        }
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
        var types = TypeCache.GetTypesDerivedFrom<Component>();
        for (int i = 0; i < types.Count; i++)
        {
            if (types[i].FullName == fullName) return types[i];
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
        Cube(propsT, "Pillar", c, new Vector3(0.55f, UpperH - 0.3f, 0.55f), Quaternion.identity,
            Mat("Wall_Concrete", new Color(0.38f, 0.39f, 0.42f)), true);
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
                new Vector3(3.2f, 0.15f, len + 0.04f), rot, ballast, true);
            Cube(trackT, name + "_RailL", mid + right * 0.95f + Vector3.up * 0.21f,
                new Vector3(0.12f, 0.12f, len + 0.04f), rot, rail, false);
            Cube(trackT, name + "_RailR", mid - right * 0.95f + Vector3.up * 0.21f,
                new Vector3(0.12f, 0.12f, len + 0.04f), rot, rail, false);

            int n = Mathf.Max(1, Mathf.FloorToInt(len));
            for (int k = 0; k < n; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, (k + 0.5f) / n);
                Cube(trackT, name + "_Sleeper", p + Vector3.up * 0.17f,
                    new Vector3(2.6f, 0.06f, 0.35f), rot, sleeper, false);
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

    static GameObject SmallCube(string name, float x, float y, float baseH, Vector3 size, Color color)
    {
        return Cube(itemsT, name, P(x, y, baseH + size.y * 0.5f), size, Quaternion.identity,
            Mat("Item_" + name.Split('_')[0], color), true);
    }

    static void Canister(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.45f, 0.55f, 0.35f), new Color(0.12f, 0.35f, 0.92f));
        go.AddComponent<FuelCanister>();
    }

    static void Medkit(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.45f, 0.28f, 0.35f), new Color(0.12f, 0.68f, 0.28f));
        HealthPickup hp = go.AddComponent<HealthPickup>();
        hp.icon = FindSprite("Icon_Medkit");
    }

    static void AmmoBox(string name, float x, float y, float baseH)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.38f, 0.22f, 0.28f), new Color(0.92f, 0.78f, 0.12f));
        AmmoPickup ammo = go.AddComponent<AmmoPickup>();
        ammo.ammoAmount = 6;
    }

    static void AdaptedItem(string name, float x, float y, float baseH,
        WhiteStillItemAdapter.AdapterType type, string id, string title, string desc, string iconName)
    {
        GameObject go = SmallCube(name, x, y, baseH, new Vector3(0.36f, 0.36f, 0.36f), new Color(0.98f, 0.82f, 0.10f));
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
