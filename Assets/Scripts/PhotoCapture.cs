using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotoCapture : MonoBehaviour
{
    [Header("Photo Taker")]
    [SerializeField] private Image photoDisplayArea;
    [SerializeField] private GameObject photoFrame;

    [Header("Camera Flash")]
    [SerializeField] private GameObject cameraFlash;
    [SerializeField] private float flashTime;

    [Header("Photo Fader Effect")]
    [SerializeField] private Animator fadingAnimation;

    //private Texture2D screenCapture;
    private bool viewingPhoto;

    private Coroutine hide;

    private int nextPhotoId = 1;

    //private void Start()
    //{
    //    screenCapture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
    //}

     private void Update()
    {
        if (InventoryManager.IsOpen) return;

        if(InventoryManager.Pressed("Photo"))
        {


            if (!viewingPhoto)
            {
                StartCoroutine(CameraFlashEffect());
                StartCoroutine(CapturePhoto());
                //Send to Album
            }
  
        }
    }

    IEnumerator HidePhotoAfterDelay()
    {
        yield return new WaitForSeconds(3f);
        RemovePhoto();
    }

    IEnumerator CapturePhoto()
    {
        viewingPhoto = true;

        Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        List<Canvas> hiddenCanvases = new List<Canvas>();
        foreach (Canvas c in allCanvases)
        {
            if (c.enabled)
            {
                c.enabled = false;
                hiddenCanvases.Add(c);
            }
        }

        yield return new WaitForEndOfFrame();

        Rect regionToRead = new Rect(0, 0, Screen.width, Screen.height);

        Texture2D newPhoto = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        newPhoto.ReadPixels(regionToRead, 0, 0, false);
        newPhoto.Apply();

        foreach (Canvas c in hiddenCanvases)
        {
            if (c != null) c.enabled = true;
        }

        Sprite photoSprite = Sprite.Create(
            newPhoto,
            new Rect(0, 0, newPhoto.width, newPhoto.height),
            new Vector2(0.5f, 0.5f),
            100.0f);

        //screenCapture.ReadPixels(regionToRead, 0, 0, false);
        //screenCapture.Apply();
        ShowPhoto(photoSprite);
        
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddPhoto(nextPhotoId, photoSprite, "Location caption pending");
            nextPhotoId++;
        }
    }

    IEnumerator CameraFlashEffect()
    {
        //play audio
        cameraFlash.SetActive(true);
        yield return new WaitForSeconds(flashTime);
        cameraFlash.SetActive(false);
    }

    void ShowPhoto(Sprite photoSprite)
    {
        //Sprite photoSprite = Sprite.Create(screenCapture, new Rect(0.0f, 0.0f, screenCapture.width, screenCapture.height), new Vector2(0.5f, 0.5f), 100.0f);
        photoDisplayArea.sprite = photoSprite;

        photoFrame.SetActive(true);

        fadingAnimation.Play("PhotoFade");

        if (hide != null) StopCoroutine(hide);
        hide = StartCoroutine(HidePhotoAfterDelay());
    }

    void RemovePhoto()
    {
        viewingPhoto = false;
        photoFrame.SetActive(false);
        hide = null;
        //cameraUI = true
    }
}
