using UnityEngine;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "Weapon_New", menuName = "SamsaraShift/Tables/4. Arme (WeaponDefinition)")]
    public class WeaponDefinitionSO : ScriptableObject
    {
        [Header("Identité & Modèle 3D (Assets/_Project/Prefabs/Weapons)")]
        public PrimaryWeaponId weaponId = PrimaryWeaponId.AssaultRifleStandard;
        public string weaponName = "Fusil d'Assaut Standard";
        public GameObject weaponPrefab;
        [Tooltip("Permet de recolorer un même Prefab d'arme sans le dupliquer")]
        public Material skinMaterialOverride;

        [Header("Balistique de Base (Rang 1)")]
        public float baseDamage = 35f;
        public float baseFireRate = 8f;
        public int baseMagazineSize = 30;
        public float reloadDuration = 1.8f;
        public float effectiveRange = 120f;
        public bool isAutomatic = true;
        public bool isSuppressed = false;
        public float weightKg = 4.0f;
        public ArmorPenetrationTier penetrationTier = ArmorPenetrationTier.LightBallistic;

        [Header("Table Relationnelle : Addons Autorisés sur cette Arme")]
        public WeaponAddonDefinitionSO[] compatibleAddons;

        public bool IsAddonCompatible(WeaponAddonDefinitionSO addon)
        {
            if (addon == null) return false;
            if (compatibleAddons == null) return false;
            for (int i = 0; i < compatibleAddons.Length; i++)
                if (compatibleAddons[i] == addon) return true;
            return false;
        }
    }
}