using System;
using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Command;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Missions;
using SamsaraShift.Gameplay.World;

namespace SamsaraShift.Gameplay.Swarm
{
    public enum SwarmCompositionRole
    {
        DayPatrolGroup, NightAssaultGroup, SoloDayTracker, SoloNightBehemoth, DayAmbushFlyer, NightAirRaidSquad, OffensiveRearFlyer
    }

    [Serializable]
    public class SwarmGroupRecipe
    {
        public string recipeName = "Meute Mixte Standard";
        public SwarmCompositionRole role = SwarmCompositionRole.DayPatrolGroup;
        public GameObject[] unitPrefabs;
        public int minGroupSize = 5;
        public int maxGroupSize = 10;
    }

    public class HiveStrategicDirector : MonoBehaviour
    {
        public static HiveStrategicDirector Instance { get; private set; }

        [Header("Hive Principal & Garnisons des 3 Bases (Mode Conquête)")]
        public DamageableHealth mainHiveHealth;
        public Transform[] baseMobSpawnPoints; // 0 = Base Principale, 1 = Avant-Poste A, 2 = Avant-Poste B
        public GameObject behemothPrefab;
        public GameObject broodQueenPrefab;
        public GameObject[] royalGuardPrefabs;

        [Header("DCA / Artilleries (6 Batteries + 4 par Base en Conquête)")]
        public Transform[] dcaSpawnPoints;
        public GameObject dcaBatteryPrefab;
        public bool allOutpostsConquered = false;

        [Header("Vols Offensifs Arrière-Carte (Actifs jusqu'à prise d'un Avant-Poste)")]
        public SwarmMapWaypoint[] offensiveRearFlyerPoints;
        public float offensiveFlyerSlowRefillInterval = 55f;

        [Header("Recettes de Groupes Configurables par Planète")]
        public List<SwarmGroupRecipe> planetGroupRecipes = new List<SwarmGroupRecipe>();

        [Header("Cycles & Ambiance Audio Jour / Nuit")]
        public float dayDispatchInterval = 180f;
        public float nightDispatchInterval = 110f;
        public float nightSoloSpawnInterval = 45f;
        public AudioSource ambientMusicSource;
        public AudioClip dayAmbientTrack;
        public AudioClip nightAmbientTrack;

        [Header("État Temps Réel")]
        public bool isNightAssaultMode = false;
        public bool isQuietNightBeforeFinalAssault = false;
        public bool isHiveInTotalDefenseMode = false;

        public event Action OnPlanetHiveDefeated;

        private readonly List<SwarmMapWaypoint> _mainSwarmStarts = new List<SwarmMapWaypoint>();
        private readonly List<SwarmMapWaypoint> _soloHunterStarts = new List<SwarmMapWaypoint>();
        private readonly List<GameObject> _trackedDayUnits = new List<GameObject>();
        private readonly List<GameObject> _trackedRearFlyers = new List<GameObject>();
        private float _nextDispatchTime, _nextNightSoloTime, _nextAntiSoloCheckTime, _nextRearFlyerTime;
        private bool _hiveDestroyed = false;

        private void Awake() { Instance = this; }

        private void Start()
        {
            ScanCurrentMapTopology();
            SpawnInitialDcaBatteries();
            InitializePlanetConquestGarrisons();

            if (DualTimePlanetClock.Instance != null)
                DualTimePlanetClock.Instance.OnEarthDawnTriggered += _ => OnMorningDawnRoutine();
            if (UniversalPlanetaryClock.Instance != null)
                UniversalPlanetaryClock.Instance.OnNewDawnReached += OnMorningDawnRoutine;

            _nextDispatchTime = Time.time + 8f;
            _nextRearFlyerTime = Time.time + 15f;
            _nextAntiSoloCheckTime = Time.time + 5f;
            SwitchAmbientTrack(false);
        }

