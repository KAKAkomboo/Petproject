using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Station2_CrashAndFinaleController : MonoBehaviour
{
    [Header("Поїзд до аварії та після")]
    public GameObject intactTrainInterior;
    public GameObject wreckedTrainExterior;
    public Transform playerSeatPoint;
    public Transform crashWakeUpPoint;

    [Header("Атмосфера фіналу")]
    public Color fogColor = new Color(0.78f, 0.82f, 0.88f);
    public float fogDensity = 0.011f;

    private PlayerController player;
    private MonologueUI monologue;
    private Image blackoutOverlay;

    void Start()
    {
        SetupReferences();
        StartCoroutine(TrainCrashCutscene());
    }

    void SetupReferences()
    {
        player = FindAnyObjectByType<PlayerController>();
        DialogueWindow window = FindAnyObjectByType<DialogueWindow>();
        monologue = FindAnyObjectByType<MonologueUI>();

        DialogueTrigger[] triggers = FindObjectsByType<DialogueTrigger>(FindObjectsSortMode.None);
        for (int i = 0; i < triggers.Length; i++)
        {
            if (triggers[i].window == null) triggers[i].window = window;
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;

        if (player != null)
        {
            Camera cam = player.GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = fogColor;
            }
        }

        CreateBlackoutCanvas();
    }

    void CreateBlackoutCanvas()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject overlayObj = new GameObject("CrashBlackoutOverlay");
        overlayObj.transform.SetParent(canvas.transform, false);
        RectTransform rt = overlayObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        blackoutOverlay = overlayObj.AddComponent<Image>();
        blackoutOverlay.color = new Color(0f, 0f, 0f, 0f);
        blackoutOverlay.raycastTarget = false;
    }

    IEnumerator TrainCrashCutscene()
    {
        if (wreckedTrainExterior != null) wreckedTrainExterior.SetActive(false);
        if (intactTrainInterior != null) intactTrainInterior.SetActive(true);

        if (player != null)
        {
            if (playerSeatPoint != null)
            {
                CharacterController cc = player.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                player.transform.position = playerSeatPoint.position;
                player.transform.rotation = playerSeatPoint.rotation;
                if (cc != null) cc.enabled = true;
            }
            player.enabled = false;
        }

        yield return new WaitForSeconds(1.2f);

        // Душевний діалог у поїзді перед катастрофою
        ShowLine("Ліра: Артуре... подивися у вікно. Перший чистий сніг за три роки. Ніякого сірого попелу. Ми справді дісталися вершини...", 5.4f);
        yield return new WaitForSeconds(5.6f);

        ShowLine("Артур: Я ж обіцяв, що вивезу тебе. Ще пара хвилин до перону «Нульового Меридіана» — і Білий Штиль залишиться далеко внизу, під хмарами.", 5.6f);
        yield return new WaitForSeconds(5.8f);

        ShowLine("Ліра (тихо, зі сльозами): Знаєш, чого я боялася найбільше? Не темряви. Я боялася прокинутися і не згадати, як звучить твій сміх... Пообіцяй, що якщо туман спробує забрати мене — ти не відпустиш мою руку.", 6.8f);
        yield return new WaitForSeconds(7.0f);

        ShowLine("Артур: Чуєш мене? Ніколи. Навіть якщо весь світ замерзне — я знайду тебе. Тримайся, ми заходимо на стрілку перед станцією—", 4.6f);
        yield return new WaitForSeconds(4.3f);

        // АВАРІЯ: різке затемнення + скрегіт рейок і удар
        if (blackoutOverlay != null) blackoutOverlay.color = Color.black;
        if (WhiteStillGameData.Instance != null) WhiteStillGameData.Instance.PlayTrainCrashSound();

        if (intactTrainInterior != null) intactTrainInterior.SetActive(false);
        if (wreckedTrainExterior != null) wreckedTrainExterior.SetActive(true);

        if (player != null && crashWakeUpPoint != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = crashWakeUpPoint.position;
            player.transform.rotation = crashWakeUpPoint.rotation;
            if (cc != null) cc.enabled = true;
        }

        yield return new WaitForSeconds(3.0f);

        // Повільне розтухання очей після аварії
        float t = 0f;
        while (t < 1.8f)
        {
            t += Time.deltaTime;
            if (blackoutOverlay != null)
                blackoutOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, 0f, t / 1.8f));
            yield return null;
        }
        if (blackoutOverlay != null) Destroy(blackoutOverlay.gameObject);

        if (player != null) player.enabled = true;

        // Артур бачить перевернутий поїзд і порожнє місце Ліри
        ShowLine("Артур: Агх... голова розколюється... Поїзд зійшов із рейок! Вагон перевернуло набік, а Ліри всередині немає...", 4.8f);
        yield return new WaitForSeconds(5.0f);

        ShowLine("Артур: ЛІРО! Де ти?! Відгукнись!", 3.8f);
        yield return new WaitForSeconds(4.6f);

        // Тиша, відповіді немає...
        ShowLine("Артур (про себе): Тиша... Ніхто не відповідає. Але на снігу сліди ведуть прямо в будівлю станції. Потрібно її знайти.", 5.8f);

        if (WhiteStillGameData.Instance != null)
        {
            WhiteStillGameData.Instance.UnlockNotebookPage(
                "note_station2_crash",
                "ЗАПИС #04 // ПІДНІЖЖЯ НУЛЬОВОГО МЕРИДІАНА",
                "Сходження з рейок",
                "Перед самим пероном колія була зірвана. Поїзд перевернувся, а двері вагона вибито назовні. Ліри всередині немає. На свіжому снігу — сліди, що ведуть до головного залу метеостанції."
            );
            WhiteStillGameData.Instance.SetQuest(
                "q_final_find_lira",
                "ЗНАЙТИ ЛІРУ",
                "Ліра зникла після аварії поїзда. Обшукай бічні приміщення станції, знайди ключ від головного залу та врятуй її."
            );
        }
    }

    void ShowLine(string text, float duration)
    {
        if (monologue != null) monologue.Show(text, duration);
    }
}
