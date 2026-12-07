using UnityEngine;

namespace SamsaraShift.Data
{
    public enum ClassSkillBehaviorType
    {
        None,
        MedevacStabilizeAndHeal,   // Medic & SEAL Éclaireur/Soin
        BinocularsReconSpot,       // Jumelles repérage DCA / Objectifs
        SquadTacticalOrders,       // Sergent / Chef SEAL / Colonel / Général
        Jetpack,                   // Jetpack individuel (ex. Gardes du Général)
        TacticalHoverSkiff500m,    // Plateforme drone type Flyboard (500m max, saut tactique ou repli AP <= 500m)
        DeployableTurretOrMine,    // Sapeur / Mitrailleur
        HeavyArtilleryOrOrbital,   // Colonel (Artillerie) / Amiral (Frappe orbitale)
        VehicleDriverMastery,      // Pilotes Chars / Méchas / Avions / Corbillards
        PenalRedemptionAura        // Classes Pénitentiaires / Masqués
    }

    [CreateAssetMenu(fileName = "Skill_New", menuName = "SamsaraShift/Tables/3. Compétence (ClassSkillDefinition)")]
    public class ClassSkillDefinitionSO : ScriptableObject
    {
        [Header("Identité de la Compétence")]
        public string skillId = "SKL_MEDEVAC";
        public string skillName = "Stabilisation MEDEVAC";
        [TextArea(2, 3)] public string description = "Stabilise un soldat critique (20s -> 10s) et appelle l'évacuation.";

        [Header("Paramètres d'Exécution")]
        public ClassSkillBehaviorType behaviorType = ClassSkillBehaviorType.MedevacStabilizeAndHeal;
        public float cooldownSeconds = 15f;
        public float durationSeconds = 5f;
        public float rangeMeters = 3.0f;
        public float powerValue = 50f;
    }
}