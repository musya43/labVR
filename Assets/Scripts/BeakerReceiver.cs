using UnityEngine;
using System.Collections.Generic;

public class BeakerReceiver : MonoBehaviour
{
    [Header("Liquid Visual di Beaker Besar")]
    [SerializeField] private Transform liquid;
    [SerializeField] private Renderer liquidRenderer;

    [Header("Volume")]
    [SerializeField] private float maxVolume = 100f;
    [SerializeField] private float currentVolume = 0f;

    [Header("Ukuran Liquid")]
    [SerializeField] private float maxLiquidScaleY = 0.25f;

    [Header("Daftar Resep Reaksi Kimia")]
    [SerializeField] private List<LiquidRecipe> recipes;

    [Header("Effect Reaksi")]
    [SerializeField] private Transform reactionEffectPoint;

    [Header("Panduan Praktikum")]
    [SerializeField] private LabSafetyZone labSafetyZone;
    [SerializeField] private float minimalVolumeUntukSelesai = 5f;

    // ==========================================
    // UPDATE UNTUK SECRET RECIPE (DOMBA)
    // ==========================================
    [Header("Secret Recipe Setup")]
    [Tooltip("Nama hasil cairan ramuan yang bisa mengubah NPC jadi domba")]
    [SerializeField] private string sheepPotionResultName = "RamuanDomba";
    private bool isSheepRecipeComplete = false;
    // ==========================================

    // ==========================================================
    // TAMBAHAN: Variabel pelacak efek reaksi yang sedang aktif
    // ==========================================================
    private GameObject activeReactionEffect;
    // ==========================================================

    private Dictionary<string, float> liquidContents = new Dictionary<string, float>();

    private string currentLiquidName = "Empty";
    private Color currentLiquidColor = Color.clear;

    private Vector3 baseScale;
    private Vector3 initialLocalPosition;

    private bool sudahMelaporkanCairanDituang = false;

    private void Awake()
    {
        if (liquid != null)
        {
            baseScale = liquid.localScale;
            initialLocalPosition = liquid.localPosition;
            liquid.gameObject.SetActive(currentVolume > 0);
        }
    }

    public void AddLiquid(string incomingName, Color incomingColor, float amount)
    {
        currentVolume += amount;
        currentVolume = Mathf.Clamp(currentVolume, 0f, maxVolume);

        if (liquidContents.ContainsKey(incomingName))
        {
            liquidContents[incomingName] += amount;
        }
        else
        {
            liquidContents.Add(incomingName, amount);
        }

        CalculateBlendedVisual(incomingColor, amount);
        CheckForRecipes();
        UpdateLiquidVisual();
        CekPanduanMenuangCairan();

        Debug.Log($"Gelas berisi: {currentLiquidName} | Total Volume: {currentVolume}ml");
    }

    private void CalculateBlendedVisual(Color incomingColor, float amount)
    {
        if (currentVolume <= amount)
        {
            currentLiquidColor = incomingColor;
        }
        else
        {
            float blendRatio = amount / currentVolume;
            currentLiquidColor = Color.Lerp(currentLiquidColor, incomingColor, blendRatio);
        }
    }

    private void CheckForRecipes()
    {
        if (recipes == null || recipes.Count == 0) return;

        foreach (LiquidRecipe recipe in recipes)
        {
            bool hasA = liquidContents.ContainsKey(recipe.liquidInputA);
            bool hasB = liquidContents.ContainsKey(recipe.liquidInputB);

            if (hasA && hasB)
            {
                float volA = liquidContents[recipe.liquidInputA];
                float volB = liquidContents[recipe.liquidInputB];

                if (volA > 5f && volB > 5f)
                {
                    TriggerReaction(recipe);
                    break;
                }
            }
        }
    }

    private void TriggerReaction(LiquidRecipe recipe)
    {
        liquidContents.Clear();
        liquidContents.Add(recipe.resultLiquidName, currentVolume);

        currentLiquidName = recipe.resultLiquidName;
        currentLiquidColor = recipe.resultColor;

        // ---------------------------------------------------------
        // VALIDASI: Cek apakah hasil reaksi adalah RamuanDomba
        // ---------------------------------------------------------
        if (currentLiquidName == sheepPotionResultName)
        {
            isSheepRecipeComplete = true;
            Debug.LogWarning("✨ RAMUAN RAHASIA DOMBA BERHASIL DICAMPUR! Siap dilempar ke NPC! ✨");
        }
        // ---------------------------------------------------------

        if (recipe.reactionEffectPrefab != null)
        {
            Vector3 spawnPosition = reactionEffectPoint != null
                ? reactionEffectPoint.position
                : liquid.position;

            // TAMBAHAN: Menampung object klon prefab ke dalam variabel aktif
            activeReactionEffect = Instantiate(recipe.reactionEffectPrefab, spawnPosition, Quaternion.identity);

            // TAMBAHAN: Mengatur opsional agar efek menempel di beaker (ikut bergerak saat dibawa)
            activeReactionEffect.transform.SetParent(this.transform);
        }

        if (recipe.reactionSound != null)
        {
            AudioSource.PlayClipAtPoint(recipe.reactionSound, transform.position);
        }

        Debug.LogWarning("REAKSI TERJADI: " + recipe.recipeName);
    }

    private void UpdateLiquidVisual()
    {
        if (liquid == null) return;

        if (currentVolume <= 0f)
        {
            liquid.gameObject.SetActive(false);
            return;
        }

        liquid.gameObject.SetActive(true);

        float percent = currentVolume / maxVolume;
        float newScaleY = maxLiquidScaleY * percent;

        liquid.localPosition = initialLocalPosition;
        liquid.localScale = new Vector3(baseScale.x, newScaleY, baseScale.z);

        if (liquidRenderer != null)
        {
            liquidRenderer.material.color = currentLiquidColor;
        }
    }

    private void CekPanduanMenuangCairan()
    {
        if (sudahMelaporkanCairanDituang) return;

        if (currentVolume >= minimalVolumeUntukSelesai)
        {
            sudahMelaporkanCairanDituang = true;

            if (labSafetyZone != null)
            {
                labSafetyZone.TuangkanCairanKeBeakerBesar();
            }

            Debug.Log("[Guide] Cairan sudah dituangkan ke beaker besar.");
        }
    }

    public void ClearLiquid()
    {
        currentVolume = 0f;
        liquidContents.Clear();
        currentLiquidName = "Empty";
        currentLiquidColor = Color.clear;
        sudahMelaporkanCairanDituang = false;

        // Reset status resep rahasia saat gelas dibersihkan/direset
        isSheepRecipeComplete = false;

        // ==========================================================
        // TAMBAHAN: Hancurkan sisa partikel/efek reaksi jika masih ada
        // ==========================================================
        if (activeReactionEffect != null)
        {
            Destroy(activeReactionEffect);
        }
        // ==========================================================

        if (liquid != null)
        {
            liquid.gameObject.SetActive(false);
        }
    }

    public float GetCurrentVolume()
    {
        return currentVolume;
    }

    // ----------------------------------------------------------------------
    // FUNGSI PENGHUBUNG: Digunakan script NPC untuk mengecek kelayakan kutukan
    // ----------------------------------------------------------------------
    public bool CheckIsSheepRecipeComplete()
    {
        return isSheepRecipeComplete;
    }
}