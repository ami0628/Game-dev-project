using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[System.Serializable]
public class MenuSubTask
{
    public string id;
    public string text;
    public int required = 1;
    [HideInInspector] public int progress;
    public bool Done { get { return progress >= required; } }
}

[System.Serializable]
public class MenuObjective
{
    public string title;
    [TextArea] public string overview;
    public MenuSubTask[] subtasks;
}

public class PhotoEntry
{
    public int id;
    public Sprite sprite;
    public string caption;
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public static bool IsOpen;                 // player scripts can check this
    public static float Sensitivity = 1f;      // player look script can multiply by this

    public bool startOpen = true;

    // objectives edited in inspector
    public MenuObjective[] objectives = DefaultObjectives();   

    readonly Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();
    ItemData selected;

    //for photo album
    readonly SortedDictionary<int, PhotoEntry> albumPhotos = new SortedDictionary<int, PhotoEntry>();
    //PhotoEntry selectedPhotos;
    RectTransform albumGrid;
    TMP_Text albumCountText;
    TMP_Text albumEmptyText;

    const int TabCount = 5;
    GameObject window;
    GameObject hudChecklistPanel;
    Transform hudChecklistList;
    TMP_Text hudToggleLabel;
    bool hudObjectivesExpanded = true;
    GameObject dialoguePanel;
    TMP_Text dialogueSpeaker, dialogueBody;
    string dialogueSource;
    float dialogueClearTime;
    bool shownShipIntro;
    bool shownOutsideIntro;
    readonly GameObject[] pages = new GameObject[TabCount];
    readonly Image[] tabImgs = new Image[TabCount];
    RectTransform grid;
    Image detailIcon;
    TMP_Text title, type, desc, statusText, objText, controlsText, volLabel, sensLabel;
    Button useBtn;
    string statusMessage = "";
    Color statusColor = new Color(0.4f, 1f, 0.6f);
    readonly Dictionary<string, TMP_Text> bindLabels = new Dictionary<string, TMP_Text>();
    string rebinding;
    int rebindFrame;
    bool cursorSaved;
    CursorLockMode prevLock;
    bool prevVisible;
    bool timePaused;
    float prevTimeScale = 1f;

    static readonly Color PanelCol = new Color(0.03f, 0.08f, 0.13f, 0.95f);
    static readonly Color DarkCol = new Color(0f, 0f, 0f, 0.35f);
    static readonly Color SlotCol = new Color(0.10f, 0.25f, 0.35f, 1f);
    static readonly Color SelCol = new Color(0.20f, 0.60f, 0.80f, 1f);

    // ================= KEY BINDINGS =================
    public static readonly string[] Actions =
        { "Move Forward", "Move Back", "Move Left", "Move Right", "Jump", "Strafe", "Crouch", "Interact", "Inventory", "Photo" };
#if ENABLE_INPUT_SYSTEM
    static readonly string[] DefaultKeys = { "W", "S", "A", "D", "Space", "LeftShift", "LeftCtrl", "E", "I", "C" };
#else
    static readonly string[] DefaultKeys = { "W", "S", "A", "D", "Space", "LeftShift", "LeftControl", "E", "I", "C" };
#endif
    static Dictionary<string, string> binds;

    static string NormalizeKeyName(string keyName)
    {
        if (string.IsNullOrEmpty(keyName)) return "";
#if ENABLE_INPUT_SYSTEM
        if (keyName == "LeftControl") return "LeftCtrl";
        if (keyName == "RightControl") return "RightCtrl";
        if (keyName == "Return") return "Enter";
#else
        if (keyName == "LeftCtrl") return "LeftControl";
        if (keyName == "RightCtrl") return "RightControl";
        if (keyName == "Enter") return "Return";
#endif
        return keyName;
    }

    static void LoadBinds()
    {
        binds = new Dictionary<string, string>();
        for (int i = 0; i < Actions.Length; i++)
            binds[Actions[i]] = NormalizeKeyName(PlayerPrefs.GetString("bind_" + Actions[i], DefaultKeys[i]));
    }

    public static string Bound(string action)
    {
        if (binds == null) LoadBinds();
        string k;
        return binds.TryGetValue(action, out k) ? k : "";
    }

    static void SetBind(string action, string key)
    {
        if (binds == null) LoadBinds();
        string old = binds[action];
        foreach (var a in Actions)               // if another action uses this key, swap
            if (a != action && binds[a] == key) { binds[a] = old; PlayerPrefs.SetString("bind_" + a, old); }
        binds[action] = key;
        PlayerPrefs.SetString("bind_" + action, key);
        PlayerPrefs.Save();
    }

    static void ResetBinds()
    {
        foreach (var a in Actions) PlayerPrefs.DeleteKey("bind_" + a);
        LoadBinds();
    }

    // use these from your player scripts: InventoryManager.Pressed("Jump")
    public static bool Pressed(string action) { return Down(Bound(action)); }
    public static bool Held(string action) { return Hold(Bound(action)); }

    static bool Down(string keyName)
    {
        keyName = NormalizeKeyName(keyName);
#if ENABLE_INPUT_SYSTEM
        Key k;
        var kb = Keyboard.current;
        return kb != null && System.Enum.TryParse<Key>(keyName, out k) && k != Key.None && kb[k].wasPressedThisFrame;
#else
        KeyCode k;
        return System.Enum.TryParse<KeyCode>(keyName, out k) && k != KeyCode.None && Input.GetKeyDown(k);
#endif
    }

