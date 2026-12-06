using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TabMenuController : MonoBehaviour
{
    [Header("Menu State")]
    public GameObject menuRoot;
    public KeyCode toggleKey = KeyCode.Tab;
    public Button hudMenuButton; // Clickable button on the HUD
    private bool isOpen = false;

    [Header("Tabs & Pages")]
    public Button[] tabButtons;
    public GameObject[] pages; // 0 = Inventory, 1 = Quests, 2 = Settings
    public Color activeTabColor = new Color32(157, 78, 221, 255);   // Neon Violet #9D4EDD
    public Color inactiveTabColor = new Color32(26, 18, 56, 255);    // Dark Violet #1A1238

    void Start()
    {
        if (menuRoot == null) 
            menuRoot = this.gameObject;

        menuRoot.SetActive(false);
        isOpen = false;

        // Auto-hook HUD Menu Icon/Button if assigned
        if (hudMenuButton != null)
        {
            hudMenuButton.onClick.RemoveAllListeners();
            hudMenuButton.onClick.AddListener(ToggleMenu);
        }

        // Auto-hook button click listeners so inspector setup is not needed
        if (tabButtons != null)
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null) continue;
                int tabIndex = i; // local copy for closure
                tabButtons[i].onClick.RemoveAllListeners();
                tabButtons[i].onClick.AddListener(() => SelectTab(tabIndex));
            }
        }

        if (pages != null && pages.Length > 0 && pages[0] != null)
            SelectTab(0); // Default to inventory
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey) || (isOpen && Input.GetKeyDown(KeyCode.Escape)))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        isOpen = !isOpen;

        if (menuRoot != null)
            menuRoot.SetActive(isOpen);

        if (isOpen)
        {
            Time.timeScale = 0f; // Pause game physics & time
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f; // Resume
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void SelectTab(int index)
    {
        if (pages != null)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] == null) continue;

                bool isActive = (i == index);
                pages[i].SetActive(isActive);

                // Change button tint and image color
                if (tabButtons != null && i < tabButtons.Length && tabButtons[i] != null)
                {
                    Color targetColor = isActive ? activeTabColor : inactiveTabColor;

                    Image btnImg = tabButtons[i].GetComponent<Image>();
                    if (btnImg != null)
                    {
                        btnImg.color = targetColor;
                    }

                    var colors = tabButtons[i].colors;
                    colors.normalColor = targetColor;
                    colors.selectedColor = targetColor;
                    colors.highlightedColor = isActive ? activeTabColor : new Color32(45, 30, 85, 255);
                    tabButtons[i].colors = colors;
                }
            }
        }

        // Clear EventSystem selection so the clicked button doesn't stay locked in 'Selected' state
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
    }
}