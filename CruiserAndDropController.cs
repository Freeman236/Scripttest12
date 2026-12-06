using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Squad;
using SamsaraShift.Vehicles;

namespace SamsaraShift.Command
{
    public enum DropOperationType { ReinforcementsAutoScale, SealCommandoInsert, SupplyCrateDrop }

    public class CruiserAndDropController : MonoBehaviour
    {
        public static CruiserAndDropController Instance { get; private set; }

        [Header("Flotte Aérienne Rattachée au Croiseur")]
        public int availableLightTransports = 4;
        public int availableHeavyTransports = 2;
        public int availableFighters = 2;
        public int availableBombers = 1;

        [Header("Cooldowns Opérations Orbitales")]
        public float supplyDropCooldown = 120f;
        private float _nextSupplyDropReadyTime;

        private void Awake() { Instance = this; }

        // L'Amiral lance un largage de renforts : Transport Léger (<=8) ou Transport Lourd (>8)
        public bool TryLaunchReinforcementDrop(Vector3 dropZonePosition, out bool usedHeavyTransport, out int soldiersDeployed)
        {
            usedHeavyTransport = false;
            soldiersDeployed = 0;
            if (HumanForceManager.Instance == null || HumanForceManager.Instance.cruiserWaitingReinforcementsCount <= 0)
                return false;

            soldiersDeployed = HumanForceManager.Instance.DispatchCruiserReinforcements(out usedHeavyTransport);
            string shipType = usedHeavyTransport ? "Transport Aérien Lourd" : "Transport Aérien Léger";
            Debug.Log("[CROISEUR AMIRAL] Déploiement de " + soldiersDeployed + " soldats via " + shipType + " vers " + dropZonePosition);
            return true;
        }

        // Largage tactique réservé aux 2 escouades SEAL (4 hommes par escouade)
        public bool TryLaunchSealInsertion(Vector3 stealthDropZone)
        {
            if (availableLightTransports <= 0) return false;
            Debug.Log("[CROISEUR AMIRAL] Insertion furtive escouade SEAL (4 opérateurs) vers " + stealthDropZone);
            return true;
        }

        // Largage de caisse de ravitaillement (munitions & kits médicaux)
        public bool TryDropSupplyCrate(Vector3 targetZone)
        {
            if (Time.time < _nextSupplyDropReadyTime) return false;
            _nextSupplyDropReadyTime = Time.time + supplyDropCooldown;
            Debug.Log("[CROISEUR AMIRAL] Caisse de ravitaillement larguée sur " + targetZone);
            return true;
        }

        // Appelé lorsqu'un Chasseur, Bombardier ou Transport s'arrime au Croiseur (ou atterrit à la Base)
        public void DockAircraftForRepairAndReviveGunners(GameObject aircraftRoot)
        {
            if (aircraftRoot == null) return;
            TurretComponentHealth[] turrets = aircraftRoot.GetComponentsInChildren<TurretComponentHealth>(true);
            for (int i = 0; i < turrets.Length; i++)
                turrets[i].RepairTurretAndReviveGunnerAtDock();
        }
    }
}