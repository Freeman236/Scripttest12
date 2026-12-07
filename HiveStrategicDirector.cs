using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Data;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.Gameplay.Swarm
{
    public enum SwarmCompositionRole
    {
        DayPatrolGroup, NightAssaultGroup, SoloDayTracker, SoloNightBehemoth, DayAmbushFlyer, NightAirRaidSquad
    }

    [Serializable]
    public class SwarmCreatureTypeSlot
    {
        public CreatureSpecies species = CreatureSpecies.ScuttlerSwarm;
        public HierarchyRank rank = HierarchyRank.WorkerDrone;
    }

    [Serializable]
    public class SwarmGroupRecipe
    {
        public string recipeName = "Meute Mixte Standard";
        public SwarmCompositionRole role = SwarmCompositionRole.DayPatrolGroup;
        public List<SwarmCreatureTypeSlot> creaturePool = new List<SwarmCreatureTypeSlot>();
        public int minGroupSize = 5;
        public int maxGroupSize = 10;
    }

    public class HiveStrategicDirector : MonoBehaviour
    {
        public static HiveStrategicDirector Instance { get; private set; }

        [Header("Table Centrale Unique des Skins / Prefabs")]
        public UnitVisualRegistryTable visualRegistry;

        [Header("Hive Principal & Garnison Permanente")]
        public DamageableHealth mainHiveHealth;
        public List<SwarmCreatureTypeSlot> royalGuardPool = new List<SwarmCreatureTypeSlot>();

        [Header("Recettes de Groupes Configurables par Planète")]
        public List<SwarmGroupRecipe> planetGroupRecipes = new List<SwarmGroupRecipe>();

        [Header("Cycles & Ambiance Audio Jour / Nuit")]
        [Range(0f, 1f)] public float serverPressureLevel = 0.4f;
        public float dayDispatchInterval = 180f;
        public float nightDispatchInterval = 110f;
        public float nightSoloSpawnInterval = 45f;
        public AudioSource ambientMusicSource;
        public AudioClip dayAmbientTrack;
        public AudioClip nightAmbientTrack;

        [Header("État Temps Réel (Lecture Seule)")]
        public bool isNightAssaultMode = false;
        public event Action OnPlanetHiveDefeated;
		
		private readonly List<SwarmMapWaypoint> _mainSwarmStarts = new List<SwarmMapWaypoint>();
        private readonly List<SwarmMapWaypoint> _soloHunterStarts = new List<SwarmMapWaypoint>();
        private readonly List<SwarmMapWaypoint> _flyerAmbushPerches = new List<SwarmMapWaypoint>();
        private readonly List<GameObject> _trackedDayUnits = new List<GameObject>();
        private BroodNest[] _mapCaveNests;
        private float _nextDispatchTime, _nextNightSoloTime, _nextAntiSoloCheckTime;
        private bool _hiveDestroyed;

        private void Awake() { Instance = this; }

        private void Start()
        {
            ScanCurrentMapTopology();
            _nextDispatchTime = Time.time + 8f;
            _nextAntiSoloCheckTime = Time.time + 5f;
        }

        public void ScanCurrentMapTopology()
        {
            _mainSwarmStarts.Clear(); _soloHunterStarts.Clear(); _flyerAmbushPerches.Clear();
            SwarmMapWaypoint[] allNodes = FindObjectsByType<SwarmMapWaypoint>();
            for (int i = 0; i < allNodes.Length; i++)
            {
                SwarmMapWaypoint wp = allNodes[i];
                if (wp == null) continue;
                if (wp.tactic == SwarmRouteTactic.FlyingSwarm && wp.waypointType == MapWaypointType.AmbushPerch) _flyerAmbushPerches.Add(wp);
                else if (wp.isRouteStartPoint)
                {
                    if (wp.tactic == SwarmRouteTactic.MainSwarm) _mainSwarmStarts.Add(wp);
                    else if (wp.tactic == SwarmRouteTactic.SoloHunter) _soloHunterStarts.Add(wp);
                }
            }
            _mapCaveNests = FindObjectsByType<BroodNest>();
        }

        private void Update()
        {
            if (_hiveDestroyed) return;
            if (mainHiveHealth != null && mainHiveHealth.IsDead) { _hiveDestroyed = true; OnPlanetHiveDefeated?.Invoke(); return; }
            UpdateDayNightStrategicState();
            if (Time.time >= _nextDispatchTime)
            {
                _nextDispatchTime = Time.time + (isNightAssaultMode ? nightDispatchInterval : dayDispatchInterval);
                if (isNightAssaultMode) ExecuteNightAssaultCycle(); else ExecuteDayPatrolCycle();
            }
            if (isNightAssaultMode && Time.time >= _nextNightSoloTime) { _nextNightSoloTime = Time.time + nightSoloSpawnInterval; SpawnNightSoloBehemoth(); }
            if (Time.time >= _nextAntiSoloCheckTime) { _nextAntiSoloCheckTime = Time.time + 8f; EnforceAntiSoloHiveDefense(); }
        }
		private void UpdateDayNightStrategicState()
        {
            if (UniversalPlanetaryClock.Instance == null) return;
            float hour = UniversalPlanetaryClock.Instance.GetLocalPlanetHour();
            float dawnCutoff = GameConstants.K_SUNRISE_HOUR - ((300f / GameConstants.K_DEFAULT_PLANET_DAY_SECONDS) * 24f);
            bool shouldBeNight = (hour >= GameConstants.K_NIGHTFALL_HOUR) || (hour + 0.01f <= dawnCutoff);
            if (shouldBeNight != isNightAssaultMode)
            {
                isNightAssaultMode = shouldBeNight;
                if (ambientMusicSource != null && (isNightAssaultMode ? nightAmbientTrack : dayAmbientTrack) != null)
                { ambientMusicSource.clip = isNightAssaultMode ? nightAmbientTrack : dayAmbientTrack; ambientMusicSource.loop = true; ambientMusicSource.Play(); }
            }
        }

        private void ExecuteDayPatrolCycle()
        {
            _trackedDayUnits.RemoveAll(u => u == null);
            int targetGroups = Mathf.Max(2, Mathf.RoundToInt(Mathf.Lerp(2f, 5f, serverPressureLevel)));
            if (_mainSwarmStarts.Count > 0 && _trackedDayUnits.Count <= targetGroups * 6)
                SpawnRecipeAlongRoute(PickRecipe(SwarmCompositionRole.DayPatrolGroup), _mainSwarmStarts[UnityEngine.Random.Range(0, _mainSwarmStarts.Count)], true);
            if (_soloHunterStarts.Count > 0)
                SpawnRecipeAlongRoute(PickRecipe(SwarmCompositionRole.SoloDayTracker), _soloHunterStarts[UnityEngine.Random.Range(0, _soloHunterStarts.Count)], true);
            var flyerRec = PickRecipe(SwarmCompositionRole.DayAmbushFlyer);
            if (flyerRec != null && flyerRec.creaturePool.Count > 0)
                for (int i = 0; i < _flyerAmbushPerches.Count; i++)
                    if (_flyerAmbushPerches[i] != null && _flyerAmbushPerches[i].IsAmbushSpotFree())
                    {
                        var flyer = SpawnBugFromSlot(flyerRec.creaturePool[UnityEngine.Random.Range(0, flyerRec.creaturePool.Count)], transform.position + Vector3.up * 4f, BuildPath(_flyerAmbushPerches[i], 8));
                        _flyerAmbushPerches[i].TryClaimAmbushSpot(flyer);
                        break;
                    }
            if (_mapCaveNests != null)
                for (int i = 0; i < _mapCaveNests.Length; i++)
                    if (_mapCaveNests[i] != null) _mapCaveNests[i].gameObject.SetActive(i + 1 <= Mathf.CeilToInt(_mapCaveNests.Length * serverPressureLevel));
        }

        private void ExecuteNightAssaultCycle()
        {
            var nightRec = PickRecipe(SwarmCompositionRole.NightAssaultGroup);
            for (int i = 0; i < _mainSwarmStarts.Count; i++) SpawnRecipeAlongRoute(nightRec, _mainSwarmStarts[i], false);
            if (_mainSwarmStarts.Count > 0)
                SpawnRecipeAlongRoute(PickRecipe(SwarmCompositionRole.NightAirRaidSquad), _mainSwarmStarts[UnityEngine.Random.Range(0, _mainSwarmStarts.Count)], false);
        }

        private void SpawnNightSoloBehemoth()
        {
            if (_soloHunterStarts.Count > 0)
                SpawnRecipeAlongRoute(PickRecipe(SwarmCompositionRole.SoloNightBehemoth), _soloHunterStarts[UnityEngine.Random.Range(0, _soloHunterStarts.Count)], false);
        }

        private void SpawnRecipeAlongRoute(SwarmGroupRecipe rec, SwarmMapWaypoint startNode, bool trackDay)
        {
            if (rec == null || rec.creaturePool.Count == 0 || startNode == null) return;
            int count = UnityEngine.Random.Range(rec.minGroupSize, rec.maxGroupSize + 1);
            Transform[] chain = BuildPath(startNode, 14);
            int i = 0;
            while (i != count)
            {
                Vector2 sc = UnityEngine.Random.insideUnitCircle * 5f;
                GameObject u = SpawnBugFromSlot(rec.creaturePool[UnityEngine.Random.Range(0, rec.creaturePool.Count)], transform.position + new Vector3(sc.x, 0f, sc.y), chain);
                if (trackDay) _trackedDayUnits.Add(u);
                i++;
            }
        }

        private GameObject SpawnBugFromSlot(SwarmCreatureTypeSlot slot, Vector3 pos, Transform[] chain)
        {
            GameObject pf = visualRegistry != null ? visualRegistry.GetBugPrefab(slot.species, slot.rank) : null;
            GameObject go = pf != null ? Instantiate(pf, pos, Quaternion.identity) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
            if (pf == null)
            {
                go.transform.position = pos + Vector3.up;
                go.GetComponent<Renderer>().sharedMaterial.color = new Color(0.85f, 0.2f, 0.1f);
            }
            var ag = go.GetComponent<SwarmCreatureAgent>() ?? go.AddComponent<SwarmCreatureAgent>();
            ag.species = slot.species;
            ag.rank = slot.rank;
            if (chain != null && chain.Length != 0)
            {
                ag.aiPosture = SwarmAiPosture.WaypointPatrol;
                ag.patrolWaypoints = chain;
            }
            return go;
        }

        private SwarmGroupRecipe PickRecipe(SwarmCompositionRole role)
        {
            List<SwarmGroupRecipe> m = new List<SwarmGroupRecipe>();
            for (int i = 0; i < planetGroupRecipes.Count; i++) if (planetGroupRecipes[i] != null && planetGroupRecipes[i].role == role) m.Add(planetGroupRecipes[i]);
            return m.Count == 0 ? null : m[UnityEngine.Random.Range(0, m.Count)];
        }

        private Transform[] BuildPath(SwarmMapWaypoint start, int maxSteps)
        {
            List<Transform> p = new List<Transform>();
            for (int g = 0; start != null && g < maxSteps; g++) { p.Add(start.transform); start = start.PickNextWaypoint(); }
            return p.ToArray();
        }

        private void EnforceAntiSoloHiveDefense()
        {
            if (royalGuardPool.Count == 0) return;
            int humans = 0;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
                if (SwarmTargetTag.AllTargets[i] != null && SwarmTargetTag.AllTargets[i].gameObject.activeInHierarchy && Vector3.Distance(transform.position, SwarmTargetTag.AllTargets[i].transform.position) <= GameConstants.K_HIVE_ANTI_SOLO_DEFENSE_RADIUS)
                    humans++;

            if (humans > 0 && humans <= 5)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 r = UnityEngine.Random.insideUnitCircle.normalized * 12f;
                    SpawnBugFromSlot(royalGuardPool[UnityEngine.Random.Range(0, royalGuardPool.Count)], transform.position + new Vector3(r.x, 0f, r.y), null);
                }
            }
        }
    }
}