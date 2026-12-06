using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.Gameplay.Swarm
{
    public class EnemyDcaBattery : MonoBehaviour
    {
        public static readonly List<EnemyDcaBattery> AllBatteries = new List<EnemyDcaBattery>();

        [Header("Identité & État DCA Bio-Plasma")]
        public string batteryId = "DCA-01";
        public DamageableHealth batteryHealth;
        public float spotDurationSeconds = 300f; // 5 minutes visibles sur la carte une fois repérée

        [Header("Garnison Cachée (SpawnDef_DCA)")]
        public GameObject[] hiddenGuardPrefabs;
        public Transform[] guardAmbushPoints;
        public float ambushRevealRadius = 45f;

        public bool IsDestroyed => batteryHealth == null || batteryHealth.IsDead;
        public bool IsCurrentlySpotted => !IsDestroyed && Time.time <= _spottedUntilTime;
        public float RemainingSpotSeconds => IsCurrentlySpotted ? (_spottedUntilTime - Time.time) : 0f;

        private float _spottedUntilTime = -1f;
        private bool _ambushTriggered = false;

        private void OnEnable()
        {
            if (!AllBatteries.Contains(this)) AllBatteries.Add(this);
        }

        private void OnDisable()
        {
            AllBatteries.Remove(this);
        }

        private void Awake()
        {
            if (batteryHealth == null) batteryHealth = GetComponent<DamageableHealth>();
        }

        private void Update()
        {
            if (IsDestroyed || _ambushTriggered) return;

            // Déclenche la garnison cachée si une patrouille ou un blindé approche
            float r2 = ambushRevealRadius * ambushRevealRadius;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                var t = SwarmTargetTag.AllTargets[i];
                if (t != null && t.gameObject.activeInHierarchy && (t.transform.position - transform.position).sqrMagnitude <= r2)
                {
                    TriggerHiddenDefenders();
                    break;
                }
            }
        }

        // Appelé par un Éclaireur ou un Gunner (jumelles zoom + ping)
        public void SpotBatteryForFiveMinutes()
        {
            if (IsDestroyed) return;
            _spottedUntilTime = Time.time + spotDurationSeconds;
            Debug.Log("[RECON DCA] Batterie " + batteryId + " localisée pour 5 minutes !");
        }

        public void TriggerHiddenDefenders()
        {
            if (_ambushTriggered || hiddenGuardPrefabs == null || hiddenGuardPrefabs.Length == 0) return;
            _ambushTriggered = true;

            int count = (guardAmbushPoints != null && guardAmbushPoints.Length > 0) ? guardAmbushPoints.Length : 4;
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = (guardAmbushPoints != null && i < guardAmbushPoints.Length && guardAmbushPoints[i] != null)
                    ? guardAmbushPoints[i].position
                    : transform.position + new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f));

                GameObject prefab = hiddenGuardPrefabs[Random.Range(0, hiddenGuardPrefabs.Length)];
                if (prefab != null) Instantiate(prefab, pos, Quaternion.identity);
            }
        }
    }
	
	public class EnemyDcaCombatModule : MonoBehaviour
    {
        [Header("Mode 1 : Artillerie Lourde (Vision Partagée Essaim)")]
        public float artilleryMinRange = 100f;
        public float artilleryMaxRange = 1000f;
        public float artilleryCooldown = 10f;
        public float artilleryDamage = 120f;
        public float artilleryExplosionRadius = 8f;

        [Header("Mode 2 : Flak Anti-Aérien Rapide")]
        public float flakMaxRange = 650f;
        public float flakCooldown = 0.65f;
        public float flakDamage = 35f;

        [Header("Capacité Spéciale : Auto-Destruction si Acculée")]
        public float corneredTriggerRadius = 12f;
        public float overloadFuseSeconds = 3.0f;
        public float selfDestructRadius = 15f;
        public float selfDestructDamage = 350f;

        private EnemyDcaBattery _battery;
        private float _nextFireTime;
        private bool _isOverloading;
        private float _overloadExplodeTime;

        private void Awake() { _battery = GetComponent<EnemyDcaBattery>(); }

        private void Update()
        {
            if (_battery == null || _battery.IsDestroyed) return;

            if (_isOverloading)
            {
                transform.localScale += Vector3.one * (0.45f * Time.deltaTime);
                if (Time.time >= _overloadExplodeTime) TriggerSelfDestructExplosion();
                return;
            }

            if (CheckCorneredByEnemies())
            {
                _isOverloading = true;
                _overloadExplodeTime = Time.time + overloadFuseSeconds;
                return;
            }

            if (Time.time < _nextFireTime) return;

            // Priorité Mode 2 : Flak rapide si un avion humain est détecté
            SwarmTargetTag airTarget = FindTarget(TargetCategory.AircraftOrTurret, 0f, flakMaxRange, false);
            if (airTarget != null)
            {
                _nextFireTime = Time.time + flakCooldown;
                airTarget.GetComponentInParent<DamageableHealth>()?.TakeDamage(flakDamage);
                return;
            }

            // Sinon Mode 1 : Artillerie (100m - 1000m) sur cible vue par l'Essaim
            SwarmTargetTag groundTarget = FindTarget(TargetCategory.StandardSoldier, artilleryMinRange, artilleryMaxRange, true);
            if (groundTarget != null)
            {
                _nextFireTime = Time.time + artilleryCooldown;
                ApplyBlast(groundTarget.transform.position, artilleryExplosionRadius, artilleryDamage);
            }
        }

        private bool CheckCorneredByEnemies()
        {
            float r2 = corneredTriggerRadius * corneredTriggerRadius;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                var t = SwarmTargetTag.AllTargets[i];
                if (t != null && t.gameObject.activeInHierarchy && t.category != TargetCategory.AircraftOrTurret)
                    if ((t.transform.position - transform.position).sqrMagnitude <= r2) return true;
            }
            return false;
        }

        private SwarmTargetTag FindTarget(TargetCategory filter, float minR, float maxR, bool requiresSwarmSpot)
        {
            float min2 = minR * minR; float max2 = maxR * maxR;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                var t = SwarmTargetTag.AllTargets[i];
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                if (filter == TargetCategory.AircraftOrTurret && t.category != TargetCategory.AircraftOrTurret) continue;
                if (filter != TargetCategory.AircraftOrTurret && t.category == TargetCategory.AircraftOrTurret) continue;

                float d2 = (t.transform.position - transform.position).sqrMagnitude;
                if (d2 < min2 || d2 > max2) continue;
                if (!requiresSwarmSpot || IsSpottedByAnyCreature(t.transform.position)) return t;
            }
            return null;
        }

        private bool IsSpottedByAnyCreature(Vector3 pos)
        {
            for (int i = 0; i < SwarmCreatureAgent.ActiveCreatures.Count; i++)
            {
                var c = SwarmCreatureAgent.ActiveCreatures[i];
                if (c != null && (c.transform.position - pos).sqrMagnitude <= 65f * 65f) return true;
            }
            return false;
        }

        private void TriggerSelfDestructExplosion()
        {
            ApplyBlast(transform.position, selfDestructRadius, selfDestructDamage);
            _battery.batteryHealth?.TakeDamage(999999f);
        }

        private void ApplyBlast(Vector3 center, float radius, float dmg)
        {
            float r2 = radius * radius;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                var t = SwarmTargetTag.AllTargets[i];
                if (t != null && t.gameObject.activeInHierarchy && (t.transform.position - center).sqrMagnitude <= r2)
                    t.GetComponentInParent<DamageableHealth>()?.TakeDamage(dmg);
            }
        }
    }
	
}