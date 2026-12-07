using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;
using SpaceConvoyWar.Managers;
using SamsaraShift.Gameplay.Swarm;

namespace SpaceConvoyWar.Demo
{
    public class BattleDemoSylva1Bridge : MonoBehaviour
    {
        [Header("Défense Fixe du Hive (Reine + 6 Gardes)")]
        [SerializeField] private Transform hiveDefenseAnchor;
        [SerializeField] private GameObject swarmQueenPrefab;
        [SerializeField] private GameObject swarmGuardPrefab;
        [SerializeField] private int hiveGuardCount = 6;

        [Header("Les 3 Bases & Garnison PNJ (4 Groupes par Base)")]
        [SerializeField] private Transform[] baseRoots; // Base Principale, Avant-Poste 1, Avant-Poste 2
        [SerializeField] private GameObject npcGroupLeaderPrefab;
        [SerializeField] private GameObject npcGroupSoldierPrefab;

        private void Start()
        {
            SpawnHiveQueenAndGuards();
            SpawnAllBasesGarrisons();

            if (HiveEventDirector.Instance != null)
            {
                HiveEventDirector.Instance.OnSpawnDefectWaveOnLane += HandleDefectWave;
                HiveEventDirector.Instance.OnSpawnStandardOrFrenzyGroup += HandleGroupWave;
                HiveEventDirector.Instance.OnSpawnSoloCreature += HandleSoloSpawn;
            }
            if (DailyWarCycleDirector.Instance != null)
            {
                DailyWarCycleDirector.Instance.OnHiveStopSpawning += () => { if (SwarmManager.Instance != null) SwarmManager.Instance.maxActiveCreatures = 0; Debug.Log("[03h30] Hive stoppe ses pontes."); };
                DailyWarCycleDirector.Instance.OnGeneralRecall0600 += () => Debug.Log("[06h00] Rappel général !");
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 += (s, r) => { if (SwarmManager.Instance != null) SwarmManager.Instance.maxActiveCreatures = 60; Debug.Log("[08h00] Jugement du Karma."); };
                DailyWarCycleDirector.Instance.OnArmorRedistribute1000 += () => Debug.Log("[10h00] Redéploiement blindés !");
            }
        }

        private void SpawnAllBasesGarrisons()
        {
            if (baseRoots == null) return;
            foreach (Transform baseRoot in baseRoots)
            {
                if (baseRoot == null) continue;
                var posts = new List<Transform>();
                foreach (Transform child in baseRoot.GetComponentsInChildren<Transform>(true))
                {
                    if (child == baseRoot) continue;
                    string n = child.name.ToLowerInvariant();
                    if (n.Contains("rest") || n.Contains("repos") || n.Contains("gate") || n.Contains("porte") || n.Contains("patrol") || n.Contains("patrouille") || n.Contains("post"))
                        posts.Add(child);
                }
                if (posts.Count == 0) posts.Add(baseRoot);

                for (int g = 0; g < 4; g++)
                {
                    Transform anchor = posts[g % posts.Count];
                    if (npcGroupLeaderPrefab != null) Instantiate(npcGroupLeaderPrefab, anchor.position, anchor.rotation);
                    for (int s = 0; s < 3 && npcGroupSoldierPrefab != null; s++)
                    {
                        Vector3 off = Quaternion.Euler(0f, s * 120f, 0f) * Vector3.forward * 2f;
                        Instantiate(npcGroupSoldierPrefab, anchor.position + off, anchor.rotation);
                    }
                }
            }
        }

        private void SpawnHiveQueenAndGuards()
        {
            if (hiveDefenseAnchor == null || SwarmManager.Instance == null) return;
            var units = new List<SwarmCreatureAgent>();
            if (swarmQueenPrefab != null) { var q = Instantiate(swarmQueenPrefab, hiveDefenseAnchor.position, hiveDefenseAnchor.rotation).GetComponent<SwarmCreatureAgent>(); if (q != null) { q.assignedSlotRole = FormationSlotRole.Chef; units.Add(q); } }
            for (int i = 0; i < hiveGuardCount && swarmGuardPrefab != null; i++) { Vector3 off = Quaternion.Euler(0f, i * (360f / hiveGuardCount), 0f) * Vector3.forward * 4f; var g = Instantiate(swarmGuardPrefab, hiveDefenseAnchor.position + off, hiveDefenseAnchor.rotation).GetComponent<SwarmCreatureAgent>(); if (g != null) { g.assignedSlotRole = FormationSlotRole.LigneDef; units.Add(g); } }
            if (units.Count > 0) SwarmManager.Instance.CreateConfiguredGroup(TacticalFormationPreset.ShieldWallPhalanx, GroupCombatStance.DefensiveHold, null, units);
        }

        private void HandleDefectWave(GameObject prefab, int count, SwarmFormationType form, float leap, Transform lane)
        {
            if (prefab == null || lane == null || SwarmManager.Instance == null) return;
            var units = new List<SwarmCreatureAgent>(count);
            for (int i = 0; i < count; i++) { Vector2 j = Random.insideUnitCircle * 3f; var a = Instantiate(prefab, lane.position + new Vector3(j.x, 0f, j.y), lane.rotation).GetComponent<SwarmCreatureAgent>(); if (a != null) units.Add(a); }
            SwarmManager.Instance.CreateConfiguredGroup(TacticalFormationPreset.CavalryWedge, GroupCombatStance.AggressiveAssault, lane.GetComponent<SwarmMapWaypoint>(), units);
        }

        private void HandleGroupWave(GameObject prefab, int count, Transform lane) => HandleDefectWave(prefab, count, SwarmFormationType.Scattered, 0f, lane);
        private void HandleSoloSpawn(GameObject prefab, Transform lane) { if (prefab != null && lane != null) { var a = Instantiate(prefab, lane.position, lane.rotation).GetComponent<SwarmCreatureAgent>(); if (a != null) a.isSoloRouteUnit = true; } }
    }
}