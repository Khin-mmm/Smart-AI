using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool greetedThisSession = false;

    void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();
    }

    // Backend: camera updates this continuously (true/false)
    public void SetUserPresent(bool present)
    {
        animator.SetBool("detectUser", present);
        animator.SetBool("endConversation", false);
        if (!present)
        {
            // user left -> force idle
            animator.SetBool("isListening", false);
            animator.SetBool("isSpeaking", false);

            // optional goodbye/thanks when they leave
            // animator.SetTrigger("doThank");

            greetedThisSession = false;
            return;
        }

        // first time we see user in this session -> greet once
        if (!greetedThisSession)
        {
            animator.SetTrigger("doGreet");
            greetedThisSession = true;
        }
    }

    // Backend: mic start
    public void StartListening()
    {
        animator.SetBool("isSpeaking", false);
        animator.SetBool("isListening", true);
    }

    // Backend: mic end
    public void StopListening()
    {
        animator.SetBool("isListening", false);
    }

    // Backend: TTS started speaking
    public void StartSpeaking()
    {
        animator.SetBool("isListening", false);
        animator.SetBool("isSpeaking", true);
    }

    // Backend: TTS finished
    public void StopSpeaking()
    {
        animator.SetBool("isSpeaking", false);
    }

    // Backend: conversation ended (button / timeout / explicit)
    public void EndConversation()
    {
        animator.SetBool("isListening", false);
        animator.SetBool("isSpeaking", false);
        animator.SetBool("endConversation", true);

        greetedThisSession = false; // if you want greet again next time
    }
}
