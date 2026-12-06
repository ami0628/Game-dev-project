using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("Audio Settings")]
    public Slider volumeSlider;
    public TextMeshProUGUI volumeValueText;

    [Header("Sensitivity Settings")]
    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityValueText;
    public PlayerMovement playerMovement;

    [Header("Keybindings Display (Optional)")]
    public TextMeshProUGUI keybindingsText;

    void Start()
    {
        // Try finding player movement if not assigned
        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovement>();
        }

        // Load mouse sensitivity
        if (sensitivitySlider != null)
        {
            float savedSens = PlayerPrefs.GetFloat("MouseSensitivity", 10f);
            sensitivitySlider.value = savedSens;
            UpdateSensitivity(savedSens);
            sensitivitySlider.onValueChanged.AddListener(UpdateSensitivity);
        }

        // Load master volume
        if (volumeSlider != null)
        {
            float savedVol = PlayerPrefs.GetFloat("MasterVolume", 0.75f);
            volumeSlider.value = savedVol;
            UpdateVolume(savedVol);
            volumeSlider.onValueChanged.AddListener(UpdateVolume);
        }

        // Populate keybindings text if referenced
        if (keybindingsText != null)
        {
            keybindingsText.text = 
                "<color=#00F5D4>[ W, A, S, D ]</color>  Move / Strafe\n" +
                "<color=#00F5D4>[ SPACE ]</color>      Jump\n" +
                "<color=#00F5D4>[ C ]</color>          Crouch\n" +
                "<color=#00F5D4>[ LEFT SHIFT ]</color> Dash / Strafe Burst\n" +
                "<color=#00F5D4>[ E ]</color>          Interact / Repair\n" +
                "<color=#00F5D4>[ TAB ]</color>        Toggle Menu\n" +
                "<color=#00F5D4>[ MOUSE ]</color>      Look Direction";
        }
    }

    public void UpdateSensitivity(float val)
    {
        if (playerMovement != null)
            playerMovement.mouseSensitivity = val;

        if (sensitivityValueText != null)
            sensitivityValueText.text = val.ToString("F1");

        PlayerPrefs.SetFloat("MouseSensitivity", val);
    }

    public void UpdateVolume(float val)
    {
        AudioListener.volume = val;

        if (volumeValueText != null)
            volumeValueText.text = $"{Mathf.RoundToInt(val * 100)}%";

        PlayerPrefs.SetFloat("MasterVolume", val);
    }
}