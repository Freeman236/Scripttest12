using UnityEngine;

namespace SamsaraShift.Vehicles
{
    public class TurretComponentHealth : MonoBehaviour
    {
        [Header("Santé Indépendante de la Tourelle")]
        public float baseTurretMaxHp = 180f;
        public int hpUpgradeLevel = 0;
        public float currentTurretHp;

        [Header("État de l'Artilleur (Gunner)")]
        public string assignedGunnerPlayerId;
        public bool isTurretDestroyed = false;
        public bool isGunnerDeadObservingVehicle = false;

        public float MaxTurretHp => baseTurretMaxHp + (hpUpgradeLevel * 60f);

        private void Awake()
        {
            currentTurretHp = MaxTurretHp;
        }

        public void ApplyTurretDamage(float amount)
        {
            if (isTurretDestroyed || amount <= 0f) return;

            currentTurretHp = Mathf.Max(0f, currentTurretHp - amount);
            if (currentTurretHp == 0f)
            {
                isTurretDestroyed = true;
                if (!string.IsNullOrEmpty(assignedGunnerPlayerId))
                {
                    isGunnerDeadObservingVehicle = true;
                    Debug.Log("[TOURELLE] Tourelle détruite : Gunner " + assignedGunnerPlayerId + " tué et basculé en vue spectateur sur l'appareil !");
                }
            }
        }

        // Appelé lors du retour à la Base ou de l'arrimage au Croiseur
        public void RepairTurretAndReviveGunnerAtDock()
        {
            currentTurretHp = MaxTurretHp;
            isTurretDestroyed = false;
            if (isGunnerDeadObservingVehicle)
            {
                isGunnerDeadObservingVehicle = false;
                Debug.Log("[TOURELLE] Arrimage/Base atteint : tourelle réparée et Gunner " + assignedGunnerPlayerId + " ressuscité !");
            }
        }

        public void ApplySurvivalHpUpgrade()
        {
            hpUpgradeLevel++;
            currentTurretHp = MaxTurretHp;
        }
    }
}