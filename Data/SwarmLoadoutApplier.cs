using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Data
{
    public class SwarmLoadoutApplier : MonoBehaviour
    {
        [Header("Ligne de Table de la Créature")]
        public SwarmCreatureDefinitionSO creatureDefinition;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (creatureDefinition != null)
                ApplyCreatureDefinition(creatureDefinition);
        }

        public void ApplyCreatureDefinition(SwarmCreatureDefinitionSO def)
        {
            if (def == null) return;
            creatureDefinition = def;

            // 1. Santé & Masse Physique
            DamageableHealth hp = GetComponent<DamageableHealth>();
            if (hp != null) hp.maxHealth = def.maxHealth;

            if (_rb == null) _rb = GetComponent<Rigidbody>();
            if (_rb != null) _rb.mass = def.baseMassKg;

            // 2. Comportement & Attaques sur SwarmCreatureAgent
            SwarmCreatureAgent agent = GetComponent<SwarmCreatureAgent>();
            if (agent != null)
            {
                agent.species = def.species;
                agent.doctrine = def.doctrine;
                agent.targetPreference = def.targetPreference;
                agent.assignedSlotRole = def.defaultSlotRole;
                agent.isSoloRouteUnit = def.isSoloRouteUnit;
                agent.moveSpeed = def.moveSpeed;
                agent.hasFrontalArmor = (def.armorZone == ArmorCoverageZone.Frontal || def.armorZone == ArmorCoverageZone.Full);
                agent.primaryAttack = def.primaryAttack;
                agent.secondaryAttack = def.secondaryAttack;
                agent.specialAbility = def.specialAbility;
                agent.abilityCooldown = def.abilityCooldown;
                agent.ApplyRankConfiguration(def.rank);
            }

            // 3. Zones Critiques Anatomiques (ex: Yeux du Rhino)
            CreatureAnatomyAndTargetMark anatomy = GetComponent<CreatureAnatomyAndTargetMark>();
            if (anatomy != null && def.criticalZoneRules != null && def.criticalZoneRules.Length > 0)
            {
                List<CriticalBodyZone> zones = new List<CriticalBodyZone>();
                for (int i = 0; i < def.criticalZoneRules.Length; i++)
                {
                    var rule = def.criticalZoneRules[i];
                    Transform child = FindDeepChild(transform, rule.childColliderObjectName);
                    Collider col = child != null ? child.GetComponent<Collider>() : null;
                    if (col == null) continue;

                    zones.Add(new CriticalBodyZone
                    {
                        zoneName = rule.zoneName,
                        partType = rule.partType,
                        zoneCollider = col,
                        zoneMaxHp = rule.zoneMaxHp,
                        zoneCurrentHp = rule.zoneMaxHp,
                        stateOnDestroyed = rule.debuffOnDestroyed
                    });
                }
                anatomy.criticalZones = zones.ToArray();
            }
        }

        // Modifie dynamiquement la masse pendant la compétence de Charge (ex: Rhino 4t -> 20t)
        public void SetChargeMassActive(bool isCharging)
        {
            if (_rb != null && creatureDefinition != null)
                _rb.mass = isCharging ? creatureDefinition.chargeSkillMassKg : creatureDefinition.baseMassKg;
        }

        // Calcule les dégâts après blindage directionnel (Frontal, Side, Up, Down, Full)
        public float EvaluateDirectionalArmor(float rawDamage, Vector3 shotDirection)
        {
            if (creatureDefinition == null || creatureDefinition.armorZone == ArmorCoverageZone.None)
                return rawDamage;

            Vector3 incoming = -shotDirection.normalized;
            bool protectedHit = false;

            switch (creatureDefinition.armorZone)
            {
                case ArmorCoverageZone.Full: protectedHit = true; break;
                case ArmorCoverageZone.Frontal: protectedHit = Vector3.Dot(transform.forward, incoming) > 0.45f; break;
                case ArmorCoverageZone.Side: protectedHit = Mathf.Abs(Vector3.Dot(transform.right, incoming)) > 0.55f; break;
                case ArmorCoverageZone.Up: protectedHit = Vector3.Dot(transform.up, incoming) > 0.50f; break;
                case ArmorCoverageZone.Down: protectedHit = Vector3.Dot(-transform.up, incoming) > 0.50f; break;
            }

            return protectedHit ? rawDamage * (1f - creatureDefinition.armorReductionRate) : rawDamage;
        }

        private Transform FindDeepChild(Transform parent, string targetName)
        {
            foreach (Transform c in parent)
            {
                if (c.name == targetName) return c;
                Transform found = FindDeepChild(c, targetName);
                if (found != null) return found;
            }
            return null;
        }
    }
}