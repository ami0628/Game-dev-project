
using UnityEngine;

public class TabMenuController : MonoBehaviour
{
    [Header("Menu")]
    public GameObject menuRoot;

    private bool isMenuOpen = false;

    void Start()
    {
        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }
    }

    void Update()
    {
        // Open or close menu with Tab
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleMenu();
        }

        // Close menu with Escape
        if (Input.GetKeyDown(KeyCode.Escape) && isMenuOpen)
        {
            CloseMenu();
        }
    }

    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;

        menuRoot.SetActive(isMenuOpen);

        Cursor.visible = isMenuOpen;
        Cursor.lockState = isMenuOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }

    public void CloseMenu()
    {
        isMenuOpen = false;
        menuRoot.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
