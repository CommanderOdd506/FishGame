using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{

    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        FishingManager.instance.FishingStateChanged += SetFishingAnimatorValues;
    }

    private void SetFishingAnimatorValues(bool isFishing)
    {
        animator.SetBool("IsFishing", isFishing);
        if (isFishing)
        {
            animator.SetTrigger("Fish");
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
}
