using UnityEngine;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "Addon_New", menuName = "SamsaraShift/Tables/2. Addon Arme (WeaponAddonDefinition)")]
    public class WeaponAddonDefinitionSO : ScriptableObject
    {
        [Header("Identité de l'Addon")]
        public string addonId = "ADD_REFLEX";
        public string addonName = "Viseur Réflexe";
        public WeaponAddonType addonType = WeaponAddonType.ReflexSight;

        [Header("Modificateurs Balistiques")]
        public float damageMultiplier = 1.0f;
        public float accuracyBonusPercent = 10f;
        public int bonusMagazineRounds = 0;
        public float extraWeightKg = 0.35f;

        [Header("Visuel 3D Optionnel (Attaché à l'arme)")]
        public GameObject attachmentPrefab;
    }
}