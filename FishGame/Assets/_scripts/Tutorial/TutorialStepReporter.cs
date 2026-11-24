using UnityEngine;

// Lets you report tutorial steps from UnityEvents in the inspector
// (Button OnClick, DockTrigger's playerDocked, etc.) without touching gameplay code,
// and works even when the TutorialManager lives in a different scene.
public class TutorialStepReporter : MonoBehaviour
{
    public void Report(string stepKey)
    {
        if (TutorialManager.instance != null)
        {
            TutorialManager.instance.ReportStep(stepKey);
        }
    }
}