using System;
using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.Combat
{
    public enum PrimaryWeaponId { AssaultRifleStandard, HeavyCarbine, MarksmanRifle, LightMachineGun, TacticalShotgun }
    public enum WeaponAddonType { None, ReflexSight, LongRangeScope, ExtendedMag, HeavyBarrel, LaserDesignator, RecoilCompensator }

    [Serializable]
    public class ServerWeaponRule
    {
        public PrimaryWeaponId weaponId;
        public int baseDamage = 35;
        public int baseMagazineSize = 30;
        public WeaponAddonType[] compatibleAddons;
    }

    public class WeaponAddonsAndServerAuthority : MonoBehaviour
    {
        public static WeaponAddonsAndServerAuthority Instance { get; private set; }

        [Header("Table Officielle Serveur (Fait Foi en Multi)")]
        public List<ServerWeaponRule> authoritativeWeaponRules = new List<ServerWeaponRule>();

        private void Awake() { Instance = this; }

        // Validation anti-triche côté serveur (ou hôte solo/LAN)
        public bool IsAddonAllowedOnWeapon(PrimaryWeaponId weaponId, WeaponAddonType addon)
        {
            if (addon == WeaponAddonType.None) return true;
            ServerWeaponRule rule = GetRule(weaponId);
            if (rule == null || rule.compatibleAddons == null) return false;

            for (int i = 0; i != rule.compatibleAddons.Length; i++)
                if (rule.compatibleAddons[i] == addon) return true;
            return false;
        }

        public int ComputeAuthoritativeDamage(PrimaryWeaponId weaponId, WeaponAddonType addon, bool isSquadLeaderMarkedTarget)
        {
            ServerWeaponRule rule = GetRule(weaponId);
            int dmg = rule != null ? rule.baseDamage : 35;

            if (IsAddonAllowedOnWeapon(weaponId, addon) && addon == WeaponAddonType.HeavyBarrel)
                dmg = Mathf.RoundToInt(dmg * 1.08f);

            // Bonus +10% si la cible est désignée par le Chef d'escouade ou Chef SEAL
            if (isSquadLeaderMarkedTarget)
                dmg = Mathf.RoundToInt(dmg * 1.10f);

            return dmg;
        }

        private ServerWeaponRule GetRule(PrimaryWeaponId weaponId)
        {
            for (int i = 0; i != authoritativeWeaponRules.Count; i++)
                if (authoritativeWeaponRules[i].weaponId == weaponId) return authoritativeWeaponRules[i];
            return null;
        }
    }
}