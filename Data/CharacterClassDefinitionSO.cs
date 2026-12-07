using UnityEngine;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "Class_New", menuName = "SamsaraShift/Tables/5. Classe Soldat (CharacterClassDefinition)")]
    public class CharacterClassDefinitionSO : ScriptableObject
    {
        [Header("Identité & Hiérarchie Officielle")]
        public OfficialSoldierClassId classId = OfficialSoldierClassId.Fusilier;
        public string displayName = "Fusilier Standard";
        public ArmyBranch armyBranch = ArmyBranch.Infanterie;
        public ClassAccessLevel requiredLevel = ClassAccessLevel.Level1;
        public bool isSquadOrVehicleLeader = false;
        public bool isEliteTroop = false;
        public bool isPenalRedemptionClass = false;

        [Header("Modèle 3D & Apparence (Assets/_Project/Prefabs/Units)")]
        public GameObject unitPrefab;
        public Material uniformMaterialOverride;

        [Header("Attributs Physiques & Précision")]
        public float baseMaxHealth = 100f;
        public float walkSpeed = 5.5f;
        public float sprintSpeed = 9.0f;
        public float baseSoldierSpreadDeg = 1.2f;
        public float crouchStabilityMultiplier = 0.55f;
        public float baseGearWeightKg = 8f;

        [Header("Équipement & Compétences (Clés Étrangères)")]
        public ArmorDefinitionSO defaultArmor;
        public WeaponDefinitionSO primaryWeapon;
        public WeaponDefinitionSO secondaryWeapon;
        public WeaponAddonDefinitionSO[] defaultPrimaryAddons;
        public ClassSkillDefinitionSO[] classSkills;

        [Header("Impact Karma & Réputation")]
        [Tooltip("Ex: 1.0 pour un soldat, 1.5 pour un Officier/SEAL, 3.0 pour Général/Amiral")]
        public float karmaWeightMultiplier = 1.0f;
    }
}