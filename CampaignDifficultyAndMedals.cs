using System;
using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.Survival
{
    public enum PlanetDifficultyTier { Easy, HardPlus25, NightmarePlus50 }
    public enum HonorMedalRank { None, Bronze, Silver, PlatinumGold }

    [Serializable]
    public class PlanetMedalRecord
    {
        public string planetName;
        public string playerId;
        public string playerName;
        public HonorMedalRank medal;
        public int finalScore;
    }

    public class CampaignDifficultyAndMedals : MonoBehaviour
    {
        public static CampaignDifficultyAndMedals Instance { get; private set; }

        [Header("Difficulté de la Planète Active")]
        public string currentPlanetName = "Sylva-1";
        public PlanetDifficultyTier activeDifficulty = PlanetDifficultyTier.Easy;

        public readonly List<PlanetMedalRecord> AwardedPlanetMedals = new List<PlanetMedalRecord>();

        private void Awake() { Instance = this; }

        // Définit la difficulté selon le Karma moyen de l'armée
        public void EvaluateDifficultyFromArmyKarma(float averageArmyGoodMinusChaos)
        {
            if (averageArmyGoodMinusChaos <= -15f)
                activeDifficulty = PlanetDifficultyTier.NightmarePlus50;
            else if (averageArmyGoodMinusChaos <= 10f)
                activeDifficulty = PlanetDifficultyTier.HardPlus25;
            else
                activeDifficulty = PlanetDifficultyTier.Easy;
        }

        // Multiplicateur appliqué au spawn rate, taille des groupes, PV et dégâts des mobs
        public float GetEnemyStatAndSpawnMultiplier()
        {
            if (activeDifficulty == PlanetDifficultyTier.NightmarePlus50) return 1.50f;
            if (activeDifficulty == PlanetDifficultyTier.HardPlus25) return 1.25f;
            return 1.00f;
        }

        public int ComputePlayerCampaignScore(PlayerPersistentRecord r, int collateralDamageCount, float accuracy01)
        {
            if (r == null) return 0;
            int score = (r.totalKills * 10)
                      + (r.daysSurvived * 120)
                      + (r.goodPoints * 5)
                      + Mathf.RoundToInt(accuracy01 * 200f)
                      - (r.totalDeaths * 35)
                      - (collateralDamageCount * 60);
            return Mathf.Max(0, score);
        }

        // Classement final au changement de carte : max 2 Platine/Or, 4 Argent, 8 Bronze
        public void DistributeEndOfPlanetMedals(List<PlayerPersistentRecord> roster, Dictionary<string, int> scoresByPlayerId)
        {
            List<PlayerPersistentRecord> sorted = new List<PlayerPersistentRecord>(roster);
            sorted.Sort((a, b) =>
            {
                int sa = scoresByPlayerId.ContainsKey(a.playerId) ? scoresByPlayerId[a.playerId] : 0;
                int sb = scoresByPlayerId.ContainsKey(b.playerId) ? scoresByPlayerId[b.playerId] : 0;
                return sb.CompareTo(sa);
            });

            for (int i = 0; i != sorted.Count; i++)
            {
                HonorMedalRank rank = HonorMedalRank.None;
                if (i < 2) rank = HonorMedalRank.PlatinumGold;
                else if (i < 6) rank = HonorMedalRank.Silver;
                else if (i < 14) rank = HonorMedalRank.Bronze;
                else break;

                int finalPts = scoresByPlayerId.ContainsKey(sorted[i].playerId) ? scoresByPlayerId[sorted[i].playerId] : 0;
                AwardedPlanetMedals.Add(new PlanetMedalRecord
                {
                    planetName = currentPlanetName,
                    playerId = sorted[i].playerId,
                    playerName = sorted[i].playerName,
                    medal = rank,
                    finalScore = finalPts
                });
            }
        }
    }
}