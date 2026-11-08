using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ThrusterFlameController : MonoBehaviour
{
    [Header("Boat - same reference as BoatWaterVFX")]
    [SerializeField] private BoatController boatController;

    [Header("Flame")]
    [Tooltip("Your flame mesh. Its full size is set outside Play Mode.")]
    [SerializeField] private Transform flame;
    [SerializeField] private Renderer flameRenderer;
    [SerializeField, Min(0)] private int materialIndex;
    [Tooltip("Add the second flame mesh renderer here. The original Flame Renderer above is still controlled.")]
    [SerializeField] private Renderer[] additionalFlameRenderers;

    [Header("Speed for full flame")]
    [Tooltip("Boat speed that produces full flame length, full orange heat, and maximum scrolling speed.")]
    [SerializeField, Min(0.01f)] private float speedForFullFlame = 10f;
    [Tooltip("Enable only if BoatController.MaxSpeed is the desired flame maximum for this boat.")]
    [SerializeField] private bool useControllerMaxSpeed = false;

    [Header("Response")]
    [SerializeField, Min(0f)] private float responseSpeed = 6f;

    [Header("Orange tip")]
    [SerializeField, Range(0f, 0.99f)] private float orangeStartsAt = 0.6f;

    [Header("Animation - UV units per second")]
    [SerializeField, Min(0f)] private float idleScrollSpeed = 0.4f;
    [SerializeField, Min(0f)] private float fullScrollSpeed = 4f;

    [Header("Fire particles - assign systems from the Hierarchy")]
    [SerializeField] private ParticleSystem[] fireParticles;
    [SerializeField, Min(0f)] private float idleParticleEmission = 0f;
    [SerializeField, Min(0f)] private float fullParticleEmission = 30f;
    [SerializeField, Min(0f)] private float idleParticleSize = 0.04f;
    [SerializeField, Min(0f)] private float fullParticleSize = 0.1f;
    [SerializeField, Min(0f)] private float idleParticleSpeed = 1.5f;
    [SerializeField, Min(0f)] private float fullParticleSpeed = 4f;

    [Header("Shader references - display names are also detected")]
    [SerializeField] private string speedReference = "_Speed";
    [SerializeField] private string heatReference = "_Heat";
    [SerializeField] private string offsetReference = "_FlameOffset";

    [Header("Runtime values - output only")]
    [SerializeField] private float currentBoatSpeed;
    [SerializeField] private float boatMaxSpeed;
    [SerializeField] private float speed01;
    [SerializeField] private float smoothedSpeed01;
    [SerializeField] private float heat01;
    [SerializeField] private float flameOffset;
    [SerializeField] private string boundSpeedProperty;
    [SerializeField] private string boundHeatProperty;
    [SerializeField] private string boundOffsetProperty;

    private sealed class FlameBinding
    {
        public Renderer renderer;
        public int slot;
        public Material original;
        public Material runtime;
        public string speed;
        public string heat;
        public string offset;
    }

    private readonly List<FlameBinding> flameBindings = new List<FlameBinding>();
    private double accumulatedOffset;

    private void Start()
    {
        if (flameRenderer == null && flame != null)
            flameRenderer = flame.GetComponentInChildren<Renderer>();

        if (boatController == null)
        {
            Debug.LogError("ThrusterFlameController: assign Boat Controller.", this);
            enabled = false;
            return;
        }

        AddFlameRenderer(flameRenderer);
        if (additionalFlameRenderers != null)
            foreach (Renderer target in additionalFlameRenderers)
                AddFlameRenderer(target);

        if (flameBindings.Count == 0)
        {
            Debug.LogError("ThrusterFlameController: no valid flame renderers. Assign the flame mesh renderers and check their material slots.", this);
            enabled = false;
            return;
        }

        // Keep the first target's bindings visible in the existing diagnostics.
        boundSpeedProperty = flameBindings[0].speed;
        boundHeatProperty = flameBindings[0].heat;
        boundOffsetProperty = flameBindings[0].offset;

        ReadBoatSpeed();
        smoothedSpeed01 = speed01;
        accumulatedOffset = 0d;
        ApplyProperties(0f);
        if (fireParticles != null)
        {
            foreach (ParticleSystem ps in fireParticles)
                if (ps != null && ps.gameObject.activeInHierarchy && !ps.isPlaying)
                    ps.Play(false);
        }
    }

    private void LateUpdate()
    {
        if (flameBindings.Count == 0 || boatController == null)
            return;

        ReadBoatSpeed();
        float dt = Time.deltaTime;
        float blend = responseSpeed > 0f ? 1f - Mathf.Exp(-responseSpeed * dt) : 1f;
        smoothedSpeed01 = Mathf.Lerp(smoothedSpeed01, speed01, blend);
        ApplyProperties(dt);
    }

    private void ReadBoatSpeed()
    {
        // Same current-speed source as BoatWaterVFX; normalize against the chosen flame maximum.
        currentBoatSpeed = Mathf.Abs(boatController.CurrentSpeed);
        boatMaxSpeed = Mathf.Max(boatController.MaxSpeed, 0.01f);
        float flameMaxSpeed = useControllerMaxSpeed
            ? boatMaxSpeed
            : Mathf.Max(speedForFullFlame, 0.01f);
        speed01 = Mathf.Clamp01(currentBoatSpeed / flameMaxSpeed);
    }

    private void ApplyProperties(float dt)
    {
        float heat = Mathf.InverseLerp(Mathf.Clamp(orangeStartsAt, 0f, 0.99f), 1f, smoothedSpeed01);
        heat01 = Mathf.SmoothStep(0f, 1f, heat);
        float scrollRate = Mathf.Lerp(Mathf.Max(0f, idleScrollSpeed), Mathf.Max(0f, fullScrollSpeed), smoothedSpeed01);
        accumulatedOffset += scrollRate * dt;
        flameOffset = (float)accumulatedOffset;
        UpdateFireParticles();

        foreach (FlameBinding binding in flameBindings)
        {
            if (binding.runtime == null)
                continue;
            if (!string.IsNullOrEmpty(binding.speed))
                binding.runtime.SetFloat(binding.speed, smoothedSpeed01);
            if (!string.IsNullOrEmpty(binding.heat))
                binding.runtime.SetFloat(binding.heat, heat01);
            if (!string.IsNullOrEmpty(binding.offset))
                binding.runtime.SetFloat(binding.offset, flameOffset);
        }
    }

    private void AddFlameRenderer(Renderer target)
    {
        if (target == null)
            return;
        // Ignore repeated entries, including the original renderer in the array.
        foreach (FlameBinding existing in flameBindings)
            if (existing.renderer == target)
                return;

        Material[] materials = target.sharedMaterials;
        if (materialIndex < 0 || materialIndex >= materials.Length || materials[materialIndex] == null)
        {
            Debug.LogError($"ThrusterFlameController: '{target.name}' has no material in slot {materialIndex}.", this);
            return;
        }

        Material original = materials[materialIndex];
        var binding = new FlameBinding
        {
            renderer = target,
            slot = materialIndex,
            original = original,
            speed = ResolveFloatProperty(original, speedReference, "Speed"),
            heat = ResolveFloatProperty(original, heatReference, "Heat"),
            offset = ResolveFloatProperty(original, offsetReference, "FlameOffset")
        };
        WarnIfMissing(binding, binding.speed, "Speed", speedReference);
        WarnIfMissing(binding, binding.heat, "Heat", heatReference);
        WarnIfMissing(binding, binding.offset, "FlameOffset", offsetReference);
        if (string.IsNullOrEmpty(binding.speed) && string.IsNullOrEmpty(binding.heat) && string.IsNullOrEmpty(binding.offset))
            return;

        binding.runtime = new Material(original);
        binding.runtime.name = original.name + " (Thruster Runtime)";
        materials[binding.slot] = binding.runtime;
        target.sharedMaterials = materials;
        flameBindings.Add(binding);
    }

    private void UpdateFireParticles()
    {
        if (fireParticles == null)
            return;

        float intensity = Mathf.Clamp01(smoothedSpeed01);
        float rate = Mathf.Lerp(idleParticleEmission, fullParticleEmission, intensity);
        float size = Mathf.Lerp(idleParticleSize, fullParticleSize, intensity);
        float launchSpeed = Mathf.Lerp(idleParticleSpeed, fullParticleSpeed, intensity);

        foreach (ParticleSystem ps in fireParticles)
        {
            if (ps == null)
                continue;

            var main = ps.main;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.65f, size * 1.15f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(launchSpeed * 0.8f, launchSpeed * 1.2f);
            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = Mathf.Max(0f, rate);
        }
    }

    private static string ResolveFloatProperty(Material material, string reference, string label)
    {
        Shader shader = material.shader;
        string candidate = null;
        int matches = 0;
        for (int i = 0; i < shader.GetPropertyCount(); i++)
        {
            ShaderPropertyType type = shader.GetPropertyType(i);
            if (type != ShaderPropertyType.Float && type != ShaderPropertyType.Range)
                continue;
            string name = shader.GetPropertyName(i);
            if (!string.IsNullOrEmpty(reference) && name == reference)
                return name;
            if (Normalize(name) == Normalize(label) ||
                Normalize(shader.GetPropertyDescription(i)) == Normalize(label))
            {
                candidate = name;
                matches++;
            }
        }
        // Avoid guessing if multiple properties have the same display label.
        return matches == 1 ? candidate : null;
    }

    private static string Normalize(string value)
    {
        return (value ?? string.Empty).Replace("_", "").Replace(" ", "").ToLowerInvariant();
    }

    private void WarnIfMissing(FlameBinding binding, string property, string label, string reference)
    {
        if (string.IsNullOrEmpty(property))
            Debug.LogError($"ThrusterFlameController: material '{binding.original.name}' on '{binding.renderer.name}' has no unique Float named '{label}' or reference '{reference}'. Expose that Shader Graph property and save the graph.", this);
    }

    private void OnDestroy()
    {
        foreach (FlameBinding binding in flameBindings)
        {
            if (binding.renderer != null)
            {
                Material[] materials = binding.renderer.sharedMaterials;
                if (binding.slot >= 0 && binding.slot < materials.Length && materials[binding.slot] == binding.runtime)
                {
                    materials[binding.slot] = binding.original;
                    binding.renderer.sharedMaterials = materials;
                }
            }
            if (binding.runtime != null)
                Destroy(binding.runtime);
        }
        flameBindings.Clear();
    }
}
