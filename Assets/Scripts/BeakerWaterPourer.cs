using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BeakerWaterPourer : MonoBehaviour
{
    [Header("Data Cairan")]
    [SerializeField] private string liquidName = "Water";
    [SerializeField] private Color liquidColor = Color.cyan;
    [SerializeField] private float pourRate = 10f;

    [Header("Liquid di Beaker Water")]
    [SerializeField] private Transform liquid;
    [SerializeField] private Renderer liquidRenderer;
    [SerializeField] private float maxVolume = 100f;
    [SerializeField] private float currentVolume = 100f;

    [Header("Effect Pancuran")]
    [SerializeField] private ParticleSystem pourEffect;
    [SerializeField] private AudioSource pourAudio;

    [Header("Effect Goyang & Kocok (Sloshing)")]
    [SerializeField] private AudioSource sloshAudio;
    [SerializeField] private float sloshThreshold = 2.0f;

    [Header("XR Settings")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private float pourAngleThreshold = 45f;

    private BeakerReceiver currentTarget;
    private bool isGrabbed;

    private Vector3 fullScale;
    private Vector3 initialLocalPosition;

    private Vector3 lastPosition;
    private Material liquidMaterial;

    private void Awake()
    {
        if (liquid != null)
        {
            fullScale = liquid.localScale;
            initialLocalPosition = liquid.localPosition;
            UpdateOwnLiquidVisual();

            if (liquidRenderer != null)
            {
                liquidMaterial = liquidRenderer.material;
            }
        }

        if (grabInteractable == null)
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
        }

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }
        else
        {
            Debug.LogWarning("XRGrabInteractable belum ditemukan di " + gameObject.name);
        }

        lastPosition = transform.position;

        // Setup warna partikel awal agar sesuai dengan cairan di Inspector
        SetupParticleColor();
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        lastPosition = transform.position;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;
        StopPouringEffects();
    }

    private void Update()
    {
        if (isGrabbed && currentVolume > 0f)
        {
            HandleSloshingVisualAndAudio();
        }

        // Memastikan gelas miring DAN ada target penampung (Receiver)
        if (currentVolume > 0f && IsGelasMiring() && currentTarget != null)
        {
            PourLiquidSmoothly();
        }
        else
        {
            StopPouringEffects();
        }
    }

    private bool IsGelasMiring()
    {
        float angle = Vector3.Angle(transform.up, Vector3.up);
        return angle > pourAngleThreshold;
    }

    private void PourLiquidSmoothly()
    {
        float actualAmount = pourRate * Time.deltaTime;
        actualAmount = Mathf.Min(actualAmount, currentVolume);

        // Mengirimkan data cairan ke BeakerReceiver
        currentTarget.AddLiquid(liquidName, liquidColor, actualAmount);

        currentVolume -= actualAmount;
        currentVolume = Mathf.Clamp(currentVolume, 0f, maxVolume);

        UpdateOwnLiquidVisual();

        // --- TAMBAHAN LOGIKA ROTASI DINAMIS ---
        if (pourEffect != null)
        {
            // Memaksa posisi dan rotasi partikel system selalu sinkron dengan PourPoint sebelum menembakkan partikel baru
            pourEffect.transform.position = pourEffect.transform.parent.position;
            pourEffect.transform.rotation = pourEffect.transform.parent.rotation;
        }
        // --------------------------------------

        PlayPourEffect();
    }

    private void HandleSloshingVisualAndAudio()
    {
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        float speed = velocity.magnitude;

        if (speed > sloshThreshold)
        {
            if (sloshAudio != null && !sloshAudio.isPlaying)
            {
                sloshAudio.Play();
            }

            if (liquid != null)
            {
                float goyanganX = Mathf.Sin(Time.time * 20f) * (speed * 0.05f);
                float goyanganZ = Mathf.Cos(Time.time * 20f) * (speed * 0.05f);
                liquid.localRotation = Quaternion.Euler(goyanganX, 0f, goyanganZ);
            }
        }
        else
        {
            if (liquid != null)
            {
                liquid.localRotation = Quaternion.Slerp(liquid.localRotation, Quaternion.identity, Time.deltaTime * 5f);
            }
        }

        lastPosition = transform.position;
    }

    private void UpdateOwnLiquidVisual()
    {
        if (liquid == null) return;

        if (currentVolume <= 0f)
        {
            liquid.gameObject.SetActive(false);
            return;
        }

        liquid.gameObject.SetActive(true);

        float percent = currentVolume / maxVolume;
        float newScaleY = fullScale.y * percent;

        liquid.localPosition = initialLocalPosition;
        liquid.localScale = new Vector3(fullScale.x, newScaleY, fullScale.z);

        if (liquidMaterial != null)
        {
            liquidMaterial.color = liquidColor;
        }
    }

    private void SetupParticleColor()
    {
        if (pourEffect != null)
        {
            var mainModule = pourEffect.main;
            mainModule.startColor = liquidColor; // Mengubah warna partikel sesuai warna cairan
        }
    }

    private void PlayPourEffect()
    {
        if (pourEffect != null && !pourEffect.isPlaying) pourEffect.Play();
        if (pourAudio != null && !pourAudio.isPlaying) pourAudio.Play();
    }

    private void StopPouringEffects()
    {
        if (pourEffect != null && pourEffect.isPlaying) pourEffect.Stop();
        if (pourAudio != null && pourAudio.isPlaying) pourAudio.Stop();
    }

    // Mengeset target saat masuk area trigger BeakerReceiver
    public void SetTarget(BeakerReceiver receiver) => currentTarget = receiver;

    // Menghapus target saat keluar dari area trigger
    public void ClearTarget(BeakerReceiver receiver)
    {
        if (currentTarget == receiver) currentTarget = null;
    }
}