using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controls the opening crash cutscene camera shots and displays the narrative
/// introduction dialogue box at the bottom of the screen before loading newShipEnv.
/// </summary>
public class cameraMovement : MonoBehaviour
{
    public GameObject explosion;

    private float timeElapsed;
    private Vector3 wideShot = new Vector3(368.94f, 78.07f, 36.47f);

    private Vector3 shipSideShot = new Vector3(340.77f, 94.82f, -5.95f);
    private float shipSideShotEndX = 330.26f;

    private Vector3 planetShot = new Vector3(402.30f, 94.82f, 8.01f);

    private Vector3 shipBackShot = new Vector3(363.600006f, 86.3000031f, -99.2200012f);

    private Vector3 collisionShot = new Vector3(390.019989f, 93.4199982f, 13.8199997f);

    private Boolean exploded = false;
    private bool transitioned = false;

    // Narrative dialogue UI references
    private TMP_Text speakerText;
    private TMP_Text bodyText;
    private TMP_Text skipBtnText;
    private int currentBeat = -1;

    private static readonly string[] Speakers =
    {
        "EMERGENCY LOG — 01",
        "SUIT AI",
        "SUIT AI"
    };

    private static readonly string[] Lines =
    {
        "You survived the crash landing on an uncharted alien world, but your ship cannot take off.",
        "Impact detected - ship integrity compromised across generator, navigation, and engine bays.",
        "Explore the ship, venture outside to recover the scattered components, and repair all systems before your oxygen runs out."
    };

    // Start is called before the first frame update
    void Start()
    {
        timeElapsed = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        BuildCutsceneDialogueUI();
        SetBeat(0);
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;

        if (timeElapsed < 3) {transform.position = planetShot;}


        if (timeElapsed > 3 && timeElapsed < 6)
        {
            float coefficient = (timeElapsed - 3) / 3;
            transform.position = new Vector3 (Mathf.Lerp(shipSideShot.x, shipSideShotEndX, coefficient), shipSideShot.y, shipSideShot.z);
        }

        if (timeElapsed > 5 && timeElapsed < 9) { transform.position = shipBackShot; }

        if (timeElapsed > 9) { transform.position = collisionShot; }

        if (timeElapsed > 11.35 && !exploded)
        {
            explosion.SetActive(true);
            explosion.GetComponent<ParticleSystem>()?.Play(true);
            exploded = true;
        }

        // Advance narrative beats in sync with the cutscene
        if (timeElapsed < 4.5f) SetBeat(0);
        else if (timeElapsed < 9f) SetBeat(1);
        else SetBeat(2);

        // Allow skipping/continuing with Space/Enter or auto-enter ship after the explosion
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || timeElapsed >= 14.5f)
        {
            EnterShip();
        }
    }

    private void SetBeat(int beat)
    {
        if (beat == currentBeat || speakerText == null || bodyText == null) return;
        currentBeat = beat;
        speakerText.text = Speakers[beat];
        bodyText.text = Lines[beat];
        if (skipBtnText != null)
            skipBtnText.text = beat == Lines.Length - 1 ? "ENTER SHIP" : "SKIP";
    }

    public void EnterShip()
    {
        if (transitioned) return;
        transitioned = true;
        SceneManager.LoadScene("newShipEnv");
    }

    // Builds the bottom narrative dialogue box matching the inventory UI style
    private void BuildCutsceneDialogueUI()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        var cgo = new GameObject("CutsceneDialogueCanvas");
        var cv = cgo.AddComponent<Canvas>();
        cv.renderMode = RenderMode.ScreenSpaceOverlay;
        cv.sortingOrder = 500;
        var sc = cgo.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1280, 720);
        sc.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();

        var panel = CreateRect("DialoguePanel", cgo.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, Vector2.zero);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0, 24);
        panel.sizeDelta = new Vector2(820, 145);
        panel.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.08f, 0.13f, 0.92f);

        var header = CreateRect("SpeakerBar", panel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(12, -38), new Vector2(-12, -10));
        header.gameObject.AddComponent<Image>().color = new Color(0.10f, 0.25f, 0.35f, 1f);
        speakerText = CreateTMP("Speaker", header, new Vector2(10, 0), new Vector2(-10, 0), 16, TextAlignmentOptions.MidlineLeft);
        speakerText.fontStyle = FontStyles.Bold;
        speakerText.color = new Color(0.5f, 0.85f, 1f);

        var bodyBg = CreateRect("BodyBg", panel, Vector2.zero, Vector2.one, new Vector2(12, 12), new Vector2(-175, -44));
        bodyBg.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
        bodyText = CreateTMP("Body", bodyBg, new Vector2(12, 8), new Vector2(-12, -8), 18, TextAlignmentOptions.TopLeft);
        bodyText.enableWordWrapping = true;

        var btnRt = CreateRect("SkipButton", panel, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-163, 12), new Vector2(-12, 48));
        var btnImg = btnRt.gameObject.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.4f, 0.55f, 1f);
        var btn = btnRt.gameObject.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(EnterShip);
        skipBtnText = CreateTMP("Label", btnRt, Vector2.zero, Vector2.zero, 16, TextAlignmentOptions.Center);
        skipBtnText.fontStyle = FontStyles.Bold;
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = amin;
        rt.anchorMax = amax;
        rt.offsetMin = omin;
        rt.offsetMax = omax;
        return rt;
    }

    private static TMP_Text CreateTMP(string name, Transform parent, Vector2 omin, Vector2 omax, float size, TextAlignmentOptions align)
    {
        var rt = CreateRect(name, parent, Vector2.zero, Vector2.one, omin, omax);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }
}
