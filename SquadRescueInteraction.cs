using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Survival;

namespace SamsaraShift.Gameplay.Player
{
    public enum SoldierMedicalState { Healthy, CriticalDowned20s, StabilizedMedevac10s, EvacuatedRespawning }

    public class SquadRescueInteraction : MonoBehaviour
    {
        [Header("Assignation Groupe & Base d'Affectation")]
        public Transform assignedSquadHomeBase;
        public float cohesionGracePeriodRemaining = 0f;

        [Header("Santé & Chaîne Médicale (20s -> 10s MEDEVAC)")]
        public SoldierMedicalState medicalState = SoldierMedicalState.Healthy;
        public float stateTimerRemaining = 0f;
        public bool isBeingCarriedByMedicOrStretcher = false;
        public bool medevacLightTransportRequested = false;

        [Header("Capture par Créature Ravisseuse")]
        public bool isCapturedByMantis = false;
        public Transform captorMantis;
        public Transform targetAbductionCave;

        private void Update()
        {
            if (cohesionGracePeriodRemaining > 0f)
                cohesionGracePeriodRemaining = Mathf.Max(0f, cohesionGracePeriodRemaining - Time.deltaTime);

            if (isCapturedByMantis && captorMantis != null)
            {
                transform.position = captorMantis.position + Vector3.back * 1.1f;
                return;
            }

            if (medicalState == SoldierMedicalState.CriticalDowned20s || medicalState == SoldierMedicalState.StabilizedMedevac10s)
            {
                if (!isBeingCarriedByMedicOrStretcher)
                    stateTimerRemaining -= Time.deltaTime;

                if (stateTimerRemaining <= 0f)
                {
                    medicalState = SoldierMedicalState.Healthy;
                    Debug.Log("[MÉDICAL] Chronomètre critique écoulé : passage en état mort (KIA).");
                }
            }
        }

        // Déclenche l'état Blessé Critique avec fenêtre de stabilisation de 20 secondes
        public void EnterCriticalDownedState()
        {
            medicalState = SoldierMedicalState.CriticalDowned20s;
            stateTimerRemaining = 20f;
            isBeingCarriedByMedicOrStretcher = false;
            medevacLightTransportRequested = false;
        }

        // Un Medic (ou SEAL soigneur) stabilise dans les 20s -> ouvre la fenêtre de 10s + demande MEDEVAC auto
        public bool TryStabilizeCriticalSoldier()
        {
            if (medicalState != SoldierMedicalState.CriticalDowned20s) return false;
            medicalState = SoldierMedicalState.StabilizedMedevac10s;
            stateTimerRemaining = 10f;
            medevacLightTransportRequested = true;
            Debug.Log("[MEDEVAC] Blessé stabilisé (10s) : mission Transport Léger demandée automatiquement !");
            return true;
        }

        // Appelé dès que le Transport Léger MEDEVAC a évacué le blessé avec succès
        public void CompleteMedevacRescueAndRespawnAtBase()
        {
            medicalState = SoldierMedicalState.Healthy;
            medevacLightTransportRequested = false;
            isBeingCarriedByMedicOrStretcher = false;
            cohesionGracePeriodRemaining = 30f; // 30s de grâce pour rejoindre son groupe !

            if (assignedSquadHomeBase != null)
                transform.position = assignedSquadHomeBase.position;

            Debug.Log("[MEDEVAC] Blessé sauvé ! Respawn direct à sa Base d'affectation (30s de grâce de cohésion).");
        }

        public void TriggerMantisAbduction(Transform mantisTransform, bool isDaytime, int playerKarma)
        {
            if (!isDaytime) return;
            isCapturedByMantis = true;
            captorMantis = mantisTransform;
        }

        public void ReleaseFromMantisCapture()
        {
            isCapturedByMantis = false;
            captorMantis = null;
        }
    }
}