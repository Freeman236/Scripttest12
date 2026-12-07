using UnityEngine;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "Armor_New", menuName = "SamsaraShift/Tables/1. Armure (ArmorDefinition)")]
    public class ArmorDefinitionSO : ScriptableObject
    {
        [Header("Identité & Rang")]
        public string armorId = "ARM_STD_01";
        public string armorName = "Armure Standard Infanterie";
        [Range(1, 3)] public int armorTier = 1;

        [Header("Protection & Poids")]
        public float bonusMaxHealth = 0f;
        [Range(0f, 0.90f)] public float damageReductionPercent = 0.15f;
        public float weightKg = 8f;

        [Header("Visuel Optionnel")]
        public Material armorMaterialOverride;
    }
}