    static bool Hold(string keyName)
    {
        keyName = NormalizeKeyName(keyName);
#if ENABLE_INPUT_SYSTEM
        Key k;
        var kb = Keyboard.current;
        return kb != null && System.Enum.TryParse<Key>(keyName, out k) && k != Key.None && kb[k].isPressed;
#else
        KeyCode k;
        return System.Enum.TryParse<KeyCode>(keyName, out k) && k != KeyCode.None && Input.GetKey(k);
#endif
    }

    static string PollAnyKey()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return null;
        foreach (var kc in kb.allKeys)
            if (kc.keyCode != Key.None && kc.wasPressedThisFrame) return kc.keyCode.ToString();
        return null;
#else
        foreach (KeyCode kc in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (kc == KeyCode.None) continue;
            string n = kc.ToString();
            if (n.StartsWith("Mouse") || n.StartsWith("Joystick")) continue;
            if (Input.GetKeyDown(kc)) return n;
        }
        return null;
#endif
    }

    // ================= DEFAULT OBJECTIVES =================
    static MenuSubTask T(string id, string text, int req = 1)
    {
        return new MenuSubTask { id = id, text = text, required = req };
    }

    static MenuObjective[] DefaultObjectives()
    {
        return new[]
        {

            new MenuObjective
            {
                title = "Repair the ship generator",
                overview = "The ship generator is badly damaged. Venture outside and find the resource that will restore its functionality for takeoff.",
                subtasks = new[]
                {
                    T("collect_gen", "Collect the generator electricity source", 1),
                    T("gen", "Repair the generator inside the ship"),
                }
            },
            new MenuObjective
            {
                title = "Repair the ship navigation",
                overview = "The ship's navigation screen was split apart. Venture outside and find the resource that will restore its functionality for takeoff.",
                subtasks = new[]
                {
                    T("collect_nav_conductor", "Collect the navigation conductor panel", 1),
                    T("collect_nav_screen", "Collect the navigation screen panel", 1),
                    T("nav", "Repair the navigation panel"),
                }
            },
            new MenuObjective
            {
                title = "Repair the ships' engine",
                overview = "The ship's engine components have been scattered. Venture outside and find the resource that will restore its functionality for takeoff.",
                subtasks = new[]
                {
                    T("collect_engine_cog", "Collect the engine cog", 1),
                    T("collect_engine_motor", "Collect the engine motor", 1),
                    T("engine", "Repair the engine"),
                }
            },
            
        };
    }

    // ================= LIFECYCLE =================
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (transform.parent != null) transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // Subscribe to scene loads so each environment can display its intro dialogue
        SceneManager.sceneLoaded += OnSceneLoaded;

        Sensitivity = PlayerPrefs.GetFloat("sens", 1f);
        AudioListener.volume = PlayerPrefs.GetFloat("vol", 1f);
        Build();
        Refresh();
        RefreshObjectives();
        RefreshBindLabels();
        ShowTab(0);
        SetOpen(startOpen);

        // Trigger intro dialogue for whichever gameplay scene we start in
        ShowSceneIntro(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        if (rebinding != null) { HandleRebind(); return; }

        if (Pressed("Inventory")) SetOpen(!window.activeSelf);
        else if (window.activeSelf && Down("Escape")) SetOpen(false);
        else if (!window.activeSelf && Down("O")) ToggleHudChecklist();

        // Automatically hide timed dialogue messages once their duration expires
        if (!IsOpen && dialoguePanel != null && dialoguePanel.activeSelf && dialogueClearTime > 0f && Time.time >= dialogueClearTime)
        {
            dialoguePanel.SetActive(false);
            dialogueBody.text = "";
            dialogueSource = null;
            dialogueClearTime = 0f;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ShowSceneIntro(scene.name);
    }

    void ShowSceneIntro(string sceneName)
    {
        if ((sceneName == "newShipEnv" || sceneName == "ShipEnv") && !shownShipIntro)
        {
            shownShipIntro = true;
            ShowDialogue(
                "SUIT AI",
                "You awaken aboard your damaged ship with fragmented memories. Search the ship and the alien terrain outside to recover parts and restore all systems.",
                7f,
                "intro_ship");
        }
        else if (sceneName == "OutsideEnv" && !shownOutsideIntro)
        {
            shownOutsideIntro = true;
            ShowDialogue(
                "SUIT AI",
                "You've stepped outside onto the alien surface. Oxygen is limited—watch your suit supply, avoid aggravating the creatures, and recover the scattered ship parts.",
                8f,
                "intro_outside");
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (timePaused)
        {
            Time.timeScale = prevTimeScale;
            timePaused = false;
        }
        if (Instance == this)
        {
            IsOpen = false;
            Instance = null;
        }
    }

    // ================= PUBLIC API =================
    public void AddItem(ItemData d, int n = 1)
    {
        if (d == null || n <= 0) return;
        items[d] = (items.ContainsKey(d) ? items[d] : 0) + n;
        Refresh();
    }

    public void RemoveItem(ItemData d, int n = 1)
    {
        if (!items.ContainsKey(d)) return;
        items[d] -= n;
        if (items[d] <= 0) { items.Remove(d); if (selected == d) selected = null; }
        Refresh();
    }

    public bool HasItem(ItemData d)
    {
        return d != null && items.TryGetValue(d, out int count) && count > 0;
    }

    public void AddPhoto(int id, Sprite sprite, string caption)
    {
        if (sprite == null) return;
        albumPhotos[id] = new PhotoEntry { id = id, sprite = sprite, caption = caption };
        RefreshAlbum();
    }

    public static void ShowDialogue(string speaker, string message, float duration = 0f, string sourceId = null)
    {
        if (Instance == null || Instance.dialoguePanel == null) return;
        if (string.IsNullOrEmpty(message))
        {
            ClearDialogue(sourceId);
            return;
        }

        Instance.dialogueSource = sourceId;
        Instance.dialogueClearTime = duration > 0f ? Time.time + duration : 0f;
        Instance.dialogueSpeaker.text = string.IsNullOrEmpty(speaker) ? "SHIP LOG" : speaker.ToUpperInvariant();
        Instance.dialogueBody.text = message;
        Instance.dialoguePanel.SetActive(!IsOpen);
    }

    public static void ClearDialogue(string sourceId = null)
    {
        if (Instance == null || Instance.dialoguePanel == null) return;
        if (!string.IsNullOrEmpty(sourceId) && Instance.dialogueSource != sourceId) return;

        Instance.dialogueSource = null;
        Instance.dialogueClearTime = 0f;
        Instance.dialogueBody.text = "";
        Instance.dialoguePanel.SetActive(false);
    }

    MenuSubTask Find(string id)
    {
        foreach (var o in objectives)
        {
            if (o.subtasks == null) continue;
            foreach (var s in o.subtasks) if (s.id == id) return s;
        }
        Debug.LogWarning("InventoryManager: no subtask with id '" + id + "'");
        return null;
    }

    public void SetProgress(string id, int value)
    {
        var s = Find(id);
        if (s == null) return;
        s.progress = Mathf.Clamp(value, 0, s.required);
        RefreshObjectives();
    }

    public void AddProgress(string id, int amount = 1)
    {
        var s = Find(id);
        if (s != null) SetProgress(id, s.progress + amount);
    }

    public void CompleteSubtask(string id)
    {
        var s = Find(id);
        if (s != null) SetProgress(id, s.required);
    }

    // ================= UI HELPERS =================
    RectTransform R(string n, Transform p, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var rt = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(p, false);
        rt.anchorMin = amin; rt.anchorMax = amax;
        rt.offsetMin = omin; rt.offsetMax = omax;
        return rt;
    }

    Image Box(RectTransform rt, Color c)
    {
        var i = rt.gameObject.AddComponent<Image>();
        i.color = c;
        return i;
    }

    TMP_Text Txt(RectTransform rt, float size, TextAlignmentOptions al, string s = "")
    {
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.fontSize = size; t.alignment = al; t.color = Color.white;
        t.raycastTarget = false; t.text = s;
        return t;
    }

    Button Btn(RectTransform rt, Color c, string label, UnityAction action)
    {
        var img = Box(rt, c);
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(action);
        Txt(R("Label", rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 20, TextAlignmentOptions.Center, label);
        return b;
    }

    // scrollable text box (used for Objectives and Controls)
    TMP_Text ScrollText(RectTransform page, float size)
    {
        var root = R("Scroll", page, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Box(root, DarkCol);
        var view = R("View", root, Vector2.zero, Vector2.one, new Vector2(14, 10), new Vector2(-14, -10));
        view.gameObject.AddComponent<RectMask2D>();
        var content = R("Content", view, new Vector2(0, 1), Vector2.one, Vector2.zero, Vector2.zero);
        content.pivot = new Vector2(0.5f, 1);
        var t = Txt(content, size, TextAlignmentOptions.TopLeft);
        t.richText = true;
        var fit = content.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var sr = root.gameObject.AddComponent<ScrollRect>();
        sr.viewport = view; sr.content = content;
        sr.horizontal = false; sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 30f;
        return t;
    }

    Slider MakeSlider(RectTransform parent, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax,
                      float min, float max, float val, UnityAction<float> onChange)
    {
        var root = R("Slider", parent, amin, amax, omin, omax);
        Box(root, Color.clear);   // makes the whole bar clickable
        Box(R("Background", root, new Vector2(0, 0.25f), new Vector2(1, 0.75f), Vector2.zero, Vector2.zero), SlotCol);
        var fillArea = R("FillArea", root, new Vector2(0, 0.25f), new Vector2(1, 0.75f), Vector2.zero, Vector2.zero);
        var fill = R("Fill", fillArea, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Box(fill, SelCol);
        var handleArea = R("HandleArea", root, Vector2.zero, Vector2.one, new Vector2(10, 0), new Vector2(-10, 0));
        var handle = R("Handle", handleArea, Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero);
        handle.sizeDelta = new Vector2(20, 0);
        var hImg = Box(handle, Color.white);

        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill; s.handleRect = handle; s.targetGraphic = hImg;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = min; s.maxValue = max;
        s.SetValueWithoutNotify(val);
        s.onValueChanged.AddListener(onChange);
        return s;
    }

    // ================= BUILD UI =================
    void Build()
    {
        var cgo = new GameObject("InventoryCanvas");
        cgo.transform.SetParent(transform, false);
        var cv = cgo.AddComponent<Canvas>();
        cv.renderMode = RenderMode.ScreenSpaceOverlay;
        cv.sortingOrder = 500;
        var sc = cgo.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1280, 720);
        sc.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();

        var wrt = R("Window", cgo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-450, -260), new Vector2(450, 260));
        Box(wrt, PanelCol);
        window = wrt.gameObject;

        string[] names = { "INVENTORY", "OBJECTIVES", "CONTROLS", "SETTINGS", "ALBUM" };
        for (int i = 0; i < TabCount; i++)
        {
            int idx = i;
            var trt = R("Tab" + i, wrt, new Vector2(0, 1), new Vector2(0, 1),
                        new Vector2(12 + i * 156, -52), new Vector2(162 + i * 156, -12));
            var b = Btn(trt, SlotCol, names[i], () => ShowTab(idx));
            tabImgs[i] = (Image)b.targetGraphic;
            pages[i] = R("Page" + i, wrt, Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-12, -60)).gameObject;
        }

        BuildInventoryPage((RectTransform)pages[0].transform);
        objText = ScrollText((RectTransform)pages[1].transform, 20);
        controlsText = ScrollText((RectTransform)pages[2].transform, 22);
        BuildSettingsPage((RectTransform)pages[3].transform);
        //album
        BuildAlbumPage((RectTransform)pages[4].transform);

        BuildHudChecklist(cgo.transform);
        BuildDialogueBox(cgo.transform);
    }

    void BuildHudChecklist(Transform canvasRoot)
    {
        var panel = R("HudObjectivesPanel", canvasRoot, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, Vector2.zero);
        panel.pivot = new Vector2(0, 1);
        panel.anchoredPosition = new Vector2(16, -16);
        panel.sizeDelta = new Vector2(360, 0);
        Box(panel, new Color(PanelCol.r, PanelCol.g, PanelCol.b, 0.88f));

        var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 10, 10);
        vlg.spacing = 6;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var fit = panel.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Clickable header bar that folds/unfolds the objectives checklist
        var headerRt = R("Header", panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var headerBg = Box(headerRt, SlotCol);
        var headerBtn = headerRt.gameObject.AddComponent<Button>();
        headerBtn.targetGraphic = headerBg;
        headerBtn.onClick.AddListener(ToggleHudChecklist);
        var headerLayout = headerRt.gameObject.AddComponent<LayoutElement>();
        headerLayout.preferredHeight = 26;

        var headerTxt = Txt(R("Title", headerRt, Vector2.zero, Vector2.one, new Vector2(8, 0), new Vector2(-36, 0)),
                            14, TextAlignmentOptions.MidlineLeft, "OBJECTIVES  (O)");
        headerTxt.fontStyle = FontStyles.Bold;
        headerTxt.color = new Color(0.5f, 0.85f, 1f);

        hudToggleLabel = Txt(R("Toggle", headerRt, new Vector2(1, 0), Vector2.one, new Vector2(-34, 0), new Vector2(-8, 0)),
                             14, TextAlignmentOptions.MidlineRight, "[-]");
        hudToggleLabel.fontStyle = FontStyles.Bold;
        hudToggleLabel.color = new Color(0.5f, 0.85f, 1f);

        var listRt = R("List", panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var listVlg = listRt.gameObject.AddComponent<VerticalLayoutGroup>();
        listVlg.spacing = 6;
        listVlg.childControlWidth = true;
        listVlg.childControlHeight = true;
        listVlg.childForceExpandWidth = true;
        listVlg.childForceExpandHeight = false;
        var listFit = listRt.gameObject.AddComponent<ContentSizeFitter>();
        listFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        hudChecklistPanel = panel.gameObject;
        hudChecklistList = listRt;
    }

    // Folds the HUD objectives list up or unfolds it down
    public void ToggleHudChecklist()
    {
        hudObjectivesExpanded = !hudObjectivesExpanded;
        if (hudChecklistList != null)
            hudChecklistList.gameObject.SetActive(hudObjectivesExpanded);
        if (hudToggleLabel != null)
            hudToggleLabel.text = hudObjectivesExpanded ? "[-]" : "[+]";
    }

    void BuildDialogueBox(Transform canvasRoot)
    {
        var panel = R("HudDialoguePanel", canvasRoot, new Vector2(0.5f, 0), new Vector2(0.5f, 0), Vector2.zero, Vector2.zero);
        panel.pivot = new Vector2(0.5f, 0);
        panel.anchoredPosition = new Vector2(0, 20);
        panel.sizeDelta = new Vector2(760, 118);
        Box(panel, new Color(PanelCol.r, PanelCol.g, PanelCol.b, 0.92f));

        var headerRt = R("SpeakerBar", panel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -34), new Vector2(-10, -8));
        var headerBg = Box(headerRt, SlotCol);
        headerBg.raycastTarget = false;
        dialogueSpeaker = Txt(R("Speaker", headerRt, Vector2.zero, Vector2.one, new Vector2(10, 0), new Vector2(-10, 0)),
                              15, TextAlignmentOptions.MidlineLeft, "SHIP LOG");
        dialogueSpeaker.fontStyle = FontStyles.Bold;
        dialogueSpeaker.color = new Color(0.5f, 0.85f, 1f);

        var bodyBg = R("BodyBg", panel, Vector2.zero, Vector2.one, new Vector2(10, 10), new Vector2(-10, -40));
        var bodyImg = Box(bodyBg, DarkCol);
        bodyImg.raycastTarget = false;
        dialogueBody = Txt(R("BodyText", bodyBg, Vector2.zero, Vector2.one, new Vector2(12, 8), new Vector2(-12, -8)),
                           17, TextAlignmentOptions.TopLeft, "");
        dialogueBody.enableWordWrapping = true;
        dialogueBody.richText = true;

        dialoguePanel = panel.gameObject;
        dialoguePanel.SetActive(false);
    }

    void BuildInventoryPage(RectTransform p)
    {
        var left = R("Slots", p, Vector2.zero, new Vector2(0.5f, 1), Vector2.zero, new Vector2(-4, 0));
        Box(left, DarkCol);
        grid = R("Grid", left, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var g = grid.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = new Vector2(64, 64);
        g.spacing = new Vector2(8, 8);
        g.padding = new RectOffset(8, 8, 8, 8);

        var right = R("Details", p, new Vector2(0.5f, 0), Vector2.one, new Vector2(4, 0), Vector2.zero);
        Box(right, DarkCol);

        detailIcon = Box(R("Icon", right, new Vector2(0, 1), new Vector2(0, 1), new Vector2(12, -92), new Vector2(92, -12)), Color.white);
        detailIcon.preserveAspect = true;
        title = Txt(R("Title", right, new Vector2(0, 1), Vector2.one, new Vector2(12, -130), new Vector2(-12, -98)), 26, TextAlignmentOptions.Left);
        type = Txt(R("Type", right, new Vector2(0, 1), Vector2.one, new Vector2(12, -158), new Vector2(-12, -132)), 18, TextAlignmentOptions.Left);
        type.color = new Color(0.5f, 0.85f, 1f);
        desc = Txt(R("Desc", right, Vector2.zero, Vector2.one, new Vector2(12, 92), new Vector2(-12, -164)), 18, TextAlignmentOptions.TopLeft);
        statusText = Txt(R("Status", right, Vector2.zero, new Vector2(1, 0), new Vector2(12, 56), new Vector2(-12, 90)), 15, TextAlignmentOptions.BottomLeft);
        statusText.color = new Color(1f, 0.82f, 0.5f);
        useBtn = Btn(R("Use", right, Vector2.zero, new Vector2(1, 0), new Vector2(12, 12), new Vector2(-12, 52)),
                     new Color(0.1f, 0.4f, 0.55f), "USE", UseSelected);
    }

    void BuildSettingsPage(RectTransform p)
    {
        // ---- left: audio + mouse ----
        var left = R("Sliders", p, Vector2.zero, new Vector2(0.45f, 1), Vector2.zero, new Vector2(-4, 0));
        Box(left, DarkCol);

        volLabel = Txt(R("VolLabel", left, new Vector2(0, 1), Vector2.one, new Vector2(16, -46), new Vector2(-16, -16)),
                       22, TextAlignmentOptions.MidlineLeft);
        MakeSlider(left, new Vector2(0, 1), Vector2.one, new Vector2(16, -88), new Vector2(-16, -56),
                   0f, 1f, AudioListener.volume, SetVolume);
        SetVolume(AudioListener.volume);

        sensLabel = Txt(R("SensLabel", left, new Vector2(0, 1), Vector2.one, new Vector2(16, -146), new Vector2(-16, -116)),
                        22, TextAlignmentOptions.MidlineLeft);
        MakeSlider(left, new Vector2(0, 1), Vector2.one, new Vector2(16, -188), new Vector2(-16, -156),
                   0.1f, 3f, Sensitivity, SetSens);
        SetSens(Sensitivity);

        // ---- right: key bindings ----
        var right = R("Keys", p, new Vector2(0.45f, 0), Vector2.one, new Vector2(4, 0), Vector2.zero);
        Box(right, DarkCol);
        Txt(R("Header", right, new Vector2(0, 1), Vector2.one, new Vector2(16, -46), new Vector2(-16, -16)),
            22, TextAlignmentOptions.MidlineLeft, "KEY BINDINGS  (click, then press a key)");

        for (int i = 0; i < Actions.Length; i++)
        {
            string a = Actions[i];
            float top = -50 - i * 33;
            var row = R("Row" + i, right, new Vector2(0, 1), Vector2.one, new Vector2(16, top - 29), new Vector2(-16, top));
            Txt(R("Name", row, Vector2.zero, new Vector2(0.55f, 1), Vector2.zero, Vector2.zero), 17, TextAlignmentOptions.MidlineLeft, a);
            var b = Btn(R("Key", row, new Vector2(0.55f, 0), Vector2.one, Vector2.zero, Vector2.zero), SlotCol, "", () => StartRebind(a));
            var lbl = b.GetComponentInChildren<TMP_Text>();
            lbl.fontSize = 17;
            bindLabels[a] = lbl;
        }

        Btn(R("Reset", right, Vector2.zero, new Vector2(1, 0), new Vector2(16, 12), new Vector2(-16, 52)),
            new Color(0.1f, 0.4f, 0.55f), "RESET TO DEFAULTS", () => { ResetBinds(); RefreshBindLabels(); RefreshControls(); });
    }

    void BuildAlbumPage(RectTransform p)
    {
        //top bar showing total photos captured
        albumCountText = Txt(
            R("AlbumCount", p, new Vector2(0, 1), new Vector2(1, 1), new Vector2(4, -30), new Vector2(-4, 0)),
            20, TextAlignmentOptions.MidlineLeft, "PHOTOS: 0");
        albumCountText.color = new Color(0.5f, 0.85f, 1f);
        albumCountText.fontStyle = FontStyles.Bold;

        //scrollable container (mirrors your partner's ScrollText setup)
        var root = R("AlbumScroll", p, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0, -36));
        Box(root, DarkCol);

        var view = R("View", root, Vector2.zero, Vector2.one, new Vector2(14, 10), new Vector2(-14, -10));
        view.gameObject.AddComponent<RectMask2D>();

        albumGrid = R("AlbumGrid", view, new Vector2(0, 1), Vector2.one, Vector2.zero, Vector2.zero);
        albumGrid.pivot = new Vector2(0.5f, 1);

        var g = albumGrid.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = new Vector2(260, 210);
        g.spacing = new Vector2(12, 12);
        g.padding = new RectOffset(10, 10, 10, 10);
        g.childAlignment = TextAnchor.UpperLeft;
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = 3;

        var fit = albumGrid.gameObject.AddComponent<ContentSizeFitter>();
        fit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var sr = root.gameObject.AddComponent<ScrollRect>();
        sr.viewport = view;
        sr.content = albumGrid;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 30f;

        //empty message kept outside albumGrid so RefreshAlbum() doesn't destroy it
        albumEmptyText = Txt(
            R("AlbumEmpty", root, Vector2.zero, Vector2.one, new Vector2(20, 20), new Vector2(-20, -20)),
            20, TextAlignmentOptions.Center, "");
        albumEmptyText.color = new Color(0.7f, 0.7f, 0.7f);

        RefreshAlbum();
    }

    void RefreshAlbum()
    {
        if (albumGrid == null) return;

        foreach (Transform c in albumGrid)
        {
            c.gameObject.SetActive(false);
            Destroy(c.gameObject);
        }

        if (albumCountText != null)
            albumCountText.text = "PHOTOS: " + albumPhotos.Count;

        if (albumEmptyText != null)
        {
            bool empty = albumPhotos.Count == 0;
            albumEmptyText.gameObject.SetActive(empty);
            if (empty)
                albumEmptyText.text = "No photos yet. Press " + Bound("Photo") + " to take a photo.";
        }

        foreach (var kv in albumPhotos)
        {
            PhotoEntry entry = kv.Value;

            var card = R("PhotoCard_" + entry.id, albumGrid, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var cardBg = Box(card, SlotCol);
            cardBg.raycastTarget = false;

            // Photo ID label
            var idTxt = Txt(
                R("Id", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -26), new Vector2(-8, -6)),
                15, TextAlignmentOptions.MidlineLeft, "PHOTO #" + entry.id);
            idTxt.fontStyle = FontStyles.Bold;
            idTxt.color = new Color(0.5f, 0.85f, 1f);

            // Dark frame + screenshot image
            var frame = R("Frame", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -156), new Vector2(-8, -30));
            var frameBg = Box(frame, DarkCol);
            frameBg.raycastTarget = false;

            var img = Box(R("Image", frame, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), Color.white);
            img.sprite = entry.sprite;
            img.enabled = entry.sprite != null;
            img.preserveAspect = true;
            img.raycastTarget = false;

            // Caption underneath
            var capTxt = Txt(
                R("Caption", card, Vector2.zero, new Vector2(1, 0), new Vector2(8, 6), new Vector2(-8, 48)),
                13, TextAlignmentOptions.TopLeft, string.IsNullOrEmpty(entry.caption) ? "" : entry.caption);
            capTxt.enableWordWrapping = true;
        }
    }

    // ================= SETTINGS LOGIC =================
    void SetVolume(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat("vol", v);
        volLabel.text = "VOLUME   " + Mathf.RoundToInt(v * 100) + "%";
    }

    void SetSens(float v)
    {
        Sensitivity = v;
        PlayerPrefs.SetFloat("sens", v);
        sensLabel.text = "MOUSE SENSITIVITY   " + v.ToString("0.0") + "x";
    }

    void StartRebind(string action)
    {
        rebinding = action;
        rebindFrame = Time.frameCount;
        bindLabels[action].text = "press a key...";
    }

    void HandleRebind()
    {
        if (Time.frameCount == rebindFrame) return;
        string k = PollAnyKey();
        if (k == null) return;
        if (k != "Escape") SetBind(rebinding, k);   // Escape cancels
        rebinding = null;
        RefreshBindLabels();
        RefreshControls();
    }

    void RefreshBindLabels()
    {
        foreach (var a in Actions)
            if (bindLabels.ContainsKey(a)) bindLabels[a].text = Bound(a);
    }

    // ================= PAGE CONTENT =================
    void ShowTab(int idx)
    {
        for (int i = 0; i < TabCount; i++)
        {
            pages[i].SetActive(i == idx);
            tabImgs[i].color = i == idx ? SelCol : SlotCol;
        }
        if (idx == 1) RefreshObjectives();
        if (idx == 2) RefreshControls();
        if (idx == 4) RefreshAlbum();
    }

    void RefreshObjectives()
    {
        if (objText == null) return;
        int total = 0, done = 0;
        foreach (var o in objectives)
            if (o.subtasks != null) foreach (var s in o.subtasks) { total++; if (s.Done) done++; }

        var sb = new StringBuilder();
        sb.AppendLine("<color=#999999>Tasks complete: " + done + " / " + total + "</color>");
        sb.AppendLine();

        foreach (var o in objectives)
        {
            int d = 0, n = o.subtasks == null ? 0 : o.subtasks.Length;
            if (n > 0) foreach (var s in o.subtasks) if (s.Done) d++;
            string col = (n > 0 && d == n) ? "#66FF99" : "#7FD8FF";

            sb.AppendLine("<size=130%><color=" + col + ">" + o.title.ToUpper() + "</color></size>   <color=#999999>(" + d + "/" + n + ")</color>");
            sb.AppendLine("<color=#BBBBBB>" + o.overview + "</color>");
            sb.AppendLine();
            if (o.subtasks != null)
                foreach (var s in o.subtasks)
                {
                    string prog = s.required > 1 ? "  (" + Mathf.Min(s.progress, s.required) + "/" + s.required + ")" : "";
                    sb.AppendLine(s.Done
                        ? "   <color=#66FF99>[x]  " + s.text + prog + "</color>"
                        : "   [  ]  " + s.text + prog);
                }
            sb.AppendLine();
            sb.AppendLine();
        }
        objText.text = sb.ToString();
        RefreshHudChecklist();
    }

    // Rebuilds the top-left HUD checklist so only a singular MenuObjective is displayed at a time
    void RefreshHudChecklist()
    {
        if (hudChecklistList == null) return;

        foreach (Transform c in hudChecklistList)
        {
            c.gameObject.SetActive(false);
            Destroy(c.gameObject);
        }

        if (objectives == null || objectives.Length == 0) return;

        // Pick the single active objective: the first incomplete objective after passive survival (index 0),
        // or the last objective if all are completed.
        MenuObjective activeObj = null;
        bool activeDone = false;
        int activeDoneCount = 0;
        int activeTotalCount = 0;

        for (int i = 0; i < objectives.Length; i++)
        {
            var o = objectives[i];
            if (o == null) continue;
            // Skip passive survival objective (index 0) so repair objectives are tracked sequentially
            if (i == 0 && objectives.Length > 1) continue;

            int d = 0, n = o.subtasks == null ? 0 : o.subtasks.Length;
            if (n > 0) foreach (var s in o.subtasks) if (s.Done) d++;
            bool objDone = n > 0 && d == n;

            activeObj = o;
            activeDone = objDone;
            activeDoneCount = d;
            activeTotalCount = n;

            if (!objDone) break;
        }

        if (activeObj == null) return;

        var card = R("ObjectiveCard", hudChecklistList, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var cardImg = Box(card, DarkCol);
        cardImg.raycastTarget = false;

        var vlg = card.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(8, 8, 6, 6);
        vlg.spacing = 3;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var fit = card.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        string titleColor = activeDone ? "#66FF99" : "#7FD8FF";
        string titleMark = activeDone ? "[x]" : "[ ]";
        var titleTxt = Txt(R("ObjTitle", card, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero),
                           14, TextAlignmentOptions.TopLeft,
                           "<color=" + titleColor + ">" + titleMark + "  " + activeObj.title + "</color>  <color=#999999>(" + activeDoneCount + "/" + activeTotalCount + ")</color>");
        titleTxt.richText = true;
        titleTxt.fontStyle = FontStyles.Bold;
        titleTxt.enableWordWrapping = true;

        if (activeObj.subtasks != null)
        {
            // Within the active objective, show completed subtasks and only the next incomplete subtask
            bool shownNextSubtask = false;
            foreach (var s in activeObj.subtasks)
            {
                if (!s.Done)
                {
                    if (shownNextSubtask) continue;
                    shownNextSubtask = true;
                }

                string prog = s.required > 1 ? " (" + Mathf.Min(s.progress, s.required) + "/" + s.required + ")" : "";
                string line = s.Done
                    ? "<color=#66FF99>  [x] " + s.text + prog + "</color>"
                    : "<color=#E6EEF5>  [ ] " + s.text + prog + "</color>";
                var subTxt = Txt(R("SubTask", card, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero),
                                 13, TextAlignmentOptions.TopLeft, line);
                subTxt.richText = true;
                subTxt.enableWordWrapping = true;
            }
        }
    }

    void RefreshControls()
    {
        if (controlsText == null) return;
        var sb = new StringBuilder();
        sb.AppendLine("<size=130%><color=#7FD8FF>KEYBOARD CONTROLS</color></size>");
        sb.AppendLine();
        foreach (var a in Actions)
            sb.AppendLine(a + "<pos=45%><color=#FFD27F>" + Bound(a) + "</color>");
        sb.AppendLine();
        sb.AppendLine("Look around<pos=45%><color=#FFD27F>Mouse</color>");
        sb.AppendLine("Close menu<pos=45%><color=#FFD27F>Escape</color>");
        sb.AppendLine();
        sb.AppendLine("<color=#999999>Change keys in the SETTINGS tab.</color>");
        controlsText.text = sb.ToString();
    }

    // ================= WINDOW =================
    void SetOpen(bool open)
    {
        window.SetActive(open);
        IsOpen = open;
        if (hudChecklistPanel != null) hudChecklistPanel.SetActive(!open);
        if (dialoguePanel != null)
            dialoguePanel.SetActive(!open && dialogueBody != null && !string.IsNullOrEmpty(dialogueBody.text));

        if (open)
        {
            if (!timePaused)
            {
                prevTimeScale = Time.timeScale <= 0f ? 1f : Time.timeScale;
                Time.timeScale = 0f;
                timePaused = true;
            }
            if (!cursorSaved) { prevLock = Cursor.lockState; prevVisible = Cursor.visible; cursorSaved = true; }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            statusMessage = "";
            Refresh();
        }
        else
        {
            rebinding = null;
            RefreshBindLabels();
            if (timePaused)
            {
                Time.timeScale = prevTimeScale;
                timePaused = false;
            }
            if (cursorSaved) { Cursor.lockState = prevLock; Cursor.visible = prevVisible; }
            if (RepairPanel.ActivePanel != null) RepairPanel.ActivePanel.RefreshPrompt();
        }
    }

    static bool IsMedKit(ItemData d)
    {
        if (d == null) return false;
        string t = (d.itemType ?? "").ToLowerInvariant();
        string n = (d.itemName ?? "").ToLowerInvariant();
        return t.Contains("health") || n.Contains("med");
    }

    // ================= INVENTORY =================
    void Refresh()
    {
        foreach (Transform c in grid) { c.gameObject.SetActive(false); Destroy(c.gameObject); }

        foreach (var kv in items)
        {
            ItemData d = kv.Key;
            var rt = R("Slot", grid, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bg = Box(rt, d == selected ? SelCol : SlotCol);
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(() => { selected = d; statusMessage = ""; Refresh(); });

            var ic = Box(R("Icon", rt, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6)), Color.white);
            ic.sprite = d.icon; ic.enabled = d.icon != null;
            ic.preserveAspect = true; ic.raycastTarget = false;

            Txt(R("Count", rt, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-4, -2)),
                16, TextAlignmentOptions.BottomRight, kv.Value > 1 ? kv.Value.ToString() : "");
        }

        bool has = selected != null;
        bool canUseSelected = has && (IsMedKit(selected) || (RepairPanel.ActivePanel != null && RepairPanel.ActivePanel.NeedsItem(selected)));
        detailIcon.enabled = has && selected.icon != null;
        if (has) detailIcon.sprite = selected.icon;
        title.text = has ? (string.IsNullOrEmpty(selected.itemName) ? selected.name : selected.itemName) : "";
        type.text = has ? selected.itemType : "";
        desc.text = has ? selected.description : "Select an item";
        useBtn.interactable = canUseSelected;

        if (!string.IsNullOrEmpty(statusMessage))
        {
            statusText.text = statusMessage;
            statusText.color = statusColor;
        }
        else if (has)
        {
            if (RepairPanel.ActivePanel != null && RepairPanel.ActivePanel.NeedsItem(selected))
            {
                statusText.text = "Ready to use on " + RepairPanel.ActivePanel.panelName + " repair panel.";
                statusText.color = new Color(0.4f, 1f, 0.6f);
            }
            else if (IsMedKit(selected))
            {
                statusText.text = "Restores health when equipped/used.";
                statusText.color = new Color(0.5f, 0.85f, 1f);
            }
            else
            {
                var panel = RepairPanel.FindPanelNeedingItem(selected);
                statusText.text = panel != null
                    ? "Move near the " + panel.panelName + " repair panel inside the ship to use."
                    : "Can only be applied to a matching repair panel inside the ship.";
                statusText.color = new Color(1f, 0.82f, 0.5f);
            }
        }
        else
        {
            statusText.text = "";
        }
    }

    void UseSelected()
    {
        if (selected == null) return;
        var d = selected;
        string displayName = string.IsNullOrEmpty(d.itemName) ? d.name : d.itemName;

        // 1. Repair panel currently near the player (only place ship resources can be applied)
        if (RepairPanel.ActivePanel != null && RepairPanel.ActivePanel.NeedsItem(d))
        {
            var panel = RepairPanel.ActivePanel;
            if (panel.TryUseItem(d))
            {
                statusColor = new Color(0.4f, 1f, 0.6f);
                statusMessage = panel.IsRepaired
                    ? panel.panelName + " repaired!"
                    : "Used " + displayName + " on " + panel.panelName + ".";
                RemoveItem(d, 1);
                return;
            }
        }

        // 2. Med kit: increases player health when equipped/used
        if (IsMedKit(d))
        {
            var ph = FindAnyObjectByType<PlayerHealth>();
            if (ph != null)
                ph.Heal(ph.MaxHealth);
            CompleteSubtask("medkit");
            statusColor = new Color(0.4f, 1f, 0.6f);
            statusMessage = "Used " + displayName + ". Health restored!";
            RemoveItem(d, 1);
            return;
        }

        // 3. Resources cannot be used outside the ship or away from their matching repair panel
        var neededBy = RepairPanel.FindPanelNeedingItem(d);
        statusColor = new Color(1f, 0.82f, 0.5f);
        statusMessage = neededBy != null
            ? "Move near the " + neededBy.panelName + " repair panel inside the ship to use this item."
            : "Resources cannot be used outside the ship. Apply them at a repair panel.";
        Refresh();
    }
}