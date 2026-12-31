using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MainMenu : MonoBehaviour
{
    [Header("Scene that Start Game opens (exact name)")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("Drag these in from the Hierarchy")]
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("File inside Assets/StreamingAssets")]
    [SerializeField] private string videoFileName = "MenuBackground.mp4";

    private void Start()
    {
        // In case you return here from a paused game or a locked cursor
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        instructionsPanel.SetActive(false);

        // Loading by URL works in the editor, desktop builds and WebGL (itch.io)
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = Path.Combine(Application.streamingAssetsPath, videoFileName);
        videoPlayer.isLooping = true;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None; // browsers block autoplay with sound
        videoPlayer.Play();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ShowInstructions()
    {
        instructionsPanel.SetActive(true);
    }

    public void HideInstructions()
    {
        instructionsPanel.SetActive(false);
    }
}
