using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Vehicles
{
    public enum VehicleDamageMalusType { None, MobilityPenalty, WeaponMisfirePenalty }

    public class VehicleDamageAndEjectSystem : MonoBehaviour
    {
        [Header("Santé & Équipage Embarqué")]
        public DamageableHealth vehicleHealth;
        public string pilotPlayerId;
        public bool isPilotAlive = true;
        public readonly List<Transform> embarkedSurvivors = new List<Transform>();

        [Header("Malus Progressifs (<50% et <25% PV)")]
        public VehicleDamageMalusType activeMalus = VehicleDamageMalusType.None;
        public float currentSpeedAndHandlingMult = 1.0f;
        public float currentWeaponMisfireChance = 0f;

        [Header("Destruction Retardée (1 à 10s) & Explosion")]
        public bool isWreckedCountingDown = false;
        public float explosionFuseRemaining = 0f;
        public float wreckExplosionRadius = 14f;
        public float wreckExplosionDamage = 250f;

        private bool _hasExploded = false;

        private void Awake()
        {
            if (vehicleHealth == null) vehicleHealth = GetComponent<DamageableHealth>();
        }

        private void Update()
        {
            if (vehicleHealth == null || _hasExploded) return;

            if (!isWreckedCountingDown)
            {
                EvaluateHealthMalusThresholds();
                if (vehicleHealth.IsDead)
                    BeginWreckCountdownAndKillPilot();
                return;
            }

            // Fenêtre de survie (1 à 10s) : les gunners et passagers peuvent sauter avec X !
            if (Input.GetKeyDown(GameKeyBindings.EmergencyEject))
                EjectAllRemainingSurvivors();

            explosionFuseRemaining -= Time.deltaTime;
            if (explosionFuseRemaining <= 0f)
                DetonateWreckExplosion();
        }

        private void EvaluateHealthMalusThresholds()
        {
            if (vehicleHealth.maxHealth <= 0f) return;
            float ratio = vehicleHealth.CurrentHealth / vehicleHealth.maxHealth;

            if (ratio >= 0.50f)
            {
                activeMalus = VehicleDamageMalusType.None;
                currentSpeedAndHandlingMult = 1.0f;
                currentWeaponMisfireChance = 0f;
                return;
            }

            if (activeMalus == VehicleDamageMalusType.None)
                activeMalus = (Random.value < 0.5f) ? VehicleDamageMalusType.MobilityPenalty : VehicleDamageMalusType.WeaponMisfirePenalty;

            // Doublement automatique du malus sous 25% de vie !
            int tier = (ratio < 0.25f) ? 2 : 1;
            currentSpeedAndHandlingMult = (activeMalus == VehicleDamageMalusType.MobilityPenalty) ? (1f - 0.10f * tier) : 1.0f;
            currentWeaponMisfireChance = (activeMalus == VehicleDamageMalusType.WeaponMisfirePenalty) ? (0.25f * tier) : 0f;
        }

        private void BeginWreckCountdownAndKillPilot()
        {
            isWreckedCountingDown = true;
            isPilotAlive = false; // Le pilote meurt instantanément quand le véhicule meurt
            explosionFuseRemaining = Random.Range(1.5f, 10.0f);
            Debug.Log("[VÉHICULE EN PERDITION] Pilote tué ! Explosion dans " + explosionFuseRemaining.ToString("F1") + "s — Appuyez sur X pour sauter !");
        }

        public void EjectAllRemainingSurvivors()
        {
            for (int i = 0; i < embarkedSurvivors.Count; i++)
            {
                Transform s = embarkedSurvivors[i];
                if (s == null) continue;
                s.SetParent(null);
                s.position = transform.position + (transform.right * (i % 2 == 0 ? -3f : 3f)) + Vector3.up * 1.5f;
            }
            embarkedSurvivors.Clear();
        }

        private void DetonateWreckExplosion()
        {
            _hasExploded = true;
            float r2 = wreckExplosionRadius * wreckExplosionRadius;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                var t = SwarmTargetTag.AllTargets[i];
                if (t != null && t.gameObject.activeInHierarchy && (t.transform.position - transform.position).sqrMagnitude <= r2)
                    t.GetComponentInParent<DamageableHealth>()?.TakeDamage(wreckExplosionDamage);
            }
            Destroy(gameObject, 0.2f);
        }
    }
}