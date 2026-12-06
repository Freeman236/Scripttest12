using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Survival
{
    public class PurgatoryContender
    {
        public string playerId;
        public bool isAlive = true;
        public int killsInPurgatory = 0;
        public float deathTimestamp = 0f;
    }

    public class PurgatoryBattleRoyaleDirector : MonoBehaviour
    {
        public static PurgatoryBattleRoyaleDirector Instance { get; private set; }

        [Header("Paramètres d'Assaut Continu Crescendo")]
        public bool isPurgatoryActive = false;
        public float baseSpawnInterval = 6f;
        public float currentDifficultyMultiplier = 1.0f;

        public readonly List<PurgatoryContender> Contenders = new List<PurgatoryContender>();
        public string redeemedWinnerPlayerId;
        public bool nobodySurvivedFinalCheck = false;

        private void Awake() { Instance = this; }

        public void StartPurgatorySession(List<string> chaoticPlayerIds)
        {
            Contenders.Clear();
            redeemedWinnerPlayerId = null;
            nobodySurvivedFinalCheck = false;
            currentDifficultyMultiplier = 1.0f;

            for (int i = 0; i < chaoticPlayerIds.Count; i++)
                Contenders.Add(new PurgatoryContender { playerId = chaoticPlayerIds[i], isAlive = true, killsInPurgatory = 0 });

            isPurgatoryActive = Contenders.Count > 0;
        }

        public void RegisterContenderKill(string playerId)
        {
            if (!isPurgatoryActive) return;
            var c = Contenders.Find(x => x.playerId == playerId);
            if (c != null && c.isAlive) c.killsInPurgatory++;
        }

        public void NotifyContenderDied(string playerId)
        {
            if (!isPurgatoryActive) return;
            var c = Contenders.Find(x => x.playerId == playerId);
            if (c != null && c.isAlive)
            {
                c.isAlive = false;
                c.deathTimestamp = Time.time;
                currentDifficultyMultiplier += 0.15f;
            }

            EvaluateLastStandingCondition();
        }

        private void EvaluateLastStandingCondition()
        {
            List<PurgatoryContender> alive = Contenders.FindAll(x => x.isAlive);
            if (alive.Count > 1) return;

            isPurgatoryActive = false;
            PurgatoryContender lastStanding = alive.Count == 1 ? alive[0] : null;

            // Le dernier survivant est sauvé au dernier moment UNIQUEMENT s'il a tué au moins 1 ennemi
            if (lastStanding != null && lastStanding.killsInPurgatory > 0)
            {
                redeemedWinnerPlayerId = lastStanding.playerId;
                Debug.Log("[PURGATOIRE] Extraction in extremis ! Vainqueur réhabilité : " + redeemedWinnerPlayerId);
                return;
            }

            // Sinon personne ne survit et la victoire revient au second (mort en dernier avec >= 1 kill)
            nobodySurvivedFinalCheck = true;
            PurgatoryContender runnerUp = null;
            float latestDeath = -1f;
            for (int i = 0; i < Contenders.Count; i++)
            {
                var cand = Contenders[i];
                if (!cand.isAlive && cand.killsInPurgatory > 0 && cand.deathTimestamp > latestDeath)
                {
                    latestDeath = cand.deathTimestamp;
                    runnerUp = cand;
                }
            }
            redeemedWinnerPlayerId = runnerUp != null ? runnerUp.playerId : null;
            Debug.Log("[PURGATOIRE] Dernier debout sans kill : personne ne survit. Rédemption attribuée au second : " + (redeemedWinnerPlayerId ?? "Aucun"));
        }
    }
}