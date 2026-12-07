using System.IO;
using UnityEditor;
using UnityEngine;
using SamsaraShift.Data;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.EditorTools
{
    public static class SamsaraTablesGenerator
    {
        private const string RootPath = "Assets/_Project/Data";

        [MenuItem("SamsaraShift/Générer Toutes les Tables (31 Classes + Équipements)")]
        public static void GenerateAllTables()
        {
            EnsureFolder(RootPath);
            EnsureFolder(RootPath + "/Armors");
            EnsureFolder(RootPath + "/Addons");
            EnsureFolder(RootPath + "/Weapons");
            EnsureFolder(RootPath + "/Skills");
            EnsureFolder(RootPath + "/Classes");

            GameMasterDatabaseSO db = LoadOrCreateAsset<GameMasterDatabaseSO>(RootPath + "/GameMasterDatabase.asset");
            db.armors.Clear(); db.weaponAddons.Clear(); db.weapons.Clear(); db.classSkills.Clear(); db.characterClasses.Clear();

            // 1. Armures de base
            ArmorDefinitionSO armPenal = CreateArmor("ARM_PENAL", "Tenue Pénitentiaire Masquée", 1, 0f, 0.05f, 3f);
            ArmorDefinitionSO armStd = CreateArmor("ARM_INF_STD", "Armure Infanterie Standard", 1, 15f, 0.20f, 8f);
            ArmorDefinitionSO armHeavy = CreateArmor("ARM_HEAVY", "Cuirasse Lourde / Garde", 2, 45f, 0.35f, 14f);
            ArmorDefinitionSO armSeal = CreateArmor("ARM_SEAL", "Combinaison Furtive SEAL", 2, 30f, 0.28f, 6f);
            db.armors.AddRange(new[] { armPenal, armStd, armHeavy, armSeal });

            // 2. Addons & Armes de base
            WeaponAddonDefinitionSO addReflex = CreateAddon("ADD_REFLEX", "Viseur Réflexe", WeaponAddonType.ReflexSight, 1f, 10f, 0, 0.3f);
            WeaponAddonDefinitionSO addScope = CreateAddon("ADD_SCOPE", "Lunette Longue Portée", WeaponAddonType.LongRangeScope, 1.05f, 25f, 0, 0.6f);
            WeaponAddonDefinitionSO addHeavyBrl = CreateAddon("ADD_HVY_BRL", "Canon Lourd", WeaponAddonType.HeavyBarrel, 1.08f, 5f, 0, 0.8f);
            db.weaponAddons.AddRange(new[] { addReflex, addScope, addHeavyBrl });

            WeaponDefinitionSO wpnRifle = CreateWeapon("WPN_RIFLE", "Fusil d'Assaut Standard", PrimaryWeaponId.AssaultRifleStandard, 35f, 8f, 30, 120f, 4f, new[] { addReflex, addHeavyBrl });
            WeaponDefinitionSO wpnSniper = CreateWeapon("WPN_SNIPER", "Fusil de Précision SF", PrimaryWeaponId.MarksmanRifle, 95f, 1.6f, 10, 320f, 5.5f, new[] { addScope });
            WeaponDefinitionSO wpnLmg = CreateWeapon("WPN_LMG", "Mitrailleuse Lourde", PrimaryWeaponId.LightMachineGun, 28f, 12f, 80, 140f, 8.5f, new[] { addHeavyBrl });
            WeaponDefinitionSO wpnShotgun = CreateWeapon("WPN_SHOTGUN", "Fusil à Pompe Tactique", PrimaryWeaponId.TacticalShotgun, 85f, 1.4f, 8, 35f, 4.2f, new[] { addReflex });
            db.weapons.AddRange(new[] { wpnRifle, wpnSniper, wpnLmg, wpnShotgun });

            // 3. Compétences
            ClassSkillDefinitionSO sklMedevac = CreateSkill("SKL_MEDEVAC", "Stabilisation MEDEVAC", ClassSkillBehaviorType.MedevacStabilizeAndHeal, 10f, 3f);
            ClassSkillDefinitionSO sklBinoc = CreateSkill("SKL_BINOC", "Jumelles Recon DCA", ClassSkillBehaviorType.BinocularsReconSpot, 5f, 1200f);
            ClassSkillDefinitionSO sklOrders = CreateSkill("SKL_ORDERS", "Ordres Tactiques Escouade", ClassSkillBehaviorType.SquadTacticalOrders, 2f, 80f);
            ClassSkillDefinitionSO sklJetpack = CreateSkill("SKL_JETPACK", "Jetpack Garde Général", ClassSkillBehaviorType.Jetpack, 90f, 2000f);
            ClassSkillDefinitionSO sklSkiff = CreateSkill("SKL_SKIFF", "Hover-Skiff Tactique (500m)", ClassSkillBehaviorType.TacticalHoverSkiff500m, 110f, 500f);
            ClassSkillDefinitionSO sklTurret = CreateSkill("SKL_TURRET", "Déploiement Tourelle/Mine", ClassSkillBehaviorType.DeployableTurretOrMine, 45f, 4f);
            ClassSkillDefinitionSO sklDriver = CreateSkill("SKL_DRIVER", "Maîtrise Pilotage", ClassSkillBehaviorType.VehicleDriverMastery, 0f, 0f);
            ClassSkillDefinitionSO sklOrbital = CreateSkill("SKL_ORBITAL", "Frappe Lourde / Orbitale", ClassSkillBehaviorType.HeavyArtilleryOrOrbital, 600f, 1500f);
            db.classSkills.AddRange(new[] { sklMedevac, sklBinoc, sklOrders, sklJetpack, sklSkiff, sklTurret, sklDriver, sklOrbital });

            SamsaraClassesPopulator.PopulateAll31Classes(db, armStd, armHeavy, armSeal, wpnRifle, wpnSniper, wpnLmg, wpnShotgun,
                sklMedevac, sklBinoc, sklOrders, sklJetpack, sklSkiff, sklTurret, sklDriver, sklOrbital);

            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SamsaraShift] Base Maîtresse + 31 fiches de classes générées avec succès dans " + RootPath + " !");
        }

        private static ArmorDefinitionSO CreateArmor(string id, string n, int tier, float hp, float red, float kg)
        {
            var a = LoadOrCreateAsset<ArmorDefinitionSO>($"{RootPath}/Armors/{id}.asset");
            a.armorId = id; a.armorName = n; a.armorTier = tier; a.bonusMaxHealth = hp; a.damageReductionPercent = red; a.weightKg = kg;
            EditorUtility.SetDirty(a); return a;
        }

        private static WeaponAddonDefinitionSO CreateAddon(string id, string n, WeaponAddonType t, float dmg, float acc, int mag, float kg)
        {
            var a = LoadOrCreateAsset<WeaponAddonDefinitionSO>($"{RootPath}/Addons/{id}.asset");
            a.addonId = id; a.addonName = n; a.addonType = t; a.damageMultiplier = dmg; a.accuracyBonusPercent = acc; a.bonusMagazineRounds = mag; a.extraWeightKg = kg;
            EditorUtility.SetDirty(a); return a;
        }

        private static WeaponDefinitionSO CreateWeapon(string id, string n, PrimaryWeaponId wid, float dmg, float rof, int mag, float rng, float kg, WeaponAddonDefinitionSO[] addons)
        {
            var w = LoadOrCreateAsset<WeaponDefinitionSO>($"{RootPath}/Weapons/{id}.asset");
            w.weaponId = wid; w.weaponName = n; w.baseDamage = dmg; w.baseFireRate = rof; w.baseMagazineSize = mag; w.effectiveRange = rng; w.weightKg = kg; w.compatibleAddons = addons;
            EditorUtility.SetDirty(w); return w;
        }

        private static ClassSkillDefinitionSO CreateSkill(string id, string n, ClassSkillBehaviorType b, float cd, float rng)
        {
            var s = LoadOrCreateAsset<ClassSkillDefinitionSO>($"{RootPath}/Skills/{id}.asset");
            s.skillId = id; s.skillName = n; s.behaviorType = b; s.cooldownSeconds = cd; s.rangeMeters = rng;
            EditorUtility.SetDirty(s); return s;
        }

        public static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) { asset = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(asset, path); }
            return asset;
        }

        private static void EnsureFolder(string path) { if (!AssetDatabase.IsValidFolder(path)) Directory.CreateDirectory(path); }
    }
}