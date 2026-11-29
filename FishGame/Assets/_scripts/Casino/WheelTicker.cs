using UnityEngine;

// OPTIONAL: put this on the ticker (the object with the HingeJoint) to play a tick
// sound whenever a peg hits it. The hinge spring does all the movement on its own.
public class WheelTicker : MonoBehaviour
{
    // AudioManager one-shot index. Leave at -1 for no sound.
    public int tickSoundIndex = -1;

    // Stops a burst of ticks from one peg scraping past
    public float minTimeBetweenTicks = 0.04f;

    private float lastTickTime;

    void OnCollisionEnter(Collision collision)
    {
        if (tickSoundIndex < 0 || AudioManager.instance == null) return;
        if (Time.time - lastTickTime < minTimeBetweenTicks) return;

        lastTickTime = Time.time;
        AudioManager.instance.PlayOneShot(tickSoundIndex);
    }
}
