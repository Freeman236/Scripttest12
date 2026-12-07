using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum WarDayPhase
    {
        NightCombat,        // 20h00 -> 03h30
        LateNightCleanup,   // 03h30 -> 06h00 (Hive stoppe ses pontes)
        MorningRecall,      // 06h00 -> 08h00 (Repli bases / Croiseur)
        MorningDeployment,  // 08h00 -> 10h00 (Jugement + Rotation aérienne)
        DayOperations       // 10h00 -> 20h00 (Blindés redéployés + Missions)
    }

    public class DailyWarCycleDirector : MonoBehaviour
    {
        public static DailyWarCycleDirector Instance { get; private set; }

        [Header("Configuration Horloge")]
        [SerializeField] private KarmaChaosRulesTable rules;
        [Tooltip("Durée réelle en secondes d'une heure en jeu (ex: 60s = 24 min par jour).")]
        [SerializeField] private float realSecondsPerGameHour = 60f;
        [SerializeField] private float currentGameHour = 8.0f;

        public int CurrentDay { get; private set; } = 1;
        public float CurrentGameHour => currentGameHour;
        public WarDayPhase CurrentPhase { get; private set; } = WarDayPhase.MorningDeployment;

        // Événements de phase pour les systèmes connectés
        public event Action OnHiveStopSpawning;
        public event Action OnGeneralRecall0600;
        public event Action<List<PlayerWarProfile>, List<PlayerWarProfile>> OnDailyJudgment0800; // (survivors, toReassign)
        public event Action<List<PlayerWarProfile>> OnTriggerPurgatoryBattleRoyale;
        public event Action OnArmorRedistribute1000;
        public event Action OnNightfall2000;

        private bool _triggered0330;
        private bool _triggered0600;
        private bool _triggered0800;
        private bool _triggered1000;
        private bool _triggered2000;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (realSecondsPerGameHour <= 0f) return;

            currentGameHour += Time.deltaTime / realSecondsPerGameHour;
            if (currentGameHour >= 24f)
            {
                currentGameHour -= 24f;
                CurrentDay++;
                ResetDailyFlags();
            }

            EvaluateScheduleMilestones();
        }

        private void ResetDailyFlags()
        {
            _triggered0330 = false;
            _triggered0600 = false;
            _triggered0800 = false;
            _triggered1000 = false;
            _triggered2000 = false;
        }

        private void EvaluateScheduleMilestones()
        {
            if (!_triggered0330 && currentGameHour >= 3.5f && currentGameHour < 6f)
            {
                _triggered0330 = true;
                CurrentPhase = WarDayPhase.LateNightCleanup;
                OnHiveStopSpawning?.Invoke();
            }
            else if (!_triggered0600 && currentGameHour >= 6.0f && currentGameHour < 8f)
            {
                _triggered0600 = true;
                CurrentPhase = WarDayPhase.MorningRecall;
                OnGeneralRecall0600?.Invoke();
            }
            else if (!_triggered0800 && currentGameHour >= 8.0f && currentGameHour < 10f)
            {
                _triggered0800 = true;
                CurrentPhase = WarDayPhase.MorningDeployment;
                ExecuteDailyKarmaJudgment0800();
            }
            else if (!_triggered1000 && currentGameHour >= 10.0f && currentGameHour < 20f)
            {
                _triggered1000 = true;
                CurrentPhase = WarDayPhase.DayOperations;
                OnArmorRedistribute1000?.Invoke();
            }
            else if (!_triggered2000 && currentGameHour >= 20.0f)
            {
                _triggered2000 = true;
                CurrentPhase = WarDayPhase.NightCombat;
                OnNightfall2000?.Invoke();
            }
        }

        public void ExecuteDailyKarmaJudgment0800()
        {
            if (KarmaChaosManager.Instance == null || rules == null) return;

            var survivors = new List<PlayerWarProfile>();
            var chaoticPlayers = new List<PlayerWarProfile>();
            var toReassignNormal = new List<PlayerWarProfile>();

            foreach (var p in KarmaChaosManager.Instance.AllProfiles)
            {
                bool isChaotic = p.isInRedemption || p.chaosPoints > rules.chaosTriggerThreshold;

                if (isChaotic)
                {
                    p.isInRedemption = true;
                    p.diedDuringCurrentDay = false;
                    chaoticPlayers.Add(p);
                }
                else if (!p.diedDuringCurrentDay)
                {
                    // Survécu toute la journée sans mourir : titre + bonus + garde son poste
                    p.consecutiveDaysSurvived++;
                    KarmaChaosManager.Instance.AddKarma(p.playerId, rules.karmaSurviveFullDayBonus);
                    survivors.Add(p);
                }
                else
                {
                    // Mort la veille (ou général destitué silencieusement à 0 Karma) -> moulinette
                    p.diedDuringCurrentDay = false;
                    toReassignNormal.Add(p);
                }
            }

            // Gestion des joueurs chaotiques (> 24 = Battle Royale Défensive, sinon Rédemption standard)
            if (chaoticPlayers.Count >= rules.purgatoryBattleRoyaleMinPlayers)
            {
                OnTriggerPurgatoryBattleRoyale?.Invoke(chaoticPlayers);
            }
            else
            {
                for (int i = 0; i < chaoticPlayers.Count; i++)
                {
                    chaoticPlayers[i].currentRole = (i % 2 == 0)
                        ? SoldierRoleId.RedemptionStretcherBearer
                        : SoldierRoleId.RedemptionAmmoSupplier;
                }
            }

            OnDailyJudgment0800?.Invoke(survivors, toReassignNormal);
        }
    }
}