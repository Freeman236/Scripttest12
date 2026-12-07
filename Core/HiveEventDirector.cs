using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public class HiveEventDirector : MonoBehaviour
    {
        public static HiveEventDirector Instance { get; private set; }

        [SerializeField] private HiveMapRulesTable mapRules;
        [SerializeField] private Transform[] mapLaneSpawnPoints; // Tous les chemins de la carte

        public HiveSpecialEventProfile ActiveDailyEvent { get; private set; }
        public bool IsHiveSpawningAllowed { get; private set; } = true;

        public event Action<HiveSpecialEventProfile> OnDailyHiveEventSelected;
        public event Action<GameObject, int, SwarmFormationType, float, Transform> OnSpawnDefectWaveOnLane;
        public event Action<GameObject, int, Transform> OnSpawnStandardOrFrenzyGroup;
        public event Action<GameObject, Transform> OnSpawnSoloCreature;

        private float _groupTimer;
        private float _soloTimer;
        private float _lastDefectSpawnHour = -1f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            if (DailyWarCycleDirector.Instance != null)
            {
                DailyWarCycleDirector.Instance.OnHiveStopSpawning += () => IsHiveSpawningAllowed = false;
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 += HandleStartNewHiveDay0800;
            }
            RollDailyHiveEvent();
        }

        private void HandleStartNewHiveDay0800(List<PlayerWarProfile> s, List<PlayerWarProfile> r)
        {
            IsHiveSpawningAllowed = true;
            _lastDefectSpawnHour = -1f;
            RollDailyHiveEvent();
        }

        public void RollDailyHiveEvent()
        {
            ActiveDailyEvent = null;
            if (mapRules == null) return;
            foreach (var ev in mapRules.specialEvents)
            {
                if (UnityEngine.Random.value <= ev.dailyTriggerProbability) { ActiveDailyEvent = ev; break; }
            }
            OnDailyHiveEventSelected?.Invoke(ActiveDailyEvent);
        }

        private void Update()
        {
            if (!IsHiveSpawningAllowed || mapRules == null || mapLaneSpawnPoints == null || mapLaneSpawnPoints.Length == 0) return;

            if (ActiveDailyEvent != null && ActiveDailyEvent.eventType == HiveEventType.SpawningDefect)
            {
                float h = DailyWarCycleDirector.Instance != null ? DailyWarCycleDirector.Instance.CurrentGameHour : 0f;
                if (_lastDefectSpawnHour < 0f || ((h - _lastDefectSpawnHour + 24f) % 24f) >= ActiveDailyEvent.spawnIntervalGameHours)
                {
                    _lastDefectSpawnHour = h;
                    foreach (var lane in mapLaneSpawnPoints)
                        OnSpawnDefectWaveOnLane?.Invoke(ActiveDailyEvent.exclusiveCreaturePrefab, ActiveDailyEvent.waveGroupSize, ActiveDailyEvent.formation, ActiveDailyEvent.leapAttackRangeMeters, lane);
                }
                return;
            }

            bool isFrenzy = ActiveDailyEvent != null && ActiveDailyEvent.eventType == HiveEventType.Frenzy;
            float gInterval = mapRules.baseGroupSpawnIntervalSeconds / (isFrenzy ? ActiveDailyEvent.groupSpawnRateMultiplier : 1f);
            float sInterval = mapRules.baseSoloSpawnIntervalSeconds / (isFrenzy ? ActiveDailyEvent.soloSpawnRateMultiplier : 1f);
            int gSize = Mathf.RoundToInt(mapRules.baseGroupSize * (isFrenzy ? ActiveDailyEvent.groupSizeMultiplier : 1f));

            _groupTimer += Time.deltaTime;
            if (_groupTimer >= gInterval && mapRules.standardGroupPrefabs.Count > 0)
            {
                _groupTimer = 0f;
                var prefab = mapRules.standardGroupPrefabs[UnityEngine.Random.Range(0, mapRules.standardGroupPrefabs.Count)];
                OnSpawnStandardOrFrenzyGroup?.Invoke(prefab, gSize, mapLaneSpawnPoints[UnityEngine.Random.Range(0, mapLaneSpawnPoints.Length)]);
            }

            _soloTimer += Time.deltaTime;
            if (_soloTimer >= sInterval && mapRules.standardSoloPrefabs.Count > 0)
            {
                _soloTimer = 0f;
                var prefab = mapRules.standardSoloPrefabs[UnityEngine.Random.Range(0, mapRules.standardSoloPrefabs.Count)];
                OnSpawnSoloCreature?.Invoke(prefab, mapLaneSpawnPoints[UnityEngine.Random.Range(0, mapLaneSpawnPoints.Length)]);
            }
        }
    }
}