using UnityEngine;

// One of these per engine tier (Small Prop, Big Prop, Jet).
// "No engine" = leave the profile empty on BoatEngineAudio.
[CreateAssetMenu(fileName = "EngineSoundProfile", menuName = "Audio/Engine Sound Profile")]
public class EngineSoundProfile : ScriptableObject
{
    [Header("Clips (should be seamless loops)")]
    public AudioClip idleClip;
    public AudioClip runningClip;

    [Header("Idle Loop")]
    public float idleVolumeAtRest = 0.6f;
    public float idleVolumeAtFullSpeed = 0.1f;
    public float idlePitch = 1f;

    [Header("Running Loop")]
    public float runningVolumeAtRest = 0f;
    public float runningVolumeAtFullSpeed = 0.8f;
    public float runningPitchAtRest = 0.8f;
    public float runningPitchAtFullSpeed = 1.4f;

    [Header("Ramp Shape")]
    [Tooltip("X = boat speed (0 to 1), Y = how far the sound has ramped up (0 to 1). " +
             "Linear for props; try a slow start + steep end for the jet whine.")]
    public AnimationCurve speedToRampCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
}