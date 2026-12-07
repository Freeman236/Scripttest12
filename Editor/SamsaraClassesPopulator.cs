using System.Collections.Generic;
using UnityEditor;
using SamsaraShift.Data;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.EditorTools
{
    public static class SamsaraClassesPopulator
    {
        public static void PopulateAll31Classes(
            GameMasterDatabaseSO db,
            ArmorDefinitionSO armStd, ArmorDefinitionSO armHeavy, ArmorDefinitionSO armSeal,
            WeaponDefinitionSO wpnRifle, WeaponDefinitionSO wpnSniper, WeaponDefinitionSO wpnLmg, WeaponDefinitionSO wpnShotgun,
            ClassSkillDefinitionSO sklMedevac, ClassSkillDefinitionSO sklBinoc, ClassSkillDefinitionSO sklOrders,
            ClassSkillDefinitionSO sklJetpack, ClassSkillDefinitionSO sklSkiff, ClassSkillDefinitionSO sklTurret,
            ClassSkillDefinitionSO sklDriver, ClassSkillDefinitionSO sklOrbital)
        {
            SoldierClassDefinition[] catalog = ClassHierarchyAndKarmaTable.OfficialClassCatalog;
            for (int i = 0; i < catalog.Length; i++)
            {
                SoldierClassDefinition src = catalog[i];
                string assetPath = $"Assets/_Project/Data/Classes/Class_{(int)src.classId + 1:00}_{src.classId}.asset";
                CharacterClassDefinitionSO c = SamsaraTablesGenerator.LoadOrCreateAsset<CharacterClassDefinitionSO>(assetPath);

                c.classId = src.classId;
                c.displayName = src.classId.ToString();
                c.armyBranch = src.armyBranch;
                c.requiredLevel = src.requiredLevel;
                c.isSquadOrVehicleLeader = src.isSquadOrVehicleLeader;

                string n = src.classId.ToString();
                bool isSeal = n.Contains("Seal");
                bool isPilot = n.StartsWith("Pilote");
                bool isGunner = n.StartsWith("Gunner");
                bool isStar = src.requiredLevel == ClassAccessLevel.StarCommand;

                c.isEliteTroop = isSeal || isStar || n == "GardeDuGeneral" || n == "Colonel";
                c.karmaWeightMultiplier = isStar ? 3.0f : (c.isEliteTroop ? 1.5f : 1.0f);

                // Armure & PV
                c.defaultArmor = isSeal ? armSeal : ((n == "GardeDuGeneral" || n == "MitrailleurLourd") ? armHeavy : armStd);
                c.baseMaxHealth = n == "GardeDuGeneral" ? 160f : (isSeal ? 125f : 100f);
                c.walkSpeed = isSeal ? 6.2f : 5.5f;
                c.sprintSpeed = isSeal ? 10.2f : 9.0f;
                c.baseSoldierSpreadDeg = n.Contains("Sniper") ? 0.35f : (isSeal ? 0.75f : 1.2f);

                // Arme Principale
                if (n.Contains("Sniper")) c.primaryWeapon = wpnSniper;
                else if (n == "MitrailleurLourd") c.primaryWeapon = wpnLmg;
                else if (n.Contains("Sapeur") || isPilot || isGunner) c.primaryWeapon = wpnShotgun;
                else c.primaryWeapon = wpnRifle;

                // Compétences de la classe
                List<ClassSkillDefinitionSO> skills = new List<ClassSkillDefinitionSO>();
                if (src.hasObjectiveBinoculars) skills.Add(sklBinoc);
                if (src.isSquadOrVehicleLeader && !isPilot) skills.Add(sklOrders);
                if (n.Contains("Medic")) skills.Add(sklMedevac);
                if (n == "GardeDuGeneral") skills.Add(sklJetpack);
                if (n.Contains("Sapeur")) skills.Add(sklTurret);
                if (isPilot) skills.Add(sklDriver);
                if (isStar || n == "Colonel") skills.Add(sklOrbital);
                if (src.armyBranch == ArmyBranch.Infanterie && !isStar && n != "GardeDuGeneral") skills.Add(sklSkiff);

                c.classSkills = skills.ToArray();
                EditorUtility.SetDirty(c);
                db.characterClasses.Add(c);
            }
        }
    }
}