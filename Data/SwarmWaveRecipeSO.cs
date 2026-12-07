using System;
using UnityEngine;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Data
{
    [Serializable]
    public class SwarmRecipeMemberEntry
    {
        public SwarmCreatureDefinitionSO creatureDef;
        public int minCount = 1;
        public int maxCount = 4;
    }

    [CreateAssetMenu(fileName = "Recipe_New", menuName = "SamsaraShift/Tables Mobs/2. Recette Groupe Hive (SwarmWaveRecipe)")]
    public class SwarmWaveRecipeSO : ScriptableObject
    {
        [Header("Identité & Rôle Tactique du Groupe")]
        public string recipeId = "RCP_DAY_PATROL";
        public string recipeName = "Patrouille Mixte de Jour";
        public SwarmCompositionRole strategicRole = SwarmCompositionRole.DayPatrolGroup;

        [Header("Formation & Attitude Total War")]
        public TacticalFormationPreset formationPreset = TacticalFormationPreset.ShieldWallPhalanx;
        public GroupCombatStance combatStance = GroupCombatStance.AggressiveAssault;

        [Header("Composition des Espèces du Groupe")]
        public SwarmRecipeMemberEntry[] members;
    }
}