using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleGestureRandom : MonoBehaviour
{
    [Header("Timing (minutes)")]
    public Animator animator;
    private const float minMinutes = 0.15f;
    private const float maxMinutes = 1.0f;

    [Header("Chance per check")]
    [Range(0f, 1f)]
    private const float chance = 1.0f; // 50% chance to actually do a gesture

    // Start is called before the first frame update
    void Start()
    {
        if (!animator) animator = GetComponent<Animator>();
        Debug.Log($"[IdleGestureRandom] Start() called. Animator found? {animator != null}");

        if (animator == null)
        {
            Debug.LogError("[IdleGestureRandom] Animator is NULL. Drag the Animator into the Inspector or put script on same object as Animator.");
            return;
        }
        StartCoroutine(RandomIdleGestures());
    }

    // Update is called once per frame
    IEnumerator RandomIdleGestures()
    {
        while (true)
        {
            // Wait random time between min and max
            float waitSeconds = Random.Range(minMinutes * 60f, maxMinutes * 60f);
            Debug.Log($"[IdleGestureRandom] Waiting {waitSeconds:F1} seconds...");
            yield return new WaitForSeconds(waitSeconds);

            // only attempt if we are really idle and stable
            var s = animator.GetCurrentAnimatorStateInfo(0);
            if (s.IsName("G_Idle") && !animator.IsInTransition(0))
            {
                Debug.Log($"inside G_Idle state, checking chance...");
                // not guaranteed: sometimes do nothing
                if (Random.value > chance)
                    continue;

                // trigger one gesture
                animator.ResetTrigger("doHand1");
                animator.ResetTrigger("doHand2");

                // 50/50 choose which hand movement
                if (Random.value < 0.5f) animator.SetTrigger("doHand1");
                else animator.SetTrigger("doHand2");
            }
        }
    }
}
