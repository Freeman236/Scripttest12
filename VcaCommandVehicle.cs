using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Command;
using SamsaraShift.Gameplay.World;

namespace SamsaraShift.Vehicles
{
    public class VcaCommandVehicle : MonoBehaviour
    {
        public static VcaCommandVehicle Instance { get; private set; }

        [Header("État Opérationnel & Respawn (2 Jours)")]
        public bool isDestroyed = false;
        public int daysRemainingBeforeRespawn = 0;
        public Transform hqGarageSpawnPoint;
        public float hqRepairRadius = 25f;

        [Header("Équipage Exclusif du Groupe du Général")]
        public string generalPlayerId;
        public string driverGuardPlayerId;
        public readonly List<string> gunnerGuardPlayerIds = new List<string>(3);

        public bool IsGeneralAtCommandPost => !isDestroyed && !string.IsNullOrEmpty(generalPlayerId);
        public bool BlocksNewHiveAssaultMission => isDestroyed;

        private void Awake() { Instance = this; }

        private void Start()
        {
            if (UniversalPlanetaryClock.Instance != null)
                UniversalPlanetaryClock.Instance.OnNewDawnReached += OnNewDayPassed;
			if (DualTimePlanetClock.Instance != null)
                DualTimePlanetClock.Instance.OnEarthDawnTriggered += _ => OnNewDayPassed();
        }

        private void OnDestroy()
        {
            if (UniversalPlanetaryClock.Instance != null)
                UniversalPlanetaryClock.Instance.OnNewDawnReached -= OnNewDayPassed;
			if (DualTimePlanetClock.Instance != null)
                DualTimePlanetClock.Instance.OnEarthDawnTriggered += _ => OnNewDayPassed();
        }

        // Réservé uniquement au Général et à ses 4 Gardes Rapprochés
        public bool TryBoardVca(string playerId, bool isGeneral, bool isGeneralBodyguard)
        {
            if (isDestroyed || (!isGeneral && !isGeneralBodyguard)) return false;

            if (isGeneral)
            {
                generalPlayerId = playerId;
                return true;
            }

            // Le 1er Garde qui monte (hors Général) prend le volant, les 3 suivants prennent les armes
            if (string.IsNullOrEmpty(driverGuardPlayerId))
            {
                driverGuardPlayerId = playerId;
                return true;
            }
            if (gunnerGuardPlayerIds.Count < 3 && !gunnerGuardPlayerIds.Contains(playerId))
            {
                gunnerGuardPlayerIds.Add(playerId);
                return true;
            }
            return false;
        }

        public void OnVcaDestroyed()
        {
            isDestroyed = true;
            daysRemainingBeforeRespawn = 2; // Réapparaît après 2 jours ; bloque l'Attaque du Hive
            generalPlayerId = null;
            driverGuardPlayerId = null;
            gunnerGuardPlayerIds.Clear();
            Debug.Log("[VCA GÉNÉRAL] Détruit ! Réapparition dans 2 jours. Nouvelles missions Attaque du Hive verrouillées.");
        }

        private void OnNewDayPassed()
        {
            if (!isDestroyed || daysRemainingBeforeRespawn <= 0) return;
            daysRemainingBeforeRespawn--;
            if (daysRemainingBeforeRespawn <= 0)
            {
                isDestroyed = false;
                if (hqGarageSpawnPoint != null) transform.position = hqGarageSpawnPoint.position;
                Debug.Log("[VCA GÉNÉRAL] Nouveau blindé de commandement livré au QG !");
            }
        }

        // Réparation et ravitaillement autorisés AU QG SEULEMENT
        public bool CanRepairAndReloadAtCurrentPosition()
        {
            if (isDestroyed || hqGarageSpawnPoint == null) return false;
            return Vector3.Distance(transform.position, hqGarageSpawnPoint.position) <= hqRepairRadius;
        }
    }
}