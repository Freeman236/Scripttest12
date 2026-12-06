using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;

namespace SamsaraShift.Gameplay.Swarm
{
    public enum MapWaypointType
    {
        Advance,              // Passage de route / relief
        StagingConcentration, // Zone de regroupement avant assaut en nuée
        AmbushPerch,          // Embuscade (1 seul monstre par point, ex. Frelon dans un arbre)
        FinalObjective        // Objectif ultime (Avant-Poste ou QG)
    }

    public enum SwarmRouteTactic
    {
        MainSwarm,   // Groupes & meutes principales
        SoloHunter,  // Créatures solitaires (Mantes / Traqueurs)
        FlyingSwarm  // Créatures volantes (Frelons nocturnes)
    }

    public class SwarmMapWaypoint : MonoBehaviour
    {
        public static readonly List<SwarmMapWaypoint> AllMapWaypoints = new List<SwarmMapWaypoint>();

        [Header("Configuration du Nœud de Relief")]
        public MapWaypointType waypointType = MapWaypointType.Advance;
        public SwarmRouteTactic tactic = SwarmRouteTactic.MainSwarm;
		public bool isRouteStartPoint = false;

        [Header("Chaînage & Embranchements (Waypoints Suivants)")]
        public SwarmMapWaypoint[] nextWaypoints;

        [Header("Paramètres de Regroupement & Embuscade")]
        public int stagingReleaseCount = GameConstants.K_STAGING_SWARM_RELEASE_THRESHOLD;
        public float arrivalRadius = 3.5f;

        [HideInInspector] public GameObject occupyingAmbushUnit;
        private readonly List<SwarmCreatureAgent> _waitingStagingAgents = new List<SwarmCreatureAgent>();

        private void OnEnable()
        {
            if (!AllMapWaypoints.Contains(this))
                AllMapWaypoints.Add(this);
        }

        private void OnDisable()
        {
            AllMapWaypoints.Remove(this);
        }

        public bool IsAmbushSpotFree()
        {
            return waypointType == MapWaypointType.AmbushPerch && occupyingAmbushUnit == null;
        }

        public bool TryClaimAmbushSpot(GameObject unit)
        {
            if (!IsAmbushSpotFree()) return false;
            occupyingAmbushUnit = unit;
            return true;
        }

        public void RegisterStagingArrival(SwarmCreatureAgent agent)
        {
            if (agent != null && !_waitingStagingAgents.Contains(agent))
                _waitingStagingAgents.Add(agent);
        }

        public bool IsStagingReadyToRelease()
        {
            _waitingStagingAgents.RemoveAll(a => a == null || !a.gameObject.activeInHierarchy);
            return _waitingStagingAgents.Count >= stagingReleaseCount;
        }

        public List<SwarmCreatureAgent> ConsumeStagingGroup()
        {
            List<SwarmCreatureAgent> released = new List<SwarmCreatureAgent>(_waitingStagingAgents);
            _waitingStagingAgents.Clear();
            return released;
        }

        public SwarmMapWaypoint PickNextWaypoint()
        {
            if (nextWaypoints == null || nextWaypoints.Length == 0) return null;
            return nextWaypoints[Random.Range(0, nextWaypoints.Length)];
        }

        private void OnDrawGizmos()
        {
            if (waypointType == MapWaypointType.Advance) Gizmos.color = Color.yellow;
            else if (waypointType == MapWaypointType.StagingConcentration) Gizmos.color = new Color(1f, 0.45f, 0f);
            else if (waypointType == MapWaypointType.AmbushPerch) Gizmos.color = Color.green;
            else Gizmos.color = Color.red;

            Gizmos.DrawSphere(transform.position, 1.2f);
            if (nextWaypoints != null)
            {
                for (int i = 0; i != nextWaypoints.Length; i++)
                {
                    if (nextWaypoints[i] != null)
                        Gizmos.DrawLine(transform.position, nextWaypoints[i].transform.position);
                }
            }
        }
    }

}