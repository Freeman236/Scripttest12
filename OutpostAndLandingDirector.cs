using System;
using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Swarm;
using SamsaraShift.Gameplay.World;

namespace SamsaraShift.Gameplay.Missions
{
    public enum PlanetCampaignPhase
    {
        OrbitCruiserBoarding, // Flotte en orbite : l'Amiral lance le débarquement, embarquement via 6 portes
        BaseConquestAssault,  // Assaut de la Base Centrale occupée (spawn Hive en pause pendant la capture)
        ActiveFrontline       // Base conquise : cycles Hive actifs, gestion des 2 Avant-Postes
    }

    [Serializable]
    public class OutpostZoneState
    {
        public string outpostName = "Avant-Poste Alpha";
        public Transform capturePoint;
        public int assignedColonelIndex = 0; // 0 = Colonel A, 1 = Colonel B
        public bool isControlledByHumans = true;
        public int aliveHumansAndNpcsInZone = 0;
    }

    [Serializable]
    public class ColonelAssignedUnit
    {
        public string unitCallsign = "Escouade Alpha-1";
        public int colonelIndex = 0; // 0 ou 1
        public Transform leaderTransform;
        public Color teamMapColor = Color.cyan;
        public bool isVehicleOrArmor = false;
    }

    public class OutpostAndLandingDirector : MonoBehaviour
    {
        public static OutpostAndLandingDirector Instance { get; private set; }

        [Header("Phase de Campagne & Portes du Croiseur")]
        public PlanetCampaignPhase currentPhase = PlanetCampaignPhase.OrbitCruiserBoarding;
        public Transform[] cruiserHangarGates = new Transform[6]; // 6 portes menant aux docks
        public Transform centralBaseCapturePoint;
        public float captureRadius = 25f;

        [Header("Les 2 Avant-Postes & Forces des 2 Colonels")]
        public OutpostZoneState[] outposts = new OutpostZoneState[2];
        public List<ColonelAssignedUnit> colonelUnits = new List<ColonelAssignedUnit>();

        [Header("Couleurs Distinctes des Chefs d'Escouade (Écran Colonel)")]
        public Color[] distinctSquadColors = new Color[]
        {
            Color.cyan, Color.green, Color.yellow, new Color(1f, 0.45f, 0f), Color.magenta, Color.white
        };

        public bool isOutpostAssaultActiveForColonelA = false;
        public bool isOutpostAssaultActiveForColonelB = false;

        private void Awake() { Instance = this; }

        private void Start()
        {
            if (PlanetMapDescriptor.Current != null && !PlanetMapDescriptor.Current.startsWithHotLandingAssault)
                currentPhase = PlanetCampaignPhase.ActiveFrontline;

            DistributeUnitsEquallyBetweenTwoColonels();
        }
		
		public void DistributeUnitsEquallyBetweenTwoColonels()
        {
            for (int i = 0; i != colonelUnits.Count; i++)
            {
                int colIdx = i % 2;
                colonelUnits[i].colonelIndex = colIdx;
                colonelUnits[i].teamMapColor = distinctSquadColors[i % distinctSquadColors.Length];
            }
        }

        // L'Amiral déclenche le débarquement depuis le Croiseur -> attribue une des 6 portes d'embarquement
        public Transform TriggerAdmiralOrbitalLanding(int squadIndex)
        {
            currentPhase = PlanetCampaignPhase.BaseConquestAssault;
            if (cruiserHangarGates == null || cruiserHangarGates.Length == 0) return null;
            return cruiserHangarGates[Mathf.Abs(squadIndex) % cruiserHangarGates.Length];
        }

        // Victoire du débarquement : Base Centrale nettoyée + Général active son écran local avec [E]
        public bool TryGeneralCompleteBaseLanding(int hostileCreaturesInBase)
        {
            if (currentPhase != PlanetCampaignPhase.BaseConquestAssault) return false;
            if (hostileCreaturesInBase > 0) return false;

            currentPhase = PlanetCampaignPhase.ActiveFrontline;
            return true;
        }

        // Déclenché à l'aube par un Colonel (0 ou 1) pour reprendre son Avant-Poste perdu
        public bool TriggerColonelOutpostAssault(int colonelIndex)
        {
            if (currentPhase != PlanetCampaignPhase.ActiveFrontline) return false;
            if (colonelIndex < 0 || colonelIndex >= outposts.Length) return false;
            if (outposts[colonelIndex].isControlledByHumans) return false;

            if (colonelIndex == 0) isOutpostAssaultActiveForColonelA = true;
            else isOutpostAssaultActiveForColonelB = true;
            return true;
        }

        // Victoire d'Avant-Poste : 0 créature à l'intérieur + Colonel active son écran local avec [E]
        public bool TryColonelCompleteOutpostCapture(int colonelIndex, int hostileCreaturesInsideOutpost)
        {
            if (colonelIndex < 0 || colonelIndex >= outposts.Length) return false;
            if (hostileCreaturesInsideOutpost > 0) return false;

            outposts[colonelIndex].isControlledByHumans = true;
            if (colonelIndex == 0) isOutpostAssaultActiveForColonelA = false;
            else isOutpostAssaultActiveForColonelB = false;
            return true;
        }

        // Visibilité hiérarchique : Général & Amiral voient tout, chaque Colonel ne voit que ses escouades
        public List<ColonelAssignedUnit> GetVisibleUnitsForCommandScreen(bool isGeneralOrAdmiral, int colonelIndex)
        {
            if (isGeneralOrAdmiral) return colonelUnits;

            List<ColonelAssignedUnit> filtered = new List<ColonelAssignedUnit>();
            for (int i = 0; i != colonelUnits.Count; i++)
            {
                if (colonelUnits[i].colonelIndex == colonelIndex)
                    filtered.Add(colonelUnits[i]);
            }
            return filtered;
        }

        // Respawn PNJ autorisé uniquement si l'Avant-Poste est actif (contrôlé par les humains)
        public bool CanOutpostSpawnNpcGroup(int outpostIndex)
        {
            if (currentPhase != PlanetCampaignPhase.ActiveFrontline) return false;
            if (outpostIndex < 0 || outpostIndex >= outposts.Length) return false;
            return outposts[outpostIndex].isControlledByHumans;
        }
    }
}