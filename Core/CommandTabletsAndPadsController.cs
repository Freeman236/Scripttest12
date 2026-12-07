using System;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum StrategicMissionType
    {
        // Colonel (Infanterie)
        InfantryRecon, InfantryAttackMarkedTarget, InfantryGeneralAssault,
        // Général (Artillerie & Blindés)
        ArtilleryBarrage, ArmorRecon, ArmorAttackMarkedTarget, ArmorTotalAssault,
        // Amiral (Espace, Air & SEALs)
        OrbitalStrike, SealSpecialSkirmish, BomberStrikeMarkedTarget, SealGeneralAssault
    }

    [Serializable]
    public class ActiveStrategicOrder
    {
        public string orderId;
        public StrategicMissionType missionType;
        public string commanderPlayerId;
        public int sourceOutpostIndex; // 0 = Haut/Nord, 1 = Bas/Sud
        public Vector3 targetPosition;
        public int targetEntityId;
        public bool isCompleted;
    }

    public class CommandTabletsAndPadsController : MonoBehaviour
    {
        public static CommandTabletsAndPadsController Instance { get; private set; }

        [Header("Cooldowns & Paramètres Officiers")]
        [SerializeField] private int sealSpecialMissionCooldownDays = 2;
        [SerializeField] private float captainWarCryDuration = 10f;
        [SerializeField] private float captainWarCryFireRateBonus = 0.33f;
        [SerializeField] private float captainWarCryCooldown = 180f; // 3 min (2-5 min)
        [SerializeField] private float sergeantTargetBonusDuration = 10f;
        [SerializeField] private float sergeantTargetDamageBonus = 0.10f;
        [SerializeField] private int sergeantTargetKillBonusPoints = 10;

        private int _lastSealSpecialMissionDay = -99;
        private readonly System.Collections.Generic.Dictionary<string, float> _captainWarCryReadyTime = new System.Collections.Generic.Dictionary<string, float>();

        public bool IsGeneralAICommanderActive { get; set; }
        public bool IsAdmiralAICommanderActive { get; set; }
        public bool IsColonelAICommanderActive { get; set; }

        public event Action<ActiveStrategicOrder> OnStrategicOrderIssued;
        public event Action<string, Vector3, float, float> OnCaptainWarCryActivated; // (captainId, pos, bonus, duration)
        public event Action<int, Vector3, int, float, int> OnSergeantPriorityTargetMarked; // (squadIdx, pos, targetId, dmgBonus, pts)

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public bool CanColonelUseBaseScreen()
        {
            if (OutpostConquestManager.Instance == null) return true;
            // Si un avant-poste est perdu, le Colonel perd l'accès à son écran de base et bascule sur son pad (Reprise d'Avant-Poste)
            return OutpostConquestManager.Instance.IsOutpostActive(0) && OutpostConquestManager.Instance.IsOutpostActive(1);
        }

        public bool CanLaunchSealSpecialMission()
        {
            int day = DailyWarCycleDirector.Instance != null ? DailyWarCycleDirector.Instance.CurrentDay : 1;
            return (day - _lastSealSpecialMissionDay) >= sealSpecialMissionCooldownDays;
        }

        public bool IssueStrategicOrder(string commanderId, StrategicMissionType type, int sourceOutpost, Vector3 targetPos, int targetId = -1)
        {
            if (type == StrategicMissionType.InfantryRecon || type == StrategicMissionType.InfantryAttackMarkedTarget || type == StrategicMissionType.InfantryGeneralAssault)
            {
                if (!CanColonelUseBaseScreen()) return false;
            }
            if (type == StrategicMissionType.SealSpecialSkirmish)
            {
                if (!CanLaunchSealSpecialMission()) return false;
                _lastSealSpecialMissionDay = DailyWarCycleDirector.Instance != null ? DailyWarCycleDirector.Instance.CurrentDay : 1;
            }

            var order = new ActiveStrategicOrder
            {
                orderId = Guid.NewGuid().ToString("N"),
                missionType = type,
                commanderPlayerId = commanderId,
                sourceOutpostIndex = sourceOutpost,
                targetPosition = targetPos,
                targetEntityId = targetId
            };
            OnStrategicOrderIssued?.Invoke(order);
            return true;
        }
		public void ResolveStrategicOrder(ActiveStrategicOrder order, bool success)
        {
            if (order == null || order.isCompleted) return;
            order.isCompleted = true;

            if (KarmaChaosManager.Instance != null && !string.IsNullOrEmpty(order.commanderPlayerId))
                KarmaChaosManager.Instance.NotifyCommanderMissionResult(order.commanderPlayerId, success);

            // Récompense de la Mission Spéciale SEALs : +1 point d'upgrade d'armée pour chaque corps
            if (order.missionType == StrategicMissionType.SealSpecialSkirmish && success)
            {
                if (ArmyAndSurvivalUpgradesManager.Instance != null)
                    ArmyAndSurvivalUpgradesManager.Instance.GrantSealSpecialMissionArmyPoint();
            }
        }

        public void TriggerSealEmergencyRecall(ActiveStrategicOrder sealOrder)
        {
            if (sealOrder == null || sealOrder.missionType != StrategicMissionType.SealSpecialSkirmish || sealOrder.isCompleted) return;
            // Repli d'urgence demandé par l'Amiral ou le Chef SEALs : annule sans pénalité de Chaos mais le cooldown de 2 jours reste consommé
            sealOrder.isCompleted = true;
        }

        public bool TryActivateCaptainWarCry(string captainPlayerId, Vector3 captainPosition)
        {
            if (string.IsNullOrEmpty(captainPlayerId)) return false;
            if (_captainWarCryReadyTime.TryGetValue(captainPlayerId, out float readyTime) && Time.time < readyTime)
                return false;

            _captainWarCryReadyTime[captainPlayerId] = Time.time + captainWarCryCooldown;
            OnCaptainWarCryActivated?.Invoke(captainPlayerId, captainPosition, captainWarCryFireRateBonus, captainWarCryDuration);
            return true;
        }

        public void IssueSergeantPriorityTarget(int squadIndex, Vector3 worldPos, int targetEntityId = -1)
        {
            OnSergeantPriorityTargetMarked?.Invoke(squadIndex, worldPos, targetEntityId, sergeantTargetDamageBonus, sergeantTargetKillBonusPoints);
        }

        public void HandleCommanderConnectionState(SoldierRoleId role, bool isConnected)
        {
            // Si un commandant déconnecte, l'IA de remplacement prend le relais jusqu'au prochain Jugement de 08h00
            if (role == SoldierRoleId.General) IsGeneralAICommanderActive = !isConnected;
            else if (role == SoldierRoleId.Admiral) IsAdmiralAICommanderActive = !isConnected;
            else if (role == SoldierRoleId.Colonel) IsColonelAICommanderActive = !isConnected;
        }

        public float SergeantBonusDuration => sergeantTargetBonusDuration;
    }
}