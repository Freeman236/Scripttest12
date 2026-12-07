using System.IO;
using UnityEditor;
using UnityEngine;
using SamsaraShift.Data;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.EditorTools
{
    public static class SamsaraSwarmGenerator
    {
        private const string DataRoot = "Assets/_Project/Data/Swarm_Map1";
        private const string PrefabRoot = "Assets/_Project/Prefabs/Creatures/Map_1";

        [MenuItem("SamsaraShift/Générer Tables Essaim Map_1 (13 Mobs + Recettes Hive)")]
        public static void GenerateMap1SwarmTables()
        {
            if (!AssetDatabase.IsValidFolder(DataRoot)) Directory.CreateDirectory(DataRoot);
            if (!AssetDatabase.IsValidFolder(DataRoot + "/Creatures")) Directory.CreateDirectory(DataRoot + "/Creatures");
            if (!AssetDatabase.IsValidFolder(DataRoot + "/Recipes")) Directory.CreateDirectory(DataRoot + "/Recipes");

            PlanetSwarmCatalogSO cat = SamsaraTablesGenerator.LoadOrCreateAsset<PlanetSwarmCatalogSO>(DataRoot + "/PlanetSwarmCatalog_Map1.asset");
            cat.planetCreatures.Clear();
            cat.waveRecipes.Clear();

            var drone = CreateMob(cat, "MOB_01_Drone", "Swarm_Drone", "Araignée Drone", CreatureSpecies.Skitterer, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, FormationSlotRole.Ligne1, 80f, 85f, 6.2f, ArmorCoverageZone.None, 0f, 14f, 2.2f, false, CreatureSpecialAbility.None);
            var spitter = CreateMob(cat, "MOB_02_Spitter", "Swarm_Spitter", "Araignée Cracheuse", CreatureSpecies.Spitter, HierarchyRank.Drone, TacticalDoctrine.ArtillerySupport, FormationSlotRole.Tireur1, 45f, 80f, 5.2f, ArmorCoverageZone.None, 0f, 18f, 38f, true, CreatureSpecialAbility.AcidAreaBarrage);
            var alpha = CreateMob(cat, "MOB_03_Alpha", "Swarm_Alpha", "Femelle Alpha", CreatureSpecies.Skitterer, HierarchyRank.AlphaFemale, TacticalDoctrine.PackSwarm, FormationSlotRole.Chef, 180f, 240f, 6.8f, ArmorCoverageZone.Up, 0.45f, 24f, 2.5f, false, CreatureSpecialAbility.None);
            var shield = CreateMob(cat, "MOB_04_Shield", "Swarm_Shield", "Bastion Porte-Bouclier", CreatureSpecies.ShieldBearer, HierarchyRank.Drone, TacticalDoctrine.FrontlineBulwark, FormationSlotRole.LigneDef, 350f, 320f, 4.2f, ArmorCoverageZone.Frontal, 0.85f, 20f, 2.5f, false, CreatureSpecialAbility.FrontalBulwarkShield);
            var charger = CreateMob(cat, "MOB_05_Charger", "Swarm_Charger", "Reptisect Chargeur", CreatureSpecies.Skitterer, HierarchyRank.Elite, TacticalDoctrine.PackSwarm, FormationSlotRole.Ligne1, 140f, 150f, 8.5f, ArmorCoverageZone.Side, 0.50f, 26f, 2.6f, false, CreatureSpecialAbility.None);
            var stalker = CreateMob(cat, "MOB_06_Stalker", "Swarm_Stalker", "Traqueur 3 Pattes", CreatureSpecies.Stalker, HierarchyRank.Elite, TacticalDoctrine.SoloAmbushHunter, FormationSlotRole.Solo1, 150f, 160f, 8.0f, ArmorCoverageZone.None, 0f, 28f, 3.2f, false, CreatureSpecialAbility.LeapAndGrabToCave, true);
            var flying = CreateMob(cat, "MOB_07_Flying", "Swarm_Flying", "Frelon Nocturne", CreatureSpecies.Shrieker, HierarchyRank.Drone, TacticalDoctrine.SoloAmbushHunter, FormationSlotRole.Volant1, 45f, 75f, 11.0f, ArmorCoverageZone.None, 0f, 18f, 14f, true, CreatureSpecialAbility.LeapAndGrabToCave, true);
            var worms = CreateMob(cat, "MOB_08_Worms", "Swarm_Worms", "Ver Nécrophage", CreatureSpecies.BroodLeech, HierarchyRank.Drone, TacticalDoctrine.CorpseScavenger, FormationSlotRole.Solo2, 20f, 45f, 7.2f, ArmorCoverageZone.None, 0f, 10f, 1.5f, false, CreatureSpecialAbility.None, true);
            var flamer = CreateMob(cat, "MOB_09_Flamer", "Swarm_Flamer", "Dragon Pyrophage", CreatureSpecies.FlameAnt, HierarchyRank.Elite, TacticalDoctrine.PackSwarm, FormationSlotRole.Ligne2, 600f, 450f, 4.8f, ArmorCoverageZone.Frontal, 0.60f, 32f, 7.5f, true, CreatureSpecialAbility.FlamethrowerBurst);
            var artillery = CreateMob(cat, "MOB_10_Artillery", "Swarm_Artillery", "Dragon Artillerie DCA", CreatureSpecies.HeavyArtillery, HierarchyRank.Elite, TacticalDoctrine.ArtillerySupport, FormationSlotRole.Tireur2, 900f, 750f, 2.5f, ArmorCoverageZone.Up, 0.70f, 55f, 75f, true, CreatureSpecialAbility.AcidAreaBarrage);
            var rhino = CreateMob(cat, "MOB_11_Rhino", "Swarm_Rhino", "Béhémoth Rhino", CreatureSpecies.Behemoth, HierarchyRank.Elite, TacticalDoctrine.SoloAmbushHunter, FormationSlotRole.Ligne1, 4000f, 1800f, 6.5f, ArmorCoverageZone.Frontal, 0.80f, 75f, 3.8f, false, CreatureSpecialAbility.None, true);
            rhino.chargeSkillMassKg = 20000f;
            var guard = CreateMob(cat, "MOB_12_Guard", "Swarm_Guard", "Garde Royal Mante", CreatureSpecies.ShieldBearer, HierarchyRank.RoyalGuard, TacticalDoctrine.SoloAmbushHunter, FormationSlotRole.LigneDef, 220f, 650f, 7.5f, ArmorCoverageZone.Full, 0.55f, 45f, 3.2f, false, CreatureSpecialAbility.FrontalBulwarkShield, true);
            var queen = CreateMob(cat, "MOB_13_Queen", "Swarm_Queen", "Reine de l'Essaim", CreatureSpecies.Behemoth, HierarchyRank.BroodQueen, TacticalDoctrine.SoloAmbushHunter, FormationSlotRole.Chef, 2000f, 5000f, 3.8f, ArmorCoverageZone.Full, 0.65f, 95f, 5.0f, false, CreatureSpecialAbility.AcidAreaBarrage, true);

            EditorUtility.SetDirty(rhino);
            SamsaraSwarmRecipesPopulator.PopulateMap1Recipes(cat, DataRoot, drone, spitter, alpha, shield, charger, stalker, flying, flamer, artillery, rhino);

            EditorUtility.SetDirty(cat);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SamsaraShift] Tables Essaim Map_1 (13 créatures + 7 recettes Hive) générées dans " + DataRoot + " !");
        }

        private static SwarmCreatureDefinitionSO CreateMob(
            PlanetSwarmCatalogSO cat, string id, string prefabName, string title,
            CreatureSpecies sp, HierarchyRank rk, TacticalDoctrine doc, FormationSlotRole slot,
            float mass, float hp, float spd, ArmorCoverageZone armZone, float armRate,
            float dmg, float rng, bool ranged, CreatureSpecialAbility ab, bool solo = false)
        {
            var m = SamsaraTablesGenerator.LoadOrCreateAsset<SwarmCreatureDefinitionSO>($"{DataRoot}/Creatures/{id}.asset");
            m.creatureId = id; m.displayName = title; m.species = sp; m.rank = rk; m.doctrine = doc;
            m.defaultSlotRole = slot; m.baseMassKg = mass; m.chargeSkillMassKg = mass;
            m.maxHealth = hp; m.moveSpeed = spd; m.armorZone = armZone; m.armorReductionRate = armRate;
            m.specialAbility = ab; m.isSoloRouteUnit = solo;
            m.primaryAttack = new CreatureAttackProfile { attackName = "Attaque", enabled = true, isRanged = ranged, damage = dmg, range = rng, cooldown = ranged ? 2.4f : 1.2f };
            m.creaturePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}/{prefabName}.prefab");
            EditorUtility.SetDirty(m);
            cat.planetCreatures.Add(m);
            return m;
        }
    }
}