        private void InitializePlanetConquestGarrisons()
        {
            bool isConquest = PlanetMapDescriptor.Current != null && PlanetMapDescriptor.Current.startsWithHotLandingAssault;
            if (!isConquest || baseMobSpawnPoints == null) return;

            for (int b = 0; b < baseMobSpawnPoints.Length; b++)
            {
                if (baseMobSpawnPoints[b] == null) continue;
                Vector3 center = baseMobSpawnPoints[b].position;

                // 4 Artilleries espacées à < 500m autour de la base (hors quota de concentration)
                List<Vector3> placedArtillery = new List<Vector3>();
                for (int a = 0; a < 4; a++)
                {
                    Vector3 candidate = center;
                    for (int attempt = 0; attempt < 15; attempt++)
                    {
                        Vector2 rnd = UnityEngine.Random.insideUnitCircle * 460f;
                        candidate = center + new Vector3(rnd.x, 0f, rnd.y);
                        bool tooClose = false;
                        for (int p = 0; p < placedArtillery.Count; p++)
                            if (Vector3.Distance(candidate, placedArtillery[p]) < 120f) tooClose = true;
                        if (!tooClose) break;
                    }
                    placedArtillery.Add(candidate);
                    if (dcaBatteryPrefab != null) Instantiate(dcaBatteryPrefab, candidate, Quaternion.identity);
                }

                // Centre de base : 1 Béhémoth + 1 Reine + 2 escouades en formation défensive
                if (behemothPrefab != null) Instantiate(behemothPrefab, center, Quaternion.identity);
                if (broodQueenPrefab != null) Instantiate(broodQueenPrefab, center + Vector3.back * 3f, Quaternion.identity);
                SwarmGroupRecipe defSquad = PickRecipeByRole(SwarmCompositionRole.DayPatrolGroup);
                for (int s = 0; s < 2; s++) SpawnRecipeAtPosition(defSquad, center + Vector3.right * ((s == 0 ? -1 : 1) * 6f), null, false);
            }
        }
		public void ScanCurrentMapTopology()
        {
            _mainSwarmStarts.Clear(); _soloHunterStarts.Clear();
            SwarmMapWaypoint[] nodes = FindObjectsByType<SwarmMapWaypoint>();
            for (int i = 0; i < nodes.Length; i++)
            {
                var wp = nodes[i]; if (wp == null) continue;
                if (wp.isRouteStartPoint)
                {
                    if (wp.tactic == SwarmRouteTactic.MainSwarm) _mainSwarmStarts.Add(wp);
                    else if (wp.tactic == SwarmRouteTactic.SoloHunter) _soloHunterStarts.Add(wp);
                }
            }
        }

        private void SpawnInitialDcaBatteries()
        {
            if (dcaSpawnPoints == null || dcaBatteryPrefab == null) return;
            for (int i = 0; i < dcaSpawnPoints.Length; i++)
                if (dcaSpawnPoints[i] != null) Instantiate(dcaBatteryPrefab, dcaSpawnPoints[i].position, dcaSpawnPoints[i].rotation);
        }

        public bool AreAllDcaDestroyed()
        {
            for (int i = 0; i < EnemyDcaBattery.AllBatteries.Count; i++)
                if (EnemyDcaBattery.AllBatteries[i] != null && !EnemyDcaBattery.AllBatteries[i].IsDestroyed) return false;
            return true;
        }

        private bool IsAnyOutpostCapturedByHumans()
        {
            if (OutpostAndLandingDirector.Instance == null) return allOutpostsConquered;
            var ops = OutpostAndLandingDirector.Instance.outposts;
            for (int i = 0; i < ops.Length; i++)
                if (ops[i].isControlledByHumans) return true;
            return false;
        }

        private bool IsMainBaseCapturedInConquest()
        {
            bool isConquest = PlanetMapDescriptor.Current != null && PlanetMapDescriptor.Current.startsWithHotLandingAssault;
            if (!isConquest) return true;
            if (OutpostAndLandingDirector.Instance == null) return true;
            return OutpostAndLandingDirector.Instance.currentPhase == PlanetCampaignPhase.ActiveFrontline;
        }

        private void OnMorningDawnRoutine()
        {
            isQuietNightBeforeFinalAssault = false;
            if (AreAllDcaDestroyed() && allOutpostsConquered)
            {
                HighCommandAndMorningUpgrades.Instance?.UnlockFinalHiveAssaultProposal();
                return;
            }
            if (dcaSpawnPoints == null || dcaBatteryPrefab == null) return;
            for (int i = 0; i < dcaSpawnPoints.Length; i++)
            {
                if (dcaSpawnPoints[i] == null) continue;
                bool occupied = false;
                for (int b = 0; b < EnemyDcaBattery.AllBatteries.Count; b++)
                    if (EnemyDcaBattery.AllBatteries[b] != null && !EnemyDcaBattery.AllBatteries[b].IsDestroyed && Vector3.Distance(EnemyDcaBattery.AllBatteries[b].transform.position, dcaSpawnPoints[i].position) < 8f)
                        occupied = true;
                if (!occupied) { Instantiate(dcaBatteryPrefab, dcaSpawnPoints[i].position, dcaSpawnPoints[i].rotation); break; }
            }
        }

