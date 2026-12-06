using System;
using UnityEngine;

namespace SamsaraShift.Gameplay.Squad
{
    public enum DeserterHunterBranch { SealCommando, MechaUnit, StandardInfantry }

    public class SquadCohesionAndDeserterSystem : MonoBehaviour
    {
        [Header("Identité & Chef d'Escouade")]
        public string playerId;
        public Transform squadLeaderTransform;
        public PlayerPersistentRecord playerRecord;

        [Header("Portée de Cohésion & Modificateur de Mission")]
        public float defaultCohesionRadius = 65f;
        public float missionRadiusOverride = -1f; // > 0 pendant Reconnaissance ou Attaque du Hive

        [Header("Exceptions & Double Chrono 30s -> 30s -> Déserteur")]
        public bool isDraggingOrCarryingCasualty = false;
        public bool isDownedBeingDragged = false;
        public float phase1WarningSeconds = 30f;
        public float phase2ChaosTickSeconds = 30f;
        public int deserterInstantChaosPenalty = 50;

        [Header("État Temps Réel (Déserteur = Seul PvP Légal)")]
        public float outOfRangeTimer = 0f;
        public bool isDeclaredDeserter = false;
        public DeserterHunterBranch assignedHunterBranch;
        public GameObject armyWideRedDeserterBeacon;

        private float _chaosTickAccumulator = 0f;

        public float EffectiveRadius => missionRadiusOverride > 0f ? missionRadiusOverride : defaultCohesionRadius;
        public bool IsLegalPvpTarget => isDeclaredDeserter;

        private void Awake()
        {
            if (armyWideRedDeserterBeacon != null) armyWideRedDeserterBeacon.SetActive(false);
        }

        private void Update()
        {
            if (squadLeaderTransform == null || squadLeaderTransform == transform) return;
            if (isDraggingOrCarryingCasualty || isDownedBeingDragged) return;

            if (isDeclaredDeserter)
            {
                AccumulateContinuousChaos(2f);
                return;
            }

            float distSqr = (transform.position - squadLeaderTransform.position).sqrMagnitude;
            float maxR = EffectiveRadius;

            if (distSqr <= maxR * maxR)
            {
                outOfRangeTimer = 0f;
                _chaosTickAccumulator = 0f;
                return;
            }

            outOfRangeTimer += Time.deltaTime;
            if (outOfRangeTimer > phase1WarningSeconds && outOfRangeTimer <= phase1WarningSeconds + phase2ChaosTickSeconds)
                AccumulateContinuousChaos(1f);
            else if (outOfRangeTimer > phase1WarningSeconds + phase2ChaosTickSeconds)
                DeclareDeserterAndDispatchHunters();
        }

        private void AccumulateContinuousChaos(float pointsPerSecond)
        {
            _chaosTickAccumulator += pointsPerSecond * Time.deltaTime;
            if (_chaosTickAccumulator >= 1f && playerRecord != null)
            {
                int add = Mathf.FloorToInt(_chaosTickAccumulator);
                playerRecord.chaosPoints += add;
                _chaosTickAccumulator -= add;
            }
        }

        private void DeclareDeserterAndDispatchHunters()
        {
            isDeclaredDeserter = true;
            if (playerRecord != null) playerRecord.chaosPoints += deserterInstantChaosPenalty;
            if (armyWideRedDeserterBeacon != null) armyWideRedDeserterBeacon.SetActive(true);

            bool hasSeals = HumanForceManager.Instance != null && HumanForceManager.Instance.maxSealSquads > 0;
            assignedHunterBranch = hasSeals ? DeserterHunterBranch.SealCommando : DeserterHunterBranch.MechaUnit;
        }

        public void OnDeserterKilledAndRespawned()
        {
            isDeclaredDeserter = false;
            outOfRangeTimer = 0f;
            if (armyWideRedDeserterBeacon != null) armyWideRedDeserterBeacon.SetActive(false);
        }

        // Récompense d'exécution légale : +Karma pour l'escouade + effacement du Chaos pour le bourreau
        public void OnDeserterExecutedBySquad(PlayerPersistentRecord executionerRecord, int squadKarmaReward = 25, int killerBonusKarma = 15)
        {
            if (!isDeclaredDeserter) return;
            if (executionerRecord != null)
            {
                executionerRecord.goodPoints += (squadKarmaReward + killerBonusKarma);
                executionerRecord.chaosPoints = 0;
            }
            OnDeserterKilledAndRespawned();
        }
    }
}