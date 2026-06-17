using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Chemistry/Liquid Recipe")]
public class LiquidRecipe : ScriptableObject
{
    [Header("Nama Reaksi")]
    public string recipeName;

    [Header("Bahan Kimia Cairan")]
    public string liquidInputA;
    public string liquidInputB;

    [Header("Hasil Reaksi")]
    public string resultLiquidName;
    public Color resultColor = Color.white;

    [Header("Effect Reaksi")]
    public GameObject reactionEffectPrefab;
    public AudioClip reactionSound;
}