        public void ActivateHiveTotalDefenseMode()
        {
            if (isHiveInTotalDefenseMode) return;
            isHiveInTotalDefenseMode = true;
            SwarmGroupRecipe defRecipe = PickRecipeByRole(SwarmCompositionRole.DayPatrolGroup);
            for (int i = 0; i < _mainSwarmStarts.Count; i++) SpawnRecipeAlongRoute(defRecipe, _mainSwarmStarts[i], false);
            SwarmGroupRecipe soloRecipe = PickRecipeByRole(SwarmCompositionRole.SoloDayTracker);
            for (int i = 0; i < _soloHunterStarts.Count; i++) SpawnRecipeAlongRoute(soloRecipe, _soloHunterStarts[i], false);
        }

        private void Update()
        {
            if (_hiveDestroyed) return;
            if (mainHiveHealth != null && mainHiveHealth.IsDead) { _hiveDestroyed = true; OnPlanetHiveDefeated?.Invoke(); return; }
            UpdateDayNightState();
            if (isHiveInTotalDefenseMode || isQuietNightBeforeFinalAssault) return;

            if (!IsAnyOutpostCapturedByHumans() && offensiveRearFlyerPoints != null && offensiveRearFlyerPoints.Length > 0 && Time.time >= _nextRearFlyerTime)
            {
                _nextRearFlyerTime = Time.time + offensiveFlyerSlowRefillInterval;
                _trackedRearFlyers.RemoveAll(f => f == null);
                if (_trackedRearFlyers.Count < offensiveRearFlyerPoints.Length * 3)
                {
                    SwarmMapWaypoint wp = offensiveRearFlyerPoints[UnityEngine.Random.Range(0, offensiveRearFlyerPoints.Length)];
                    SwarmGroupRecipe flyerRecipe = PickRecipeByRole(SwarmCompositionRole.OffensiveRearFlyer) ?? PickRecipeByRole(SwarmCompositionRole.NightAirRaidSquad);
                    SpawnRecipeAtPosition(flyerRecipe, wp.transform.position, wp, true, _trackedRearFlyers);
                }
            }

            if (!IsMainBaseCapturedInConquest()) return;

            if (Time.time >= _nextDispatchTime)
            {
                _nextDispatchTime = Time.time + (isNightAssaultMode ? nightDispatchInterval : dayDispatchInterval);
                if (isNightAssaultMode) ExecuteNightCycle(); else ExecuteDayCycle();
            }
            if (isNightAssaultMode && Time.time >= _nextNightSoloTime)
            {
                _nextNightSoloTime = Time.time + nightSoloSpawnInterval;
                if (_soloHunterStarts.Count > 0) SpawnRecipeAlongRoute(PickRecipeByRole(SwarmCompositionRole.SoloNightBehemoth), _soloHunterStarts[UnityEngine.Random.Range(0, _soloHunterStarts.Count)], false);
            }
            if (Time.time >= _nextAntiSoloCheckTime) { _nextAntiSoloCheckTime = Time.time + 8f; EnforceAntiSoloDefense(); }
        }

        private void UpdateDayNightState()
        {
            bool night = DualTimePlanetClock.Instance != null ? DualTimePlanetClock.Instance.IsLocalPlanetNight()
                : (UniversalPlanetaryClock.Instance != null && UniversalPlanetaryClock.Instance.IsNightTime());
            if (night != isNightAssaultMode)
            {
                isNightAssaultMode = night;
                isQuietNightBeforeFinalAssault = isNightAssaultMode && AreAllDcaDestroyed() && allOutpostsConquered;
                SwitchAmbientTrack(isNightAssaultMode);
            }
        }

        private void SwitchAmbientTrack(bool night)
        {
            if (ambientMusicSource != null && (night ? nightAmbientTrack : dayAmbientTrack) != null)
            { ambientMusicSource.clip = night ? nightAmbientTrack : dayAmbientTrack; ambientMusicSource.loop = true; ambientMusicSource.Play(); }
        }

