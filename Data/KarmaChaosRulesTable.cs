using UnityEngine;

namespace SpaceConvoyWar.Core
{
    [CreateAssetMenu(fileName = "KarmaChaosRulesTable", menuName = "SpaceConvoyWar/Karma & Chaos Rules Table")]
    public class KarmaChaosRulesTable : ScriptableObject
    {
        [Header("Seuils Principaux")]
        public int chaosTriggerThreshold = 25;
        public int karmaLevel2Threshold = 250;
        public int karmaLevel3Threshold = 600;
        [Range(0f, 0.25f)] public float preferredBranchBonusChance = 0.05f;

        [Header("Gains de Karma")]
        public int karmaLookDeathInTheEye = 15;
        public int karmaSaveOrEvacuateWounded = 20;
        public int karmaSurviveFullDayBonus = 30;
        public int karmaCommandMissionSuccess = 40;

        [Header("Pertes de Karma & Gains de Chaos")]
        public int karmaPenaltyCorpseAbandoned = 10;
        public int karmaPenaltyVehicleLost = 25;
        public int chaosGainFriendlyFire = 15;
        public int chaosGainDesertion = 10;
        public int chaosGainCommandMissionFailed = 20;
        public int chaosErosionPerTickWhenOverThreshold = 2;

        [Header("Rédemption (Grignotage du Chaos)")]
        public int chaosRemovedPerRedemptionAction = 10;
        public int chaosRemovedPerMinuteSurvivedInRedemption = 2;
        public int purgatoryBattleRoyaleMinPlayers = 25;
    }
}