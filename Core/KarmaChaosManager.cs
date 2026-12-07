using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public class KarmaChaosManager : MonoBehaviour
    {
        public static KarmaChaosManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private KarmaChaosRulesTable rules;

        // Événements serveur pour l'UI, la cinématique et les upgrades d'armée
        public event Action<PlayerWarProfile> OnTriggerHiveLarderCinematic;
        public event Action<PlayerWarProfile> OnPlayerRedeemedReturnToCruiser;
        public event Action<float> OnTotalArmyKarmaUpdated;

        private readonly Dictionary<string, PlayerWarProfile> _profiles = new Dictionary<string, PlayerWarProfile>();
        private float _erosionTimer;
        private float _redemptionMinuteTimer;

        public float TotalArmyKarma { get; private set; }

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
            if (rules == null) return;

            // 1. Grignotage du Karma pour les joueurs au-dessus du seuil unique de Chaos
            _erosionTimer += Time.deltaTime;
            if (_erosionTimer >= 5f)
            {
                _erosionTimer = 0f;
                ProcessChaosErosionTick();
            }

            // 2. Érosion lente du Chaos par minute survécue en classe de Rédemption
            _redemptionMinuteTimer += Time.deltaTime;
            if (_redemptionMinuteTimer >= 60f)
            {
                _redemptionMinuteTimer = 0f;
                ProcessRedemptionSurvivalMinute();
            }
        }

        public void RegisterOrUpdateProfile(PlayerWarProfile profile)
        {
            if (profile == null || string.IsNullOrEmpty(profile.playerId)) return;
            _profiles[profile.playerId] = profile;
            RecalculateTotalArmyKarma();
        }

        public PlayerWarProfile GetProfile(string playerId)
        {
            _profiles.TryGetValue(playerId, out var profile);
            return profile;
        }

        public IReadOnlyCollection<PlayerWarProfile> AllProfiles => _profiles.Values;

        #region Gains & Pertes de Karma

        public void AddKarma(string playerId, int amount)
        {
            if (!_profiles.TryGetValue(playerId, out var p) || amount <= 0) return;
            p.karmaPoints += amount;
            RecalculateTotalArmyKarma();
        }

        public void RemoveKarma(string playerId, int amount)
        {
            if (!_profiles.TryGetValue(playerId, out var p) || amount <= 0) return;
            p.karmaPoints = Mathf.Max(0, p.karmaPoints - amount);
            CheckSilentCommanderDestitution(p);
            RecalculateTotalArmyKarma();
        }

        public void NotifyPlayerDied(string playerId, bool wasInVehicleOrAircraft)
        {
            if (!_profiles.TryGetValue(playerId, out var p)) return;

            p.diedDuringCurrentDay = true;
            p.consecutiveDaysSurvived = 0;
            p.ResetSurvivalUpgrades();

            if (wasInVehicleOrAircraft && rules != null)
            {
                RemoveKarma(playerId, rules.karmaPenaltyVehicleLost);
            }
        }

        public void NotifyCorpseAbandoned(string playerId)
        {
            if (rules == null) return;
            RemoveKarma(playerId, rules.karmaPenaltyCorpseAbandoned);
        }

        public void NotifyCommanderMissionResult(string commanderPlayerId, bool success)
        {
            if (rules == null) return;
            if (success)
                AddKarma(commanderPlayerId, rules.karmaCommandMissionSuccess);
            else
                AddChaos(commanderPlayerId, rules.chaosGainCommandMissionFailed);
        }

        #endregion

        #region Chaos, Garde-Manger & Rédemption

        public void AddChaos(string playerId, int amount)
        {
            if (!_profiles.TryGetValue(playerId, out var p) || amount <= 0) return;

            // Première génération de Chaos : déclenchement unique du Garde-Manger de la Ruche
            if (!p.hasExperiencedHiveLarder && !p.isNewRecruitOnAdvancedMap)
            {
                p.hasExperiencedHiveLarder = true;
                OnTriggerHiveLarderCinematic?.Invoke(p);
                return; // Avertissement scénaristique : il revient à son poste sans pénalité cette fois-ci
            }

            p.chaosPoints += amount;
        }

        public void RegisterRedemptionActionSuccess(string playerId)
        {
            if (!_profiles.TryGetValue(playerId, out var p) || !p.isInRedemption || rules == null) return;

            p.chaosPoints = Mathf.Max(0, p.chaosPoints - rules.chaosRemovedPerRedemptionAction);
            if (p.chaosPoints == 0)
            {
                CompleteRedemption(p);
            }
        }

        private void ProcessChaosErosionTick()
        {
            bool dirty = false;
            foreach (var p in _profiles.Values)
            {
                if (p.isInRedemption) continue;

                // Au-dessus du seuil unique : le Chaos ronge progressivement le Karma
                if (p.chaosPoints > rules.chaosTriggerThreshold && p.karmaPoints > 0)
                {
                    p.karmaPoints = Mathf.Max(0, p.karmaPoints - rules.chaosErosionPerTickWhenOverThreshold);
                    CheckSilentCommanderDestitution(p);
                    dirty = true;
                }
            }

            if (dirty) RecalculateTotalArmyKarma();
        }

        private void ProcessRedemptionSurvivalMinute()
        {
            foreach (var p in _profiles.Values)
            {
                if (!p.isInRedemption) continue;

                p.chaosPoints = Mathf.Max(0, p.chaosPoints - rules.chaosRemovedPerMinuteSurvivedInRedemption);
                if (p.chaosPoints == 0)
                {
                    CompleteRedemption(p);
                }
            }
        }

        private void CompleteRedemption(PlayerWarProfile p)
        {
            p.isInRedemption = false;
            // Respawn immédiat au Croiseur dans son affectation d'origine
            OnPlayerRedeemedReturnToCruiser?.Invoke(p);
        }

        private void CheckSilentCommanderDestitution(PlayerWarProfile p)
        {
            if (p.karmaPoints > 0) return;

            bool isTopCommander = p.currentRole == SoldierRoleId.General
                               || p.currentRole == SoldierRoleId.Admiral
                               || p.currentRole == SoldierRoleId.Colonel;

            if (isTopCommander && !p.diedDuringCurrentDay)
            {
                // Destitution silencieuse : marqué mort sans alerte jusqu'au jugement de 08h00
                p.diedDuringCurrentDay = true;
            }
        }

        #endregion

        #region Karma Total d'Armée (70% Troupes + 3 x 10% Élites)

        public void RecalculateTotalArmyKarma()
        {
            float generalKarma = 0f;
            float admiralKarma = 0f;
            float colonelKarma = 0f;
            float troopsSum = 0f;
            int troopCount = 0;

            foreach (var p in _profiles.Values)
            {
                switch (p.currentRole)
                {
                    case SoldierRoleId.General:
                        generalKarma = p.karmaPoints;
                        break;
                    case SoldierRoleId.Admiral:
                        admiralKarma = p.karmaPoints;
                        break;
                    case SoldierRoleId.Colonel:
                        colonelKarma = p.karmaPoints;
                        break;
                    default:
                        troopsSum += p.karmaPoints;
                        troopCount++;
                        break;
                }
            }

            float troopsPart = troopCount > 0 ? (troopsSum / troopCount) * troopCount * 0.70f : 0f;
            float commandersPart = (generalKarma + admiralKarma + colonelKarma) * 0.10f * Mathf.Max(1, troopCount);

            TotalArmyKarma = troopsPart + commandersPart;
            OnTotalArmyKarmaUpdated?.Invoke(TotalArmyKarma);
        }

        public int GetEquipmentKarmaLevel(PlayerWarProfile p)
        {
            if (p == null || rules == null) return 1;
            if (p.karmaPoints >= rules.karmaLevel3Threshold) return 3;
            if (p.karmaPoints >= rules.karmaLevel2Threshold) return 2;
            return 1;
        }

        #endregion
    }
}