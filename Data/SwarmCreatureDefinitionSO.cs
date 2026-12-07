using System;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Data
{
    public enum ArmorCoverageZone
    {
        None,       // Aucune carapace spéciale
        Frontal,    // Bouclier avant (Porte-Bouclier, Rhino)
        Side,       // Blindage latéral (flancs gauche/droite)
        Up,         // Carapace dorsale (anti-aérien / plongée)
        Down,       // Blindage ventral (anti-mines / sol)
        Full        // Carapace intégrale (Reine, Garde Royal)
    }

    [Serializable]
    public class CreatureCriticalZoneRule
    {
        public string zoneName = "Yeux";
        public CreatureCriticalPartType partType = CreatureCriticalPartType.Eyes;
        [Tooltip("Nom exact du GameObject enfant portant le Collider sur le Prefab")]
        public string childColliderObjectName = "WeakPoint_Eyes";
        public int zoneMaxHp = 180;
        public float directHitDamageMultiplier = 2.5f;
        public CreatureSpecialDebuffState debuffOnDestroyed = CreatureSpecialDebuffState.BlindedPillbugRoll;
    }

    [CreateAssetMenu(fileName = "Creature_New", menuName = "SamsaraShift/Tables Mobs/1. Créature Essaim (SwarmCreatureDefinition)")]
    public class SwarmCreatureDefinitionSO : ScriptableObject
    {
        [Header("Identité & Classification")]
        public string creatureId = "MOB_DRONE";
        public string displayName = "Araignée Drone";
        public CreatureSpecies species = CreatureSpecies.Skitterer;
        public HierarchyRank rank = HierarchyRank.Drone;
        public TacticalDoctrine doctrine = TacticalDoctrine.PackSwarm;
        public TargetPreference targetPreference = TargetPreference.ClosestThreat;
        public FormationSlotRole defaultSlotRole = FormationSlotRole.Ligne1;
        public bool isSoloRouteUnit = false;

        [Header("Modèle 3D & Physique (Assets/_Project/Prefabs/Creatures)")]
        public GameObject creaturePrefab;
        public Material skinMaterialOverride;
        public float baseMassKg = 80f;
        public float chargeSkillMassKg = 80f;

        [Header("Statistiques Vitales & Blindage Directionnel")]
        public float maxHealth = 90f;
        public float moveSpeed = 6.0f;
        public ArmorCoverageZone armorZone = ArmorCoverageZone.None;
        [Range(0f, 0.95f)] public float armorReductionRate = 0.85f;
        public int karmaRewardOnKill = 3;

        [Header("Attaques & Capacité Spéciale")]
        public CreatureAttackProfile primaryAttack = new CreatureAttackProfile();
        public CreatureAttackProfile secondaryAttack = new CreatureAttackProfile { enabled = false };
        public CreatureSpecialAbility specialAbility = CreatureSpecialAbility.None;
        public float abilityCooldown = 12f;

        [Header("Zones Critiques Anatomiques (Optionnel)")]
        public CreatureCriticalZoneRule[] criticalZoneRules;
    }

}