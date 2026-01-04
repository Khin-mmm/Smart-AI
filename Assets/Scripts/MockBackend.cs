using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MockBackend : MonoBehaviour
{
public AvatarController avatar;

    void Update()
    {   // detect user
        if (Input.GetKeyDown(KeyCode.A)) avatar.SetUserPresent(true);       // start listen
        if (Input.GetKeyDown(KeyCode.B)) avatar.SetUserPresent(false);        // stop listen

        // LISTENING (Mic)
        if (Input.GetKeyDown(KeyCode.C)) avatar.StartListening();       // start listen
        if (Input.GetKeyDown(KeyCode.D)) avatar.StopListening();        // stop listen

        // SPEAKING (TTS)
        if (Input.GetKeyDown(KeyCode.E)) avatar.StartSpeaking();        // start talk
        if (Input.GetKeyDown(KeyCode.F)) avatar.StopSpeaking();         // stop talk

        // END CONVERSATION (Thanks)
        if (Input.GetKeyDown(KeyCode.G)) avatar.EndConversation();
    }
}
