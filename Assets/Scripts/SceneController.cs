using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Manages scene transitions (StartMenu -> ship, ship <-> outside teleporter,
// and respawn to ship) as well as the start-screen narrative dialogue sequence.
public class SceneController : MonoBehaviour
{
    string currentScene;
    public GameObject spawnpoint;
    private Transform player;
    private GameObject[] toHide;

    string shipObjs = "Ship Obj Parent";
    string outsideObjs = "Outside Obj Parent";

    // Start-menu narrative dialogue state
    private GameObject startDialogueRoot;
    private TMP_Text startSpeakerText;
    private TMP_Text startBodyText;
    private TMP_Text startNextBtnText;
    private int narrativeIndex = 0;
    private bool narrativeActive = false;

    private static readonly string[] NarrativeSpeakers =
    {
        "EMERGENCY LOG — 01",
        "SUIT AI",
        "SUIT AI"
    };

    private static readonly string[] NarrativeLines =
    {
        "Impact detected. Hull integrity compromised across generator, navigation, and engine bays.",
        "Memory sectors offline. You survived the crash landing on an uncharted alien world, but your ship cannot take off.",
        "Explore the ship, venture outside to recover the scattered components, and repair all systems before your oxygen runs out."
    };

    public void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;

        // ensure correct objects are displayed for the current scene
        if (currentScene == "newShipEnv")
        {

            ShowObjects(true, shipObjs);
            ShowObjects(false, outsideObjs);

        }
        else if (currentScene == "OutsideEnv")
        {

            ShowObjects(false, shipObjs);
            ShowObjects(true, outsideObjs);
           
        }
    }

    private void Update()
    {
        // Allow advancing the start-scene narrative with Space or Enter
        if (narrativeActive && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            AdvanceStartNarrative();
        }
    }

    /// <summary>
    /// Triggered by the Start Menu button: displays the narrative dialogue box
    /// before loading the ship environment scene.
    /// </summary>
    public void onStartButton()
    {
        if (currentScene == "StartMenu")
        {
            ShowStartNarrative();
            return;
        }
        SceneManager.LoadScene(4);
    }

    private void ShowStartNarrative()
    {
        if (startDialogueRoot == null)
            BuildStartNarrativeUI();

        narrativeIndex = 0;
        narrativeActive = true;
        startDialogueRoot.SetActive(true);
        UpdateStartNarrativeText();
    }

    private void AdvanceStartNarrative()
    {
        narrativeIndex++;
        if (narrativeIndex >= NarrativeLines.Length)
        {
            narrativeActive = false;
            SceneManager.LoadScene(4);
            return;
        }
        UpdateStartNarrativeText();
    }

    private void UpdateStartNarrativeText()
    {
        startSpeakerText.text = NarrativeSpeakers[narrativeIndex];
        startBodyText.text = NarrativeLines[narrativeIndex];
        startNextBtnText.text = narrativeIndex == NarrativeLines.Length - 1 ? "ENTER SHIP" : "CONTINUE";
    }

    // Builds the start-menu narrative dialogue box matching the inventory UI style
    private void BuildStartNarrativeUI()
    {
        var cgo = new GameObject("StartNarrativeCanvas");
        var cv = cgo.AddComponent<Canvas>();
        cv.renderMode = RenderMode.ScreenSpaceOverlay;
        cv.sortingOrder = 500;
        var sc = cgo.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1280, 720);
        sc.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();

        // Dimmed backdrop so the dialogue stands out clearly over the menu
        var backdrop = CreateRect("Backdrop", cgo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        backdrop.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

        var panel = CreateRect("NarrativePanel", backdrop, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, Vector2.zero);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0, 48);
        panel.sizeDelta = new Vector2(820, 175);
        panel.gameObject.AddComponent<Image>().color = new Color(0.03f, 0.08f, 0.13f, 0.96f);

        // Speaker header bar
        var header = CreateRect("SpeakerBar", panel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(12, -40), new Vector2(-12, -10));
        header.gameObject.AddComponent<Image>().color = new Color(0.10f, 0.25f, 0.35f, 1f);
        startSpeakerText = CreateTMP("Speaker", header, new Vector2(10, 0), new Vector2(-10, 0), 17, TextAlignmentOptions.MidlineLeft);
        startSpeakerText.fontStyle = FontStyles.Bold;
        startSpeakerText.color = new Color(0.5f, 0.85f, 1f);

        // Narrative body box
        var bodyBg = CreateRect("BodyBg", panel, Vector2.zero, Vector2.one, new Vector2(12, 54), new Vector2(-12, -46));
        bodyBg.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
        startBodyText = CreateTMP("Body", bodyBg, new Vector2(14, 8), new Vector2(-14, -8), 20, TextAlignmentOptions.TopLeft);
        startBodyText.enableWordWrapping = true;

        // Continue / Enter Ship button
        var btnRt = CreateRect("NextButton", panel, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-190, 10), new Vector2(-12, 46));
        var btnImg = btnRt.gameObject.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.4f, 0.55f, 1f);
        var btn = btnRt.gameObject.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(AdvanceStartNarrative);
        startNextBtnText = CreateTMP("Label", btnRt, Vector2.zero, Vector2.zero, 17, TextAlignmentOptions.Center);
        startNextBtnText.fontStyle = FontStyles.Bold;

        startDialogueRoot = cgo;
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

    // when player enters teleporter 
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            // grab component to temporarily disable to allow teleportation
            CharacterController cc = other.GetComponent<CharacterController>();
            cc.enabled = false;

            player = other.transform;
            player.position = spawnpoint.transform.position;

            cc.enabled = true; // re-enable for correct movement 

            if (currentScene == "newShipEnv")
            {
                SceneManager.LoadScene(3);
            }
            else if(currentScene == "OutsideEnv")
            {
                SceneManager.LoadScene(4);
            }

        }
    }

    // change scene to ship environemnt - used for respawn in PlayerDeath script
    public void LoadShip()
    {
        SceneManager.LoadScene(4);
        ShowObjects(true, shipObjs);
        ShowObjects(false, outsideObjs);
    }

    // hide/unhide objects in scene
    private void ShowObjects(bool setTo, string tag) 
    {
        // deactivate child objects so parent is always active and can be found
        toHide = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in toHide)
        {
            foreach (Transform child in obj.transform)
            {
                if (child != null)
                {
                    child.gameObject.SetActive(setTo);
                }
            }
        }
    }

}
