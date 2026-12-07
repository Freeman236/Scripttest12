using UnityEditor;
using SamsaraShift.Data;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.EditorTools
{
    public static class SamsaraSwarmRecipesPopulator
    {
        public static void PopulateMap1Recipes(
            PlanetSwarmCatalogSO cat, string dataRoot,
            SwarmCreatureDefinitionSO drone, SwarmCreatureDefinitionSO spitter, SwarmCreatureDefinitionSO alpha,
            SwarmCreatureDefinitionSO shield, SwarmCreatureDefinitionSO charger, SwarmCreatureDefinitionSO stalker,
            SwarmCreatureDefinitionSO flying, SwarmCreatureDefinitionSO flamer, SwarmCreatureDefinitionSO artillery,
            SwarmCreatureDefinitionSO rhino)
        {
            CreateRecipe(cat, dataRoot, "RCP_01_DayPatrol", "Patrouille Mixte de Jour", SwarmCompositionRole.DayPatrolGroup,
                TacticalFormationPreset.ShieldWallPhalanx, GroupCombatStance.AggressiveAssault,
                new[] { Entry(alpha, 1, 1), Entry(shield, 2, 3), Entry(drone, 5, 8), Entry(spitter, 2, 3) });

            CreateRecipe(cat, dataRoot, "RCP_02_NightAssault", "Nuée d'Assaut Nocturne", SwarmCompositionRole.NightAssaultGroup,
                TacticalFormationPreset.DoubleEnvelopmentCrescent, GroupCombatStance.AggressiveAssault,
                new[] { Entry(alpha, 1, 2), Entry(shield, 3, 4), Entry(drone, 10, 14), Entry(charger, 3, 5), Entry(flamer, 1, 2), Entry(spitter, 3, 4) });

            CreateRecipe(cat, dataRoot, "RCP_03_DayTracker", "Traqueur Solitaire de Jour", SwarmCompositionRole.SoloDayTracker,
                TacticalFormationPreset.SwarmCloud, GroupCombatStance.AmbushWait,
                new[] { Entry(stalker, 1, 1) });

            CreateRecipe(cat, dataRoot, "RCP_04_NightBehemoth", "Béhémoth Rhino Nocturne", SwarmCompositionRole.SoloNightBehemoth,
                TacticalFormationPreset.CavalryWedge, GroupCombatStance.AggressiveAssault,
                new[] { Entry(rhino, 1, 1), Entry(charger, 2, 3) });

            CreateRecipe(cat, dataRoot, "RCP_05_DayAmbushFlyer", "Frelon Embusqué Canopée", SwarmCompositionRole.DayAmbushFlyer,
                TacticalFormationPreset.SwarmCloud, GroupCombatStance.AmbushWait,
                new[] { Entry(flying, 1, 1) });

            CreateRecipe(cat, dataRoot, "RCP_06_NightAirRaid", "Escadrille Nocturne", SwarmCompositionRole.NightAirRaidSquad,
                TacticalFormationPreset.SkirmisherLooseScreen, GroupCombatStance.SkirmisherMongol,
                new[] { Entry(flying, 4, 6) });

            CreateRecipe(cat, dataRoot, "RCP_07_RearOffensiveFlyer", "Harceleur Aérien Arrière", SwarmCompositionRole.OffensiveRearFlyer,
                TacticalFormationPreset.SkirmisherLooseScreen, GroupCombatStance.AggressiveAssault,
                new[] { Entry(flying, 2, 4), Entry(artillery, 0, 1) });
        }

        private static void CreateRecipe(
            PlanetSwarmCatalogSO cat, string root, string id, string title, SwarmCompositionRole role,
            TacticalFormationPreset form, GroupCombatStance stance, SwarmRecipeMemberEntry[] members)
        {
            var r = SamsaraTablesGenerator.LoadOrCreateAsset<SwarmWaveRecipeSO>($"{root}/Recipes/{id}.asset");
            r.recipeId = id; r.recipeName = title; r.strategicRole = role;
            r.formationPreset = form; r.combatStance = stance; r.members = members;
            EditorUtility.SetDirty(r);
            cat.waveRecipes.Add(r);
        }

        private static SwarmRecipeMemberEntry Entry(SwarmCreatureDefinitionSO mob, int min, int max) =>
            new SwarmRecipeMemberEntry { creatureDef = mob, minCount = min, maxCount = max };
    }
}