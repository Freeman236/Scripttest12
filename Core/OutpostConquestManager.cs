using System;
using System.Collections.Generic;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum GarrisonDutyPost { RestInsideBase = 0, GateWallGuard = 1, PerimeterPatrolA = 2, PerimeterPatrolB = 3 }

    [Serializable]
    public class OutpostState
    {
        public int outpostIndex; // 0 = Nord, 1 = Sud
        public string outpostName;
        public Transform commandConsolePoint;
        public float captureRadius = 120f;
        public bool isControlledByHumans = true;

        // 4 groupes PNJ en rotation toutes les 6h
        public bool[] npcGroupsAlive = new bool[4] { true, true, true, true };
        public int rotationOffset = 0;

        public int AliveNpcGroupCount
        {
            get { int c = 0; for (int i = 0; i < 4; i++) if (npcGroupsAlive[i]) c++; return c; }
        }

        public GarrisonDutyPost GetDutyForGroup(int groupIndex) => (GarrisonDutyPost)((groupIndex + rotationOffset) % 4);
    }

    public class OutpostConquestManager : MonoBehaviour
    {
        public static OutpostConquestManager Instance { get; private set; }

        [Header("Avant-Postes (0 = Nord, 1 = Sud)")]
        [SerializeField] private OutpostState[] outposts = new OutpostState[2];
        [SerializeField] private float colonelCohesionRadius = 500f;

        public bool RearAirSpawnsReactivated { get; private set; }
        public bool IsMainBaseUnderAttack { get; set; }
        public bool EmergencyAirEvacuationActive { get; private set; }

        public event Action<int> OnOutpostLost;
        public event Action<int> OnOutpostRecaptured;
        public event Action<bool> OnRearAirSpawnsStateChanged;
        public event Action OnEmergencyEvacuationTriggered;

        private float _lastRotationGameHour = 8f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            if (DailyWarCycleDirector.Instance != null)
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 += HandleDaily0800ReinforceNpcGarrison;
        }

        private void OnDestroy()
        {
            if (DailyWarCycleDirector.Instance != null)
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 -= HandleDaily0800ReinforceNpcGarrison;
        }

        private void Update()
        {
            if (DailyWarCycleDirector.Instance == null) return;
            float currentHour = DailyWarCycleDirector.Instance.CurrentGameHour;
            float elapsed = (currentHour - _lastRotationGameHour + 24f) % 24f;
            if (elapsed >= 6f)
            {
                _lastRotationGameHour = currentHour;
                RotateAllOutpostGarrisons();
            }
        }

        public void RotateAllOutpostGarrisons()
        {
            foreach (var op in outposts)
                if (op != null && op.isControlledByHumans) op.rotationOffset = (op.rotationOffset + 1) % 4;
        }
		private void HandleDaily0800ReinforceNpcGarrison(List<PlayerWarProfile> s, List<PlayerWarProfile> r)
        {
            foreach (var op in outposts)
            {
                // Si l'avant-poste est perdu, le spawn de garnison est totalement arrêté
                if (op == null || !op.isControlledByHumans) continue;

                // Sinon, respawn de 1 groupe PNJ mort max par jour à 08h00
                for (int i = 0; i < 4; i++)
                {
                    if (!op.npcGroupsAlive[i]) { op.npcGroupsAlive[i] = true; break; }
                }
            }
        }

        public void EvaluateOutpostControl(int outpostIndex, int aliveHumanPlayersInPerimeter, bool isColonelPresent)
        {
            if (outpostIndex < 0 || outpostIndex >= outposts.Length) return;
            var op = outposts[outpostIndex];
            if (!op.isControlledByHumans) return;

            // Perte si 0 joueur vivant + 0 groupe PNJ vivant + Colonel absent
            if (aliveHumanPlayersInPerimeter <= 0 && op.AliveNpcGroupCount <= 0 && !isColonelPresent)
            {
                op.isControlledByHumans = false;
                UpdateRearAirSpawnsFlag();
                OnOutpostLost?.Invoke(outpostIndex);
            }
        }

        public bool TryRecaptureOutpostByColonel(int outpostIndex, Vector3 colonelPos, List<Vector3> infantryPositions, int monstersRemainingInPerimeter)
        {
            if (outpostIndex < 0 || outpostIndex >= outposts.Length) return false;
            var op = outposts[outpostIndex];
            if (op.isControlledByHumans || monstersRemainingInPerimeter > 0) return false;

            // Vérifier que toute l'infanterie concernée (hors Snipers Spéciaux & Sapeur) est à < 500m du Colonel
            for (int i = 0; i < infantryPositions.Count; i++)
            {
                if (Vector3.Distance(colonelPos, infantryPositions[i]) > colonelCohesionRadius)
                    return false;
            }

            // Reprise validée : réactivation du camp + respawn immédiat des 4 groupes de gardes PNJ d'un coup
            op.isControlledByHumans = true;
            for (int i = 0; i < 4; i++) op.npcGroupsAlive[i] = true;
            op.rotationOffset = 0;

            UpdateRearAirSpawnsFlag();
            OnOutpostRecaptured?.Invoke(outpostIndex);
            return true;
        }

        private void UpdateRearAirSpawnsFlag()
        {
            bool anyOutpostLost = !outposts[0].isControlledByHumans || !outposts[1].isControlledByHumans;
            if (anyOutpostLost != RearAirSpawnsReactivated)
            {
                RearAirSpawnsReactivated = anyOutpostLost;
                OnRearAirSpawnsStateChanged?.Invoke(RearAirSpawnsReactivated);
            }
        }

        public bool CanTriggerEmergencyEvacuation()
        {
            return !outposts[0].isControlledByHumans && !outposts[1].isControlledByHumans && IsMainBaseUnderAttack && !EmergencyAirEvacuationActive;
        }

        public bool TryTriggerEmergencyEvacuationByGeneral()
        {
            if (!CanTriggerEmergencyEvacuation()) return false;
            EmergencyAirEvacuationActive = true;
            OnEmergencyEvacuationTriggered?.Invoke();
            return true;
        }

        public bool IsOutpostActive(int outpostIndex) => outpostIndex >= 0 && outpostIndex < outposts.Length && outposts[outpostIndex].isControlledByHumans;
    }
}