using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Player;

namespace SamsaraShift.Data
{
    public class UnitLoadoutApplier : MonoBehaviour
    {
        [Header("Ligne de Table de la Classe Active")]
        public CharacterClassDefinitionSO classDefinition;

        [Header("Points d'Ancrage sur le Squelette")]
        public Transform weaponMountRight;
        public Transform weaponMountLeft;

        private GameObject _spawnedPrimaryWeapon;

        private void Start()
        {
            if (classDefinition != null)
                ApplyClassLoadout(classDefinition);
        }

        public void ApplyClassLoadout(CharacterClassDefinitionSO def)
        {
            if (def == null) return;
            classDefinition = def;

            // 1. Santé totale (Base + Bonus Armure)
            float armorHp = def.defaultArmor != null ? def.defaultArmor.bonusMaxHealth : 0f;
            DamageableHealth hp = GetComponent<DamageableHealth>();
            if (hp != null)
            {
                hp.maxHealth = def.baseMaxHealth + armorHp;
            }

            // 2. Vitesses & Poids total (Paquetage + Armure + Arme + Addons)
            float totalWeight = def.baseGearWeightKg;
            if (def.defaultArmor != null) totalWeight += def.defaultArmor.weightKg;
            if (def.primaryWeapon != null) totalWeight += def.primaryWeapon.weightKg;
            if (def.defaultPrimaryAddons != null)
            {
                for (int i = 0; i < def.defaultPrimaryAddons.Length; i++)
                    if (def.defaultPrimaryAddons[i] != null)
                        totalWeight += def.defaultPrimaryAddons[i].extraWeightKg;
            }

            SimpleFPSController fps = GetComponent<SimpleFPSController>();
            if (fps != null)
            {
                fps.walkSpeed = def.walkSpeed;
                fps.sprintSpeed = def.sprintSpeed;
                fps.carriedWeightKg = totalWeight;
            }

            // 3. Profil de précision du soldat
            SoldierClassProfile profile = GetComponent<SoldierClassProfile>();
            if (profile != null)
            {
                profile.baseSoldierSpreadDeg = def.baseSoldierSpreadDeg;
                profile.crouchStabilityMultiplier = def.crouchStabilityMultiplier;
                profile.baseGearWeightKg = totalWeight;
            }

            // 4. Matériau / Couleur d'uniforme de classe
            if (def.uniformMaterialOverride != null)
            {
                SkinnedMeshRenderer smr = GetComponentInChildren<SkinnedMeshRenderer>();
                if (smr != null) smr.sharedMaterial = def.uniformMaterialOverride;
            }

            // 5. Apparition de l'Arme Principale dans Weapon_Mount_R (+ couleur dynamique)
            EquipPrimaryWeapon(def.primaryWeapon);
        }

        private void EquipPrimaryWeapon(WeaponDefinitionSO weaponDef)
        {
            if (_spawnedPrimaryWeapon != null) Destroy(_spawnedPrimaryWeapon);
            if (weaponDef == null || weaponDef.weaponPrefab == null) return;

            if (weaponMountRight == null)
                weaponMountRight = FindDeepChild(transform, "Weapon_Mount_R");

            Transform parent = weaponMountRight != null ? weaponMountRight : transform;
            _spawnedPrimaryWeapon = Instantiate(weaponDef.weaponPrefab, parent, false);
            _spawnedPrimaryWeapon.transform.localPosition = Vector3.zero;
            _spawnedPrimaryWeapon.transform.localRotation = Quaternion.identity;

            if (weaponDef.skinMaterialOverride != null)
            {
                MeshRenderer mr = _spawnedPrimaryWeapon.GetComponentInChildren<MeshRenderer>();
                if (mr != null) mr.sharedMaterial = weaponDef.skinMaterialOverride;
            }
        }

        private Transform FindDeepChild(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName) return child;
                Transform found = FindDeepChild(child, childName);
                if (found != null) return found;
            }
            return null;
        }
    }
}