using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.World
{
    public enum MapPlayMode
    {
        FrontlineCampaign, // Grande carte 4x4 km avec cycles continus du Hive
        SkirmishSpecial    // Carte d'escarmouche avec ennemis fixes au départ (zéro respawn)
    }

     public enum MapAnchorType
    {
        SpawnPointHive,         // Emplacement d'un Hive / Grotte majeure
        SpawnFleetNPC,          // Apparition PNJ sur le Croiseur en orbite
        SpawnPointNPC,          // Apparition PNJ dans les bases terrestres locales
        LandingPointHeavy,      // Zone d'atterrissage Transport Lourd (24 places)
        LandingPointLight,      // Zone d'atterrissage Transport Léger (8 places)
        VehicleRepairAndAmmoPad,// Carré au sol : Réparation & Ravitaillement Blindés
        InfantryMedicalZone,    // Carré au sol : Zone Soin Infanterie
        InfantryAmmoZone,       // Carré au sol : Zone Approvisionnement Munitions Soldats
        GeneralGuardRespawnZone // Carré au sol : Respawn des Gardes du Général
    }

    public class MapAnchorPoint : MonoBehaviour
    {
        public MapAnchorType anchorType = MapAnchorType.SpawnPointNPC;
        [HideInInspector] public bool isReservedByTransport = false;

        private void OnDrawGizmos()
        {
            if (anchorType == MapAnchorType.SpawnPointHive) Gizmos.color = Color.magenta;
            else if (anchorType == MapAnchorType.SpawnFleetNPC) Gizmos.color = Color.cyan;
            else if (anchorType == MapAnchorType.SpawnPointNPC) Gizmos.color = Color.blue;
            else if (anchorType == MapAnchorType.LandingPointHeavy) Gizmos.color = new Color(1f, 0.5f, 0f);
            else Gizmos.color = Color.green;

            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.5f, new Vector3(2.5f, 1f, 2.5f));
        }
    }

    public class NpcPatrolLoopNode : MonoBehaviour
    {
        public string patrolRouteId = "Ronde_Base_Nord";
        public NpcPatrolLoopNode nextLoopNode;
        public float waitSecondsAtNode = 2f;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(transform.position, 0.6f);
            if (nextLoopNode != null)
                Gizmos.DrawLine(transform.position, nextLoopNode.transform.position);
        }
    }

    public class PlanetMapDescriptor : MonoBehaviour
    {
        public static PlanetMapDescriptor Current { get; private set; }

        [Header("Mode & Capacités de la Carte")]
        public string mapDisplayName = "Planète Forestière Sylva-1";
        public MapPlayMode playMode = MapPlayMode.FrontlineCampaign;
        public bool startsWithHotLandingAssault = true; // Débarquement type 6 juin 44 sous DCA

        [Header("Quotas Véhicules & Armes Ultimes de cette Carte")]
        public int cruiserHeavyTransportsStock = 3; // 24 places chacun
        public int cruiserLightTransportsStock = 10; // 8 places + 2 mitrailleuses latérales
        public int maxFighterJets = 2;
        public int maxBombers = 1;
        public int maxHeavyTanks = 4;   // Rang 3 Blindés
        public int maxCombatMechs = 6;  // Rang 3 Infanterie

        [Header("Points Auto-Scannés sur la Carte (Générique)")]
        public readonly List<Transform> HiveSpawnPoints = new List<Transform>();
        public readonly List<Transform> FleetNpcSpawnPoints = new List<Transform>();
        public readonly List<Transform> BaseNpcSpawnPoints = new List<Transform>();
        public readonly List<MapAnchorPoint> HeavyLandingPoints = new List<MapAnchorPoint>();
        public readonly List<MapAnchorPoint> LightLandingPoints = new List<MapAnchorPoint>();
        public readonly List<NpcPatrolLoopNode> NpcPatrolNodes = new List<NpcPatrolLoopNode>();

        private void Awake()
        {
            Current = this;
            ScanAllMapAnchors();
        }

        public void ScanAllMapAnchors()
        {
            HiveSpawnPoints.Clear();
            FleetNpcSpawnPoints.Clear();
            BaseNpcSpawnPoints.Clear();
            HeavyLandingPoints.Clear();
            LightLandingPoints.Clear();
            NpcPatrolNodes.Clear();

            MapAnchorPoint[] anchors = FindObjectsByType<MapAnchorPoint>();
            for (int i = 0; i != anchors.Length; i++)
            {
                MapAnchorPoint a = anchors[i];
                if (a == null) continue;

                if (a.anchorType == MapAnchorType.SpawnPointHive) HiveSpawnPoints.Add(a.transform);
                else if (a.anchorType == MapAnchorType.SpawnFleetNPC) FleetNpcSpawnPoints.Add(a.transform);
                else if (a.anchorType == MapAnchorType.SpawnPointNPC) BaseNpcSpawnPoints.Add(a.transform);
                else if (a.anchorType == MapAnchorType.LandingPointHeavy) HeavyLandingPoints.Add(a);
                else if (a.anchorType == MapAnchorType.LandingPointLight) LightLandingPoints.Add(a);
            }

            NpcPatrolLoopNode[] loops = FindObjectsByType<NpcPatrolLoopNode>();
            for (int i = 0; i != loops.Length; i++)
            {
                if (loops[i] != null)
                    NpcPatrolNodes.Add(loops[i]);
            }

            Debug.Log("[Carte Générique] '" + mapDisplayName + "' scannée : "
                + HiveSpawnPoints.Count + " Hives, "
                + FleetNpcSpawnPoints.Count + " spawns Croiseur, "
                + BaseNpcSpawnPoints.Count + " spawns Base, "
                + (HeavyLandingPoints.Count + LightLandingPoints.Count) + " zones atterrissage, "
                + NpcPatrolNodes.Count + " nœuds de ronde PNJ.");
        }

        public MapAnchorPoint RequestFreeLandingPoint(bool isHeavyTransport)
        {
            List<MapAnchorPoint> list = isHeavyTransport ? HeavyLandingPoints : LightLandingPoints;
            for (int i = 0; i != list.Count; i++)
            {
                if (list[i] != null && !list[i].isReservedByTransport)
                {
                    list[i].isReservedByTransport = true;
                    return list[i];
                }
            }
            return null;
        }
    }
}