using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;
using SamsaraShift.Gameplay.Swarm;

namespace SpaceConvoyWar.Data
{
    [Serializable]
    public class HumanRoleVisualEntry
    {
        public SoldierRoleId role;
        public GameObject prefab;
    }

    [Serializable]
    public class SwarmCreatureVisualEntry
    {
        public CreatureSpecies species;
        public HierarchyRank rank;
        public GameObject prefab;
    }

    [CreateAssetMenu(fileName = "UnitVisualRegistryTable", menuName = "SpaceConvoyWar/Unit Visual Registry Table")]
    public class UnitVisualRegistryTable : ScriptableObject
    {
        [Header("Table des Skins / Prefabs Humains & Véhicules")]
        public GameObject defaultSoldierPrefab;
        public GameObject defaultSquadLeaderPrefab;
        public GameObject defaultMedicPrefab;
        public List<HumanRoleVisualEntry> rolePrefabs = new List<HumanRoleVisualEntry>();

        [Header("Table des Skins / Prefabs Essaim")]
        public GameObject defaultBugPrefab;
        public List<SwarmCreatureVisualEntry> creaturePrefabs = new List<SwarmCreatureVisualEntry>();

        public GameObject GetHumanPrefab(SoldierRoleId role)
        {
            for (int i = 0; i < rolePrefabs.Count; i++)
                if (rolePrefabs[i].role == role && rolePrefabs[i].prefab != null)
                    return rolePrefabs[i].prefab;

            if (role == SoldierRoleId.SquadMedic && defaultMedicPrefab != null) return defaultMedicPrefab;
            if ((role == SoldierRoleId.SquadSergeant || role == SoldierRoleId.OutpostCaptain || role == SoldierRoleId.Colonel) && defaultSquadLeaderPrefab != null)
                return defaultSquadLeaderPrefab;
            return defaultSoldierPrefab;
        }

        public GameObject GetBugPrefab(CreatureSpecies species, HierarchyRank rank)
        {
            for (int i = 0; i < creaturePrefabs.Count; i++)
                if (creaturePrefabs[i].species == species && creaturePrefabs[i].rank == rank && creaturePrefabs[i].prefab != null)
                    return creaturePrefabs[i].prefab;

            for (int i = 0; i < creaturePrefabs.Count; i++)
                if (creaturePrefabs[i].species == species && creaturePrefabs[i].prefab != null)
                    return creaturePrefabs[i].prefab;

            return defaultBugPrefab;
        }
    }
}