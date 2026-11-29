using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotoCapture : MonoBehaviour
{

    private Texture2D screenCapture;

    private void Start()
    {
        screenCapture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
    }

     private void Update()
    {
        if(Input.GetKeyDown(KeyCode.C))
        {
            // call ToggleCamera()
        }
    }

    public void ToggleCamera()
    {
        // toggle camera UI and hide hud
    }

    IEnumerator CapturePhoto()
    {
        yield return new WaitForEndOfFrame();

        Rect regionToRead = new Rect(0, 0, Screen.width, Screen.height);

        screenCapture.ReadPixels(regionToRead, 0, 0, false);
        screenCapture.Apply();
        // call SendPhotoToAlbum()
    }

    void SendPhotoToAlbum()
    {
        // sends photo to album
    }
}
