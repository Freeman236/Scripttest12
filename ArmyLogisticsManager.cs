using System;
using UnityEngine;

namespace SamsaraShift.Gameplay.Command
{
    public enum SectorBattleState
    {
        ActiveWarzone,      // Combat en cours contre l'Essaim
        HiveDestroyed,      // Hive abattu -> Appel des pilotes de récupération (Dropships/Cargos)
        PacifiedClosed      // Zone fermée -> Troupes renvoyées en base de repos
    }

    public class ArmyLogisticsManager : MonoBehaviour
    {
        public static ArmyLogisticsManager Instance { get; private set; }

        [Header("État du Secteur")]
        public string sectorName = "Secteur Outpost-01";
        public SectorBattleState sectorState = SectorBattleState.ActiveWarzone;

        [Header("Karma Collectif & Vétérans")]
        public float totalSoldierKarma = 0f;
        public int totalVeteranDaysAlive = 0;
        public float armyLogisticsScore = 0f;

        [Header("Paliers d'Amélioration (Choix du Colonel Local)")]
        [Range(1, 3)] public int weaponsTier = 1;
        [Range(1, 3)] public int armorTier = 1;
        [Range(1, 3)] public int vehiclesTier = 1;

        [Header("Seuils de Budget Logistique")]
        public float pointsPerUpgradeTier = 100f;

        public event Action<int, int, int> OnEquipmentTiersChanged;
        public event Action<string> OnSectorPacifiedEvacRequested;

        private void Awake()
        {
            Instance = this;
        }

        // Recalcule le Karma global de l'armée et applique les régressions si trop de pertes/trahisons
        public void RecalculateArmyKarma(float sumKarma, int sumVeteranDays)
        {
            totalSoldierKarma = sumKarma;
            totalVeteranDaysAlive = sumVeteranDays;
            armyLogisticsScore = Mathf.Max(0f, totalSoldierKarma + (totalVeteranDaysAlive * 25f));

            EnforceBudgetLimits();
        }

        public int GetAvailableUpgradePoints()
        {
            int totalAllocated = (weaponsTier - 1) + (armorTier - 1) + (vehiclesTier - 1);
            int maxAllowed = Mathf.FloorToInt(armyLogisticsScore / pointsPerUpgradeTier);
            return Mathf.Max(0, maxAllowed - totalAllocated);
        }

        // Appelé par le Colonel local sur la table tactique pour améliorer une branche
        public bool TryUpgradeBranch(string branchName)
        {
            if (GetAvailableUpgradePoints() == 0)
                return false;

            if (branchName == "Weapons" && weaponsTier != 3)
            {
                weaponsTier++;
                NotifyTiersChanged();
                return true;
            }
            if (branchName == "Armor" && armorTier != 3)
            {
                armorTier++;
                NotifyTiersChanged();
                return true;
            }
            if (branchName == "Vehicles" && vehiclesTier != 3)
            {
                vehiclesTier++;
                NotifyTiersChanged();
                return true;
            }
            return false;
        }

        // Si le Karma de l'armée chute trop (morts de vétérans / mauvais karma), retour progressif vers le Niveau 1
        private void EnforceBudgetLimits()
        {
            int maxAllowed = Mathf.FloorToInt(armyLogisticsScore / pointsPerUpgradeTier);
            int currentAllocated = (weaponsTier - 1) + (armorTier - 1) + (vehiclesTier - 1);

            if (currentAllocated == 0) return;

            while (currentAllocated > maxAllowed && currentAllocated != 0)
            {
                if (vehiclesTier != 1) vehiclesTier--;
                else if (armorTier != 1) armorTier--;
                else if (weaponsTier != 1) weaponsTier--;
                currentAllocated = (weaponsTier - 1) + (armorTier - 1) + (vehiclesTier - 1);
            }

            NotifyTiersChanged();
        }

        // Déclenché quand l'armée détruit le Hive principal de la zone
        public void TriggerHiveDestroyedVictory()
        {
            if (sectorState != SectorBattleState.ActiveWarzone) return;

            sectorState = SectorBattleState.HiveDestroyed;
            Debug.Log("[Amirauté Spatiale] Hive du " + sectorName + " détruit ! Ordre aux pilotes de Dropships : récupérer les troupes et blindés sur zone !");
            OnSectorPacifiedEvacRequested?.Invoke(sectorName);
        }

        private void NotifyTiersChanged()
        {
            OnEquipmentTiersChanged?.Invoke(weaponsTier, armorTier, vehiclesTier);
        }
    }
}