        private void ExecuteDayCycle()
        {
            _trackedDayUnits.RemoveAll(u => u == null);
            if (_mainSwarmStarts.Count > 0 && _trackedDayUnits.Count <= 24)
                SpawnRecipeAlongRoute(PickRecipeByRole(SwarmCompositionRole.DayPatrolGroup), _mainSwarmStarts[UnityEngine.Random.Range(0, _mainSwarmStarts.Count)], true);
            if (_soloHunterStarts.Count > 0)
                SpawnRecipeAlongRoute(PickRecipeByRole(SwarmCompositionRole.SoloDayTracker), _soloHunterStarts[UnityEngine.Random.Range(0, _soloHunterStarts.Count)], true);
        }

        private void ExecuteNightCycle()
        {
            for (int i = 0; i < _mainSwarmStarts.Count; i++)
                SpawnRecipeAlongRoute(PickRecipeByRole(SwarmCompositionRole.NightAssaultGroup), _mainSwarmStarts[i], false);
            if (_mainSwarmStarts.Count > 0)
                SpawnRecipeAlongRoute(PickRecipeByRole(SwarmCompositionRole.NightAirRaidSquad), _mainSwarmStarts[UnityEngine.Random.Range(0, _mainSwarmStarts.Count)], false);
        }

        private void SpawnRecipeAlongRoute(SwarmGroupRecipe r, SwarmMapWaypoint start, bool track)
        {
            if (start != null) SpawnRecipeAtPosition(r, start.transform.position, start, track);
        }

        private void SpawnRecipeAtPosition(SwarmGroupRecipe r, Vector3 origin, SwarmMapWaypoint startWp, bool track, List<GameObject> customTracker = null)
        {
            if (r == null || r.unitPrefabs == null || r.unitPrefabs.Length == 0) return;
            int n = UnityEngine.Random.Range(r.minGroupSize, r.maxGroupSize + 1);
            List<SwarmCreatureAgent> spawnedAgents = new List<SwarmCreatureAgent>();
            int i = 0;
while (i != n)
{
GameObject p = r.unitPrefabs[UnityEngine.Random.Range(0, r.unitPrefabs.Length)];
if (p != null)
{
Vector3 pos = origin + new Vector3(UnityEngine.Random.Range(-4f, 4f), 0f, UnityEngine.Random.Range(-4f, 4f));
GameObject u = Instantiate(p, pos, Quaternion.identity);
if (track) (customTracker ?? _trackedDayUnits).Add(u);
var ag = u.GetComponent("SwarmCreatureAgent") as SwarmCreatureAgent;
if (ag != null) spawnedAgents.Add(ag);
}
i++;
}
            
            if (SwarmManager.Instance != null && spawnedAgents.Count > 0)
                SwarmManager.Instance.CreateConfiguredGroup(TacticalFormationPreset.ShieldWallPhalanx, GroupCombatStance.AggressiveAssault, startWp, spawnedAgents);
        }

        private SwarmGroupRecipe PickRecipeByRole(SwarmCompositionRole role)
        {
            var matches = planetGroupRecipes.FindAll(x => x != null && x.role == role);
            return matches.Count == 0 ? null : matches[UnityEngine.Random.Range(0, matches.Count)];
        }

        private void EnforceAntiSoloDefense()
        {
            if (royalGuardPrefabs == null || royalGuardPrefabs.Length == 0) return;
            int humans = 0;
            for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
            {
                SwarmTargetTag t = SwarmTargetTag.AllTargets[i];
                if (t != null && t.gameObject.activeInHierarchy && Vector3.Distance(transform.position, t.transform.position) <= GameConstants.K_HIVE_ANTI_SOLO_DEFENSE_RADIUS)
                    humans++;
            }
            if (humans > 0 && humans <= 5)
            {
                for (int i = 0; i < 4; i++)
                {
                    GameObject guard = royalGuardPrefabs[UnityEngine.Random.Range(0, royalGuardPrefabs.Length)];
                    Vector3 pos = transform.position + new Vector3(UnityEngine.Random.Range(-10f, 10f), 0f, UnityEngine.Random.Range(-10f, 10f));
                    Instantiate(guard, pos, Quaternion.identity);
                }
            }
        }
    }
}