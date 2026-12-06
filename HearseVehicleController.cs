using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Survival;

namespace SamsaraShift.Vehicles
{
    public class HearseVehicleController : MonoBehaviour
    {
        [Header("Capacité Mortuaire & Mission")]
        public int baseCorpseCapacity = 4;
        public int storedCorpses = 0;
        public bool mustReturnToBaseToUnload = false;
        public Transform homeBaseUnloadPoint;

        [Header("Déplacement & Upgrades de Survie")]
        public float baseMoveSpeed = 14f;
        public int speedUpgradeLevel = 0;
        public int capacityUpgradeLevel = 0;
        public bool hasTurboUpgrade = false;
        public float turboMultiplier = 1.6f;
        public float turboDuration = 4f;
        public float turboCooldown = 14f;

        private float _turboEndTime;
        private float _nextTurboReadyTime;

        public int MaxCorpseCapacity => baseCorpseCapacity + capacityUpgradeLevel;
        public float CurrentMaxSpeed
        {
            get
            {
                float speed = baseMoveSpeed * (1f + speedUpgradeLevel * 0.15f);
                if (Time.time <= _turboEndTime) speed *= turboMultiplier;
                return speed;
            }
        }

        // Appelé lorsqu'un camarade dépose un cadavre traîné dans le Corbillard
        public bool TryDepositDraggedCorpse(CorpseState corpse)
        {
            if (corpse == null || mustReturnToBaseToUnload || storedCorpses >= MaxCorpseCapacity)
                return false;

            storedCorpses++;
            Destroy(corpse.gameObject);

            // Dès qu'il est plein (4/4), ordre automatique de rentrer vider à la Base !
            if (storedCorpses >= MaxCorpseCapacity)
            {
                mustReturnToBaseToUnload = true;
                Debug.Log("[CORBILLARD] Chargement plein (" + storedCorpses + "/" + MaxCorpseCapacity + ") : ordre de retour à la Base !");
            }
            return true;
        }

        // Appelé à l'arrivée sur la zone mortuaire de la Base Principale
        public int UnloadCorpsesAtBase()
        {
            int delivered = storedCorpses;
            storedCorpses = 0;
            mustReturnToBaseToUnload = false;
            return delivered;
        }

        public bool TryActivateTurbo()
        {
            if (!hasTurboUpgrade || Time.time < _nextTurboReadyTime) return false;
            _turboEndTime = Time.time + turboDuration;
            _nextTurboReadyTime = Time.time + turboCooldown;
            return true;
        }

        public void ApplySurvivalUpgrade(int choiceIndex)
        {
            if (choiceIndex == 0) speedUpgradeLevel++;
            else if (choiceIndex == 1) capacityUpgradeLevel += 2;
            else if (choiceIndex == 2) hasTurboUpgrade = true;
        }
    }
}