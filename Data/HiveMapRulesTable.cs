using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceConvoyWar.Core
{
    public enum HiveEventType
    {
        Normal = 0,
        SpawningDefect = 1, // Défaut de ponte (1 seule caste exclusive en formation cavalerie toute la journée)
        Frenzy = 2          // Frénésie (rythme + taille augmentés pour groupes, rythme pour solos)
    }

    public enum SwarmFormationType
    {
        Scattered = 0,
        CavalryArrowheadWedge = 1 // Pointe de flèche de cavalerie (32 créatures)
    }

    [Serializable]
    public class HiveSpecialEventProfile
    {
        public string eventName;
        public HiveEventType eventType;
        [Range(0f, 1f)] public float dailyTriggerProbability = 0.15f;

        [Header("Paramètres Défaut de Ponte")]
        public GameObject exclusiveCreaturePrefab; // Ex: Coureur Cavalier Charger
        public int waveGroupSize = 32;
        public SwarmFormationType formation = SwarmFormationType.CavalryArrowheadWedge;
        public float spawnIntervalGameHours = 1.0f; // Toutes les heures sur tous les chemins
        public float leapAttackRangeMeters = 10f;   // Saut d'attaque court (10m)

        [Header("Paramètres Frénésie")]
        public float groupSpawnRateMultiplier = 1.5f;
        public float groupSizeMultiplier = 1.4f;
        public float soloSpawnRateMultiplier = 1.6f;
    }

    [CreateAssetMenu(fileName = "HiveMapRulesTable", menuName = "SpaceConvoyWar/Hive Map Rules Table")]
    public class HiveMapRulesTable : ScriptableObject
    {
        public string mapId;

        [Header("Ponte Standard (Hors Événement)")]
        public List<GameObject> standardGroupPrefabs = new List<GameObject>();
        public List<GameObject> standardSoloPrefabs = new List<GameObject>();
        public float baseGroupSpawnIntervalSeconds = 45f;
        public float baseSoloSpawnIntervalSeconds = 60f;
        public int baseGroupSize = 12;

        [Header("Catalogue Extensible d'Événements Spéciaux")]
        public List<HiveSpecialEventProfile> specialEvents = new List<HiveSpecialEventProfile>();
    }
}