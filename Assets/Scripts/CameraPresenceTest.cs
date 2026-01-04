using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraPresenceTest : MonoBehaviour
{
    public AvatarController avatarController;
    WebCamTexture cam;

    void Start()
    {
        cam = new WebCamTexture();
        cam.Play();

        // Simulate: camera on = user present
        avatarController.SetUserPresent(true);
    }

    void Update()
    {
        // TEMP testing with keyboard
        if (Input.GetKeyDown(KeyCode.P))
            avatarController.SetUserPresent(true);

        if (Input.GetKeyDown(KeyCode.O))
            avatarController.SetUserPresent(false);
    }

    void OnDestroy()
    {
        if (cam != null) cam.Stop();
    }
}
