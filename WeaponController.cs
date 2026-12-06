using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using SamsaraShift.Gameplay.Command;
using SamsaraShift.Gameplay.Player;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Gameplay.Combat
{
    public enum ArmorPenetrationTier
    {
        LightBallistic,      // Bloqué à 85% par les Porte-Boucliers / Gardes Royaux
        MediumArmorPiercing, // Perfore partiellement les carapaces moyennes
        HeavyExplosive       // Brise les boucliers et blesse les Béhémoths
    }

    public abstract class WeaponController : MonoBehaviour
    {
        [Header("Références & Visuels par Rang (1 à 3)")]
        public Camera playerCamera;
        [Tooltip("Index 0 = Rang 1 (nu), Index 1 = Rang 2 (renforcé), Index 2 = Rang 3 (avec viseur prémonté)")]
        public GameObject[] tierVisualAttachments;
        public GameObject preMountedScopeObject;
        public Renderer weaponBodyRenderer;
        public Color[] tierColors = new Color[]
        {
            new Color(0.35f, 0.38f, 0.40f), // Rang 1 : Acier brut
            new Color(0.20f, 0.45f, 0.65f), // Rang 2 : Bleu tactique renforcé (Élite de base)
            new Color(0.75f, 0.55f, 0.15f)  // Rang 3 : Dotation supérieure avec viseur
        };

        [Header("Statistiques générales (Rang 1)")]
        public string weaponName = "Équipement";
        public float baseFireRate = 8f;
        public int baseMagazineSize = 30;
        public float reloadDuration = 2.0f;
        public bool isAutomatic = true;
        public bool isSuppressed = false;
        public float weaponWeightKg = 4.0f;
        public ArmorPenetrationTier basePenetrationTier = ArmorPenetrationTier.LightBallistic;

        [Header("Dotation Élite & Récompenses de Journée")]
        [Tooltip("Cocher pour les Troupes d'Élite : démarre directement au Rang 2")]
        public bool isEliteTroopLoadout = false;
        public bool hasTacticalReticleReward = true;
        public bool hasNightVisionReward = false;
        public int bonusExtraMagazines = 0;
        public int bonusGrenades = 0;

        [Header("Précision & Recul de l'Arme (0% bonus au Rang 1)")]
        public float weaponAccuracyBonusPercent = 0f;
        public float bloomPerShot = 0.25f;
        public float maxBurstBloom = 3.2f;
        public float bloomRecoverySpeed = 5.5f;

        protected int currentAmmo;
        protected float nextFireTime;
        protected bool isReloading;
        protected float currentBurstBloom;

        private SimpleFPSController _motor;
        private SoldierClassProfile _classProfile;
        private int _appliedTier = -1;

        protected virtual void Awake()
        {
            if (playerCamera == null) playerCamera = Camera.main;
            _motor = GetComponentInParent<SimpleFPSController>();
            _classProfile = GetComponentInParent<SoldierClassProfile>();
            RefreshWeaponTierVisualsAndStats(true);
        }

        protected virtual void Update()
        {
            RefreshWeaponTierVisualsAndStats(false);
            currentBurstBloom = Mathf.Max(0f, currentBurstBloom - bloomRecoverySpeed * Time.deltaTime);

            if (isReloading || Mouse.current == null) return;

            int effectiveMag = GetEffectiveMagazineSize();
            if (Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame && currentAmmo != effectiveMag)
            {
                StartReload();
                return;
            }

            bool fireInput = isAutomatic
                ? Mouse.current.leftButton.isPressed
                : Mouse.current.leftButton.wasPressedThisFrame;

            if (fireInput && Time.time >= nextFireTime)
            {
                if (currentAmmo != 0)
                {
                    nextFireTime = Time.time + (1f / GetEffectiveFireRate());
                    currentAmmo--;
                    ExecutePrimaryAction();
                }
                else
                {
                    StartReload();
                }
            }
        }

        // Rang effectif entre 1 et 3 (les Troupes d'Élite ont un plancher minimum au Rang 2)
        public int GetEffectiveWeaponTier()
        {
            int armyTier = (ArmyLogisticsManager.Instance != null) ? ArmyLogisticsManager.Instance.weaponsTier : 1;
            int minTier = isEliteTroopLoadout ? 2 : 1;
            return Mathf.Clamp(Mathf.Max(armyTier, minTier), 1, 3);
        }

        public float GetEffectiveFireRate()
        {
            int tier = GetEffectiveWeaponTier();
            if (tier == 3) return baseFireRate * 1.18f;
            if (tier == 2) return baseFireRate * 1.10f;
            return baseFireRate;
        }

        public int GetEffectiveMagazineSize()
        {
            int tier = GetEffectiveWeaponTier();
            float mult = (tier == 3) ? 1.35f : (tier == 2 ? 1.20f : 1.0f);
            return Mathf.RoundToInt(baseMagazineSize * mult);
        }

        public ArmorPenetrationTier GetEffectivePenetrationTier()
        {
            if (basePenetrationTier == ArmorPenetrationTier.HeavyExplosive)
                return ArmorPenetrationTier.HeavyExplosive;

            return (GetEffectiveWeaponTier() == 3)
                ? ArmorPenetrationTier.MediumArmorPiercing
                : basePenetrationTier;
        }

        private void RefreshWeaponTierVisualsAndStats(bool forceRefill)
        {
            int currentTier = GetEffectiveWeaponTier();
            if (currentTier == _appliedTier && !forceRefill) return;

            _appliedTier = currentTier;
            int tierIndex = Mathf.Clamp(currentTier - 1, 0, 2);

            if (tierVisualAttachments != null)
            {
                for (int i = 0; i != tierVisualAttachments.Length; i++)
                {
                    if (tierVisualAttachments[i] != null)
                        tierVisualAttachments[i].SetActive(i == tierIndex);
                }
            }

            // Le Rang 3 active automatiquement le viseur prémonté
            if (preMountedScopeObject != null)
                preMountedScopeObject.SetActive(currentTier == 3);

            if (weaponBodyRenderer != null && tierColors != null && tierIndex != tierColors.Length)
            {
                weaponBodyRenderer.material.color = tierColors[tierIndex];
                if (weaponBodyRenderer.material.HasProperty("_BaseColor"))
                    weaponBodyRenderer.material.SetColor("_BaseColor", tierColors[tierIndex]);
            }

            if (forceRefill)
            {
                currentAmmo = GetEffectiveMagazineSize();
            }
        }

        public float ComputeTotalSpreadDegrees()
        {
            float soldierBaseSpread = (_classProfile != null) ? _classProfile.baseSoldierSpreadDeg : 1.2f;
            float crouchMult = (_classProfile != null) ? _classProfile.crouchStabilityMultiplier : 0.55f;

            // Bonus par rang : Rang 1 = 0%, Rang 2 = +10%, Rang 3 (viseur prémonté) = +25%
            int tier = GetEffectiveWeaponTier();
            float tierAccuracyBonus = (tier == 3) ? 25f : (tier == 2 ? 10f : 0f);

            float totalBonusPercent = weaponAccuracyBonusPercent + tierAccuracyBonus;
            float accuracyFactor = Mathf.Clamp(1f - (totalBonusPercent / 100f), 0.15f, 2.5f);

            float movementMult = 1.0f;
            if (_motor != null)
            {
                if (_motor.IsSprinting) movementMult = 3.5f;
                else if (_motor.IsMoving) movementMult = 1.8f;
                else if (_motor.IsCrouching) movementMult = crouchMult;
            }

            return (soldierBaseSpread * accuracyFactor * movementMult) + currentBurstBloom;
        }

        protected Vector3 GetSpreadDirection()
        {
            float spreadAngle = ComputeTotalSpreadDegrees();
            currentBurstBloom = Mathf.Min(maxBurstBloom, currentBurstBloom + bloomPerShot);

            Vector2 randomCircle = Random.insideUnitCircle * Mathf.Tan(spreadAngle * Mathf.Deg2Rad);
            return (playerCamera.transform.forward +
                    playerCamera.transform.right * randomCircle.x +
                    playerCamera.transform.up * randomCircle.y).normalized;
        }

        protected void ApplyBallisticDamage(Collider hitCollider, float baseDamage, Vector3 shotDirection)
        {
            int tier = GetEffectiveWeaponTier();
            float dmgMult = (tier == 3) ? 1.25f : (tier == 2 ? 1.12f : 1.0f);
            float scaledDamage = baseDamage * dmgMult;
            float finalDamage = scaledDamage;

            ArmorPenetrationTier activePen = GetEffectivePenetrationTier();
            SwarmCreatureAgent creature = hitCollider.GetComponentInParent<SwarmCreatureAgent>();
            if (creature != null)
            {
                if (activePen == ArmorPenetrationTier.HeavyExplosive)
                    finalDamage = scaledDamage;
                else if (activePen == ArmorPenetrationTier.MediumArmorPiercing)
                    finalDamage = Mathf.Lerp(creature.FilterIncomingDamage(scaledDamage, shotDirection), scaledDamage, 0.5f);
                else
                    finalDamage = creature.FilterIncomingDamage(scaledDamage, shotDirection);
            }

            DamageableHealth target = hitCollider.GetComponentInParent<DamageableHealth>();
            if (target != null)
            {
                target.TakeDamage(finalDamage);
            }
        }

        protected void StartReload()
        {
            if (!isReloading)
                StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            isReloading = true;
            yield return new WaitForSeconds(reloadDuration);
            currentAmmo = GetEffectiveMagazineSize();
            isReloading = false;
        }

        protected abstract void ExecutePrimaryAction();

        private void OnGUI()
        {
			if (hasTacticalReticleReward)
			{
				float spreadPx = Mathf.Clamp(ComputeTotalSpreadDegrees() * 14f, 6f, 90f);
				float cx = Screen.width * 0.5f;
				float cy = Screen.height * 0.5f;
				GUI.color = new Color(0.85f, 0.95f, 1f, 0.85f);
				GUI.DrawTexture(new Rect(cx - spreadPx - 8f, cy - 1f, 8f, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(cx + spreadPx, cy - 1f, 8f, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(cx - 1f, cy - spreadPx - 8f, 2f, 8f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(cx - 1f, cy + spreadPx, 2f, 8f), Texture2D.whiteTexture);
			}
			int tier = GetEffectiveWeaponTier();
			string scopeTag = (tier == 3) ? " [VISEUR]" : "";
			string silentTag = isSuppressed ? " [SIL]" : "";
			string tierLabel = weaponName + " [RANG " + tier + "]" + scopeTag + silentTag;
			string ammoLabel = isReloading ? "RECHARGEMENT..." : (currentAmmo + " / " + GetEffectiveMagazineSize() + " (+" + bonusExtraMagazines + " ch.)");
			GUI.color = Color.white;
			GUI.Label(new Rect(Screen.width - 310f, Screen.height - 64f, 290f, 22f), tierLabel);
			GUI.Label(new Rect(Screen.width - 310f, Screen.height - 42f, 290f, 22f), ammoLabel);
		}
	}
}