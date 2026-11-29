using System;
using UnityEngine;
using UnityEngine.UI;

// Put this on the cylinder. Make the cylinder a CHILD of the plinko board,
// so the board's local X axis is the left/right swing direction.
[RequireComponent(typeof(Rigidbody))]
public class PlinkoDropper : MonoBehaviour
{
    [Header("Fish Image (on the world space canvas)")]
    public Image fishImage;
    public Material starFoilMat;

    // Shows and hides together with fishImage. Make it a SIBLING placed ABOVE fishImage
    // in the Hierarchy (not a child) so it draws behind the fish.
    public GameObject fishBackgroundImage;

    [Header("Swing")]
    public float swingDistance = 2f;
    public float swingSpeed = 2f;

    [Header("Drop")]
    public float dropNudgeStrength = 0.3f;
    public float stuckNudgeStrength = 1.5f;

    [Header("Peg Sound")]
    public int pegHitSoundIndex = 11;        // AudioManager entry ID, -1 = no sound
    public float minHitSpeed = 0.5f;         // ignores tiny touches and rolling contact
    public float minTimeBetweenHits = 0.05f; // stops a burst of sounds from one bounce

    private float lastHitSoundTime;

    public event Action<PlinkoSlot> LandedInSlot;

    private Rigidbody body;
    private StarFoilEffect foil;
    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;
    private bool isSetUp;
    private bool isSwinging;
    private bool isDropping;
    private float swingTimer;

    void Awake()
    {
        SetUp();
        Hide();
    }

    // Safe to call more than once. Methods call this in case they run before Awake
    // (for example if the board starts inactive).
    void OnCollisionEnter(Collision collision)
    {
        if (!isDropping || pegHitSoundIndex < 0 || AudioManager.instance == null) return;
        if (collision.relativeVelocity.magnitude < minHitSpeed) return;
        if (Time.time - lastHitSoundTime < minTimeBetweenHits) return;

        lastHitSoundTime = Time.time;
        AudioManager.instance.PlayOneShot(pegHitSoundIndex);
    }
    void SetUp()
    {
        if (isSetUp) return;
        isSetUp = true;

        body = GetComponent<Rigidbody>();
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        if (fishImage != null) foil = fishImage.GetComponent<StarFoilEffect>();

        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
    }

    void Update()
    {
        if (!isSwinging) return;

        swingTimer += Time.deltaTime * swingSpeed;
        float sideOffset = Mathf.Sin(swingTimer) * swingDistance;
        transform.localPosition = startLocalPosition + Vector3.right * sideOffset;
    }

    public void ShowFish(Fish fish)
    {
        SetUp();
        ResetToTop();

        if (fishImage != null)
        {
            fishImage.sprite = fish.data.image;

            bool isStar = fish.variant == FishVariant.Star;
            fishImage.material = isStar ? starFoilMat : null;
            if (foil != null) foil.enabled = isStar;
        }

        SetVisible(true);
        isSwinging = true;
    }

    public void Hide()
    {
        SetUp();
        ResetToTop();
        SetVisible(false);
    }

    public void Drop()
    {
        SetUp();
        isSwinging = false;
        isDropping = true;
        body.isKinematic = false;

        // Tiny random sideways push so two drops from the same spot don't play out identically.
        float randomSide = UnityEngine.Random.Range(-dropNudgeStrength, dropNudgeStrength);
        body.AddForce(SideDirection() * randomSide, ForceMode.VelocityChange);
    }

    // Called by CasinoUI if the cylinder hasn't landed after a while.
    public void Nudge()
    {
        if (!isDropping) return;

        float randomSign = UnityEngine.Random.value < 0.5f ? -1f : 1f;
        Vector3 push = SideDirection() * randomSign * stuckNudgeStrength + Vector3.up * stuckNudgeStrength * 0.5f;
        body.AddForce(push, ForceMode.VelocityChange);
    }

    // Called by PlinkoSlot. Only the first slot hit during a drop counts.
    public void ReportSlot(PlinkoSlot slot)
    {
        if (!isDropping) return;

        isDropping = false;
        LandedInSlot?.Invoke(slot);
    }

    void ResetToTop()
    {
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        body.isKinematic = true;

        isSwinging = false;
        isDropping = false;
        swingTimer = 0f;
        transform.localPosition = startLocalPosition;
        transform.localRotation = startLocalRotation;
    }

    void SetVisible(bool visible)
    {
        if (fishImage != null) fishImage.gameObject.SetActive(visible);
        if (fishBackgroundImage != null) fishBackgroundImage.SetActive(visible);
    }

    Vector3 SideDirection()
    {
        return transform.parent != null ? transform.parent.right : Vector3.right;
    }
}