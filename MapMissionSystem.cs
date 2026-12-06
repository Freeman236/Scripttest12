using System;
using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Player;

namespace SamsaraShift.Gameplay.Missions
{
    public enum MissionCategory
    {
        PatrolRoute,       // Patrouille de sécurisation d'un secteur
        NestAssault,       // Attaque et destruction d'un Nid / Hive
        OutpostDefense,    // Défense d'un Avant-Poste attaqué
        ConvoyEscort,      // Escorte de VBM / ravitaillement
        SpecialInfiltration, // Mission spéciale (Vaisseau silencieux, Reine)
        PenalEvacuation    // Mission suicide pénitentiaire
    }

    [Serializable]
    public class MapMissionTemplate
    {
        public string missionId = "MSN_01";
        public string missionTitle = "Patrouille Secteur Nord";
        public MissionCategory category = MissionCategory.PatrolRoute;
        [TextArea(2, 4)] public string description = "Sécuriser la route reliant l'Avant-Poste Alpha au défilé.";
        public float timeLimitSeconds = 600f;
        public SoldierSpecialtyClass requiredSpecialty = SoldierSpecialtyClass.Rifleman;
        public bool requiresEliteOrSpecial = false;

        [Header("Parcours Générique sur la Carte")]
        public Transform[] orderedWaypoints; // Chaque étape est Cyan, la dernière est Ambre (Final)
    }

    public class ActiveSquadMission
    {
        public MapMissionTemplate template;
        public int assignedSquadId;
        public int currentWaypointIndex;
        public float expirationTime;
        public bool isCompleted;
        public bool isFailed;

        // Pointeur CYAN : Étape directe en cours
        public Transform CurrentDirectWaypoint
        {
            get
            {
                if (template == null || template.orderedWaypoints == null || template.orderedWaypoints.Length == 0)
                    return null;
                int clamped = Mathf.Clamp(currentWaypointIndex, 0, template.orderedWaypoints.Length - 1);
                return template.orderedWaypoints[clamped];
            }
        }

        // Pointeur AMBRE : Destination finale de la mission
        public Transform FinalDestinationWaypoint
        {
            get
            {
                if (template == null || template.orderedWaypoints == null || template.orderedWaypoints.Length == 0)
                    return null;
                return template.orderedWaypoints[template.orderedWaypoints.Length - 1];
            }
        }
    }

    public class MapMissionSystem : MonoBehaviour
    {
        public static MapMissionSystem Instance { get; private set; }

        [Header("Catalogue Générique des Missions de cette Carte")]
        public List<MapMissionTemplate> mapMissionPool = new List<MapMissionTemplate>();

        public readonly List<ActiveSquadMission> RunningMissions = new List<ActiveSquadMission>();

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            for (int i = RunningMissions.Count - 1; i >= 0; i--)
            {
                ActiveSquadMission m = RunningMissions[i];
                if (m.isCompleted || m.isFailed) continue;

                if (Time.time > m.expirationTime)
                {
                    m.isFailed = true;
                    Debug.Log("[Mission Échouée] Temps écoulé pour : " + m.template.missionTitle);
                }
            }
        }

        // Affecte une mission de la carte à une escouade (par le Colonel ou le serveur)
        public ActiveSquadMission AssignMissionToSquad(MapMissionTemplate template, int squadId)
        {
            if (template == null) return null;

            ActiveSquadMission active = new ActiveSquadMission
            {
                template = template,
                assignedSquadId = squadId,
                currentWaypointIndex = 0,
                expirationTime = Time.time + template.timeLimitSeconds,
                isCompleted = false,
                isFailed = false
            };

            RunningMissions.Add(active);
            Debug.Log("[Comm Poignet - BIP] Mission '" + template.missionTitle + "' assignée à l'escouade " + squadId);
            return active;
        }

        public void AdvanceSquadWaypoint(ActiveSquadMission mission)
        {
            if (mission == null || mission.isCompleted || mission.isFailed) return;

            mission.currentWaypointIndex++;
            if (mission.currentWaypointIndex >= mission.template.orderedWaypoints.Length)
            {
                mission.isCompleted = true;
                Debug.Log("[Mission Accomplie] " + mission.template.missionTitle + " terminée ! Karma attribué.");
            }
        }

        public ActiveSquadMission GetMissionForSquad(int squadId)
        {
            for (int i = 0; i != RunningMissions.Count; i++)
            {
                if (RunningMissions[i].assignedSquadId == squadId && !RunningMissions[i].isCompleted && !RunningMissions[i].isFailed)
                    return RunningMissions[i];
            }
            return null;
        }
    }
}