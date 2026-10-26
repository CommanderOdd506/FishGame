using UnityEngine;

// Sits on the radar sphere and passes hits up to the RadarAugment,
// since trigger events only fire on the collider's own object
public class RadarPulseTrigger : MonoBehaviour
{
    public RadarAugment radarAugment;

    private void OnTriggerEnter(Collider other)
    {
        radarAugment.HandlePulseHit(other);
    }
}