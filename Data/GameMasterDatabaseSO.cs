using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "GameMasterDatabase", menuName = "SamsaraShift/Tables/0. Base Maîtresse (GameMasterDatabase)")]
    public class GameMasterDatabaseSO : ScriptableObject
    {
        [Header("Tables de Référence Complètes")]
        public List<ArmorDefinitionSO> armors = new List<ArmorDefinitionSO>();
        public List<WeaponAddonDefinitionSO> weaponAddons = new List<WeaponAddonDefinitionSO>();
        public List<WeaponDefinitionSO> weapons = new List<WeaponDefinitionSO>();
        public List<ClassSkillDefinitionSO> classSkills = new List<ClassSkillDefinitionSO>();
        public List<CharacterClassDefinitionSO> characterClasses = new List<CharacterClassDefinitionSO>();

        public CharacterClassDefinitionSO GetClassDefinition(OfficialSoldierClassId id)
        {
            for (int i = 0; i < characterClasses.Count; i++)
                if (characterClasses[i] != null && characterClasses[i].classId == id)
                    return characterClasses[i];
            return null;
        }
    }
}