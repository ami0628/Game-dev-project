using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public bool startOpen = true;   // untick later; press I to open/close

    readonly Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();
    ItemData selected;

    GameObject window;
    readonly GameObject[] pages = new GameObject[3];
    readonly Image[] tabImgs = new Image[3];
    RectTransform grid;
    Image detailIcon;
    TMP_Text title, type, desc, volText;
    Button drop;
    bool cursorSaved;
    CursorLockMode prevLock;
    bool prevVisible;

    static readonly Color PanelCol = new Color(0.03f, 0.08f, 0.13f, 0.95f);
    static readonly Color SlotCol = new Color(0.10f, 0.25f, 0.35f, 1f);
    static readonly Color SelCol = new Color(0.20f, 0.60f, 0.80f, 1f);

    void Awake()
    {
        Instance = this;
        Build();
        Refresh();
        ShowTab(0);
        SetOpen(startOpen);
    }

    void Update()
    {
        bool pressed;
#if ENABLE_INPUT_SYSTEM
        pressed = Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame;
#else
        pressed = Input.GetKeyDown(KeyCode.I);
#endif
        if (pressed) SetOpen(!window.activeSelf);
    }

    // ---------- public API ----------
    public void AddItem(ItemData d, int n = 1)
    {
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

    // ---------- helpers ----------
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

    Button Btn(RectTransform rt, Color c, string label, UnityEngine.Events.UnityAction action)
    {
        var img = Box(rt, c);
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(action);
        Txt(R("Label", rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero), 20, TextAlignmentOptions.Center, label);
        return b;
    }

    // ---------- build the whole UI ----------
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
                    new Vector2(-380, -220), new Vector2(380, 220));
        Box(wrt, PanelCol);
        window = wrt.gameObject;

        // tabs
        string[] names = { "INVENTORY", "ALBUM", "SETTINGS" };
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var trt = R("Tab" + i, wrt, new Vector2(0, 1), new Vector2(0, 1),
                        new Vector2(12 + i * 130, -52), new Vector2(136 + i * 130, -12));
            var b = Btn(trt, SlotCol, names[i], () => ShowTab(idx));
            tabImgs[i] = (Image)b.targetGraphic;

            var page = R("Page" + i, wrt, Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-12, -60));
            pages[i] = page.gameObject;
        }

        BuildInventoryPage(pages[0].GetComponent<RectTransform>());

        Txt(R("Text", pages[1].transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero),
            28, TextAlignmentOptions.Center, "ALBUM - COMING SOON");

        BuildSettingsPage(pages[2].GetComponent<RectTransform>());
    }

    void BuildInventoryPage(RectTransform p)
    {
        var left = R("Slots", p, Vector2.zero, new Vector2(0.5f, 1), Vector2.zero, new Vector2(-4, 0));
        Box(left, new Color(0, 0, 0, 0.35f));
        grid = R("Grid", left, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var g = grid.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = new Vector2(64, 64);
        g.spacing = new Vector2(8, 8);
        g.padding = new RectOffset(8, 8, 8, 8);

        var right = R("Details", p, new Vector2(0.5f, 0), Vector2.one, new Vector2(4, 0), Vector2.zero);
        Box(right, new Color(0, 0, 0, 0.35f));

        detailIcon = Box(R("Icon", right, new Vector2(0, 1), new Vector2(0, 1), new Vector2(12, -92), new Vector2(92, -12)), Color.white);
        detailIcon.preserveAspect = true;
        title = Txt(R("Title", right, new Vector2(0, 1), Vector2.one, new Vector2(12, -130), new Vector2(-12, -98)), 26, TextAlignmentOptions.Left);
        type = Txt(R("Type", right, new Vector2(0, 1), Vector2.one, new Vector2(12, -158), new Vector2(-12, -132)), 18, TextAlignmentOptions.Left);
        type.color = new Color(0.5f, 0.85f, 1f);
        desc = Txt(R("Desc", right, Vector2.zero, Vector2.one, new Vector2(12, 64), new Vector2(-12, -164)), 18, TextAlignmentOptions.TopLeft);
        drop = Btn(R("Drop", right, Vector2.zero, new Vector2(1, 0), new Vector2(12, 12), new Vector2(-12, 52)),
                   new Color(0.1f, 0.4f, 0.55f), "DROP", DropSelected);
    }

    void BuildSettingsPage(RectTransform p)
    {
        Txt(R("VolLabel", p, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-150, -80), new Vector2(150, -30)),
            28, TextAlignmentOptions.Center, "VOLUME");
        volText = Txt(R("VolText", p, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-60, -160), new Vector2(60, -100)),
                      32, TextAlignmentOptions.Center);
        Btn(R("Minus", p, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-160, -160), new Vector2(-80, -100)),
            SlotCol, "-", () => ChangeVolume(-0.1f));
        Btn(R("Plus", p, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(80, -160), new Vector2(160, -100)),
            SlotCol, "+", () => ChangeVolume(0.1f));
        ChangeVolume(0);
    }

    // ---------- logic ----------
    void ChangeVolume(float d)
    {
        AudioListener.volume = Mathf.Clamp01(AudioListener.volume + d);
        volText.text = Mathf.RoundToInt(AudioListener.volume * 100) + "%";
    }

    void ShowTab(int idx)
    {
        for (int i = 0; i < 3; i++)
        {
            pages[i].SetActive(i == idx);
            tabImgs[i].color = i == idx ? SelCol : SlotCol;
        }
    }

    void SetOpen(bool open)
    {
        window.SetActive(open);
        if (open)
        {
            if (!cursorSaved) { prevLock = Cursor.lockState; prevVisible = Cursor.visible; cursorSaved = true; }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (cursorSaved)
        {
            Cursor.lockState = prevLock;
            Cursor.visible = prevVisible;
        }
    }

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
            b.onClick.AddListener(() => { selected = d; Refresh(); });

            var ic = Box(R("Icon", rt, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6)), Color.white);
            ic.sprite = d.icon; ic.enabled = d.icon != null;
            ic.preserveAspect = true; ic.raycastTarget = false;

            Txt(R("Count", rt, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-4, -2)),
                16, TextAlignmentOptions.BottomRight, kv.Value > 1 ? kv.Value.ToString() : "");
        }

        bool has = selected != null;
        detailIcon.enabled = has && selected.icon != null;
        if (has) detailIcon.sprite = selected.icon;
        title.text = has ? (string.IsNullOrEmpty(selected.itemName) ? selected.name : selected.itemName) : "";
        type.text = has ? selected.itemType : "";
        desc.text = has ? selected.description : "Select an item";
        drop.interactable = has;
    }

    void DropSelected()
    {
        if (selected == null) return;
        var d = selected;
        RemoveItem(d, 1);
        if (d.worldPrefab != null && Camera.main != null)
        {
            var cam = Camera.main.transform;
            Instantiate(d.worldPrefab, cam.position + cam.forward * 2f, Quaternion.identity);
        }
    }
}