using System;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum CommanderBranchType { ColonelInfantry, GeneralArmor, AdmiralFleet }

    public class ArmyAndSurvivalUpgradesManager : MonoBehaviour
    {
        public static ArmyAndSurvivalUpgradesManager Instance { get; private set; }

        [Header("Paliers de Karma Total d'Armée")]
        [SerializeField] private float karmaStepPerArmyPoint = 5000f;
        [SerializeField] private int maxArmyLevelsPerCommander = 9;

        // Points gagnés via Mission Spéciale SEALs (+1 par corps, gardés jusqu'à fin de carte)
        private int _sealBonusPointsColonel;
        private int _sealBonusPointsGeneral;
        private int _sealBonusPointsAdmiral;

        // Paliers actuels issus du TotalArmyKarma (réversibles si le Karma baisse)
        public int CurrentKarmaArmyPoints { get; private set; }

        // Niveaux achetés (3 branches x 3 rangs = 9 max par commandant)
        private readonly int[] _colonelBranches = new int[3]; // 0: Armes, 1: Armure +10%, 2: PV +10%
        private readonly int[] _generalBranches = new int[3]; // 0: Artillerie +5%, 1: Blindés +5/+5%, 2: Transports Sol +5/+5%
        private readonly int[] _admiralBranches = new int[3]; // 0: Orbitale +5%, 1: Chasseurs/Bomb +5/+5%, 2: Transports Air +5/+5%

        public event Action OnArmyUpgradesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            if (KarmaChaosManager.Instance != null)
                KarmaChaosManager.Instance.OnTotalArmyKarmaUpdated += HandleTotalArmyKarmaUpdated;
        }

        private void OnDestroy()
        {
            if (KarmaChaosManager.Instance != null)
                KarmaChaosManager.Instance.OnTotalArmyKarmaUpdated -= HandleTotalArmyKarmaUpdated;
        }

        public void ResetBattleArmyUpgrades()
        {
            _sealBonusPointsColonel = _sealBonusPointsGeneral = _sealBonusPointsAdmiral = 0;
            Array.Clear(_colonelBranches, 0, 3);
            Array.Clear(_generalBranches, 0, 3);
            Array.Clear(_admiralBranches, 0, 3);
            OnArmyUpgradesChanged?.Invoke();
        }

        public void GrantSealSpecialMissionArmyPoint()
        {
            _sealBonusPointsColonel++;
            _sealBonusPointsGeneral++;
            _sealBonusPointsAdmiral++;
            OnArmyUpgradesChanged?.Invoke();
        }

        #region Upgrades Individuels de Survie (3 + 1 + 1 = 5 max)

        public bool UnlockPlayerSurvivalUpgrade(PlayerWarProfile p, int branchIndex)
        {
            if (p == null) return false;
            if (branchIndex == 0 && p.survivalBranch1Rank < 3) { p.survivalBranch1Rank++; return true; }
            if (branchIndex == 1 && !p.survivalBranch2Unlocked) { p.survivalBranch2Unlocked = true; return true; }
            if (branchIndex == 2 && !p.survivalBranch3Unlocked) { p.survivalBranch3Unlocked = true; return true; }
            return false;
        }
		#endregion
		#region Upgrades Permanents d'Armée (3 x 3 = 9 max, réversibles sur paliers Karma)

        private void HandleTotalArmyKarmaUpdated(float totalKarma)
        {
            int newKarmaPoints = karmaStepPerArmyPoint > 0f
                ? Mathf.Clamp(Mathf.FloorToInt(totalKarma / karmaStepPerArmyPoint), 0, maxArmyLevelsPerCommander)
                : 0;

            if (newKarmaPoints == CurrentKarmaArmyPoints) return;
            CurrentKarmaArmyPoints = newKarmaPoints;

            // Si le Karma baisse sous un palier, on désactive automatiquement les derniers niveaux achetés en surplus
            TrimBranchArrayToCap(_colonelBranches, GetTotalUnlockedCap(CommanderBranchType.ColonelInfantry));
            TrimBranchArrayToCap(_generalBranches, GetTotalUnlockedCap(CommanderBranchType.GeneralArmor));
            TrimBranchArrayToCap(_admiralBranches, GetTotalUnlockedCap(CommanderBranchType.AdmiralFleet));

            OnArmyUpgradesChanged?.Invoke();
        }

        private void TrimBranchArrayToCap(int[] branches, int maxAllowedTotal)
        {
            int currentSum = branches[0] + branches[1] + branches[2];
            for (int b = 2; b >= 0 && currentSum > maxAllowedTotal; b--)
            {
                while (branches[b] > 0 && currentSum > maxAllowedTotal)
                {
                    branches[b]--;
                    currentSum--;
                }
            }
        }

        public int GetTotalUnlockedCap(CommanderBranchType commander)
        {
            int sealPts = commander == CommanderBranchType.ColonelInfantry ? _sealBonusPointsColonel
                        : commander == CommanderBranchType.GeneralArmor ? _sealBonusPointsGeneral
                        : _sealBonusPointsAdmiral;
            return Mathf.Clamp(CurrentKarmaArmyPoints + sealPts, 0, maxArmyLevelsPerCommander);
        }

        public int GetAvailablePointsToSpend(CommanderBranchType commander)
        {
            int[] arr = GetArrayForCommander(commander);
            int spent = arr[0] + arr[1] + arr[2];
            return Mathf.Max(0, GetTotalUnlockedCap(commander) - spent);
        }

        public bool TryBuyCommanderBranchUpgrade(CommanderBranchType commander, int branchIndex)
        {
            if (branchIndex < 0 || branchIndex > 2) return false;
            if (GetAvailablePointsToSpend(commander) <= 0) return false;

            int[] arr = GetArrayForCommander(commander);
            if (arr[branchIndex] >= 3) return false;

            arr[branchIndex]++;
            OnArmyUpgradesChanged?.Invoke();
            return true;
        }

        public int GetCommanderBranchLevel(CommanderBranchType commander, int branchIndex)
        {
            if (branchIndex < 0 || branchIndex > 2) return 0;
            return GetArrayForCommander(commander)[branchIndex];
        }

        private int[] GetArrayForCommander(CommanderBranchType commander)
        {
            return commander == CommanderBranchType.ColonelInfantry ? _colonelBranches
                 : commander == CommanderBranchType.GeneralArmor ? _generalBranches
                 : _admiralBranches;
        }

        #endregion
    }
}