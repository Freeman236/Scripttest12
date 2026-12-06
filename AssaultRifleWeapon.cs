using UnityEngine;

namespace SamsaraShift.Gameplay.Combat
{
    public class AssaultRifleWeapon : WeaponController
    {
        [Header("Balistique du fusil d'assaut")]
        public float damagePerShot = 35f;
        public float range = 120f;

        protected override void Awake()
        {
            weaponName = "Fusil d'Assaut Standard";
            baseFireRate = 8f;
            baseMagazineSize = 30;
            reloadDuration = 1.8f;
            isAutomatic = true;
            weaponAccuracyBonusPercent = 0f;
            base.Awake();
        }

        protected override void ExecutePrimaryAction()
        {
            if (playerCamera == null) return;

            int tier = GetEffectiveWeaponTier();
            float rangeMult = (tier == 3) ? 1.25f : (tier == 2 ? 1.10f : 1.0f);
            float effectiveRange = range * rangeMult;

            Vector3 shotDirection = GetSpreadDirection();
            Ray ray = new Ray(playerCamera.transform.position, shotDirection);

            if (Physics.Raycast(ray, out RaycastHit hit, effectiveRange))
            {
                ApplyBallisticDamage(hit.collider, damagePerShot, shotDirection);
            }
        }
    }
}