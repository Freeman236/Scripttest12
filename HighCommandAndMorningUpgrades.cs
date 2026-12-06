using UnityEngine;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Command
{
    public enum ArmyUpgradeChoice { None, InfantryTier, ArmoredTier, AirTransportTier, AirCombatTier }
    public enum VeteranMorningPerk { ExtraMagazines, SpecialGrenade, AdvancedScope }
    public enum HiveVoteStatus { NotChosen, Accepted, Refused }
    public enum FinalHiveAssaultPhase { Locked, ReadyForVote, StagingToRdv, GroundAdvanceStarted, AirDropStarted, Retreated }

    public class HighCommandAndMorningUpgrades : MonoBehaviour
    {
        public static HighCommandAndMorningUpgrades Instance { get; private set; }
        public const float K_STRIKE_COOLDOWN = 600f;
        public const float K_COMMANDER_KARMA_MULT = 1.10f;

        [Header("Réputation & Karma Commandants")]
        public int generalKarma;
        public int admiralKarma;
        public int minKarmaForMorningUpgrade = 100;

        [Header("Cooldowns Frappes Lourdes (10 min)")]
        public float artilleryCooldown;
        public float orbitalStrikeCooldown;

        [Header("Paliers d'Armée Actifs (Lvl 1 à 3)")]
        [Range(1, 3)] public int infantryEquipmentLevel = 1;
        [Range(1, 3)] public int armoredEquipmentLevel = 1;
        [Range(1, 3)] public int airTransportLevel = 1;
        [Range(1, 3)] public int airCombatLevel = 1;

        [Header("Assaut Final Hive — Double Vote Temps Réel")]
        public HiveVoteStatus generalHiveVote = HiveVoteStatus.NotChosen;
        public HiveVoteStatus admiralHiveVote = HiveVoteStatus.NotChosen;
        public FinalHiveAssaultPhase assaultPhase = FinalHiveAssaultPhase.Locked;

        private void Awake() { Instance = this; }

        private void Update()
        {
            if (artilleryCooldown > 0f) artilleryCooldown = Mathf.Max(0f, artilleryCooldown - Time.deltaTime);
            if (orbitalStrikeCooldown > 0f) orbitalStrikeCooldown = Mathf.Max(0f, orbitalStrikeCooldown - Time.deltaTime);
        }

        // Déverrouillé au matin suivant si les 6 DCA sont détruites
        public void UnlockFinalHiveAssaultProposal()
        {
            if (assaultPhase != FinalHiveAssaultPhase.Locked) return;
            generalHiveVote = HiveVoteStatus.NotChosen;
            admiralHiveVote = HiveVoteStatus.NotChosen;
            assaultPhase = FinalHiveAssaultPhase.ReadyForVote;
        }

        // Chacun voit le choix de l'autre en temps réel ; seul l'accord des 2 déclenche l'assaut
        public void SetCommanderHiveVote(bool isAdmiral, HiveVoteStatus vote)
        {
            if (assaultPhase != FinalHiveAssaultPhase.ReadyForVote) return;
            if (isAdmiral) admiralHiveVote = vote;
            else generalHiveVote = vote;

            if (generalHiveVote == HiveVoteStatus.Accepted && admiralHiveVote == HiveVoteStatus.Accepted)
            {
                assaultPhase = FinalHiveAssaultPhase.StagingToRdv;
                HiveStrategicDirector.Instance?.ActivateHiveTotalDefenseMode();
            }
        }

        public void TriggerGeneralGroundAdvance() { if (assaultPhase == FinalHiveAssaultPhase.StagingToRdv) assaultPhase = FinalHiveAssaultPhase.GroundAdvanceStarted; }
        public void TriggerAdmiralSealsAndAirStrike() { if (assaultPhase == FinalHiveAssaultPhase.StagingToRdv || assaultPhase == FinalHiveAssaultPhase.GroundAdvanceStarted) assaultPhase = FinalHiveAssaultPhase.AirDropStarted; }
        public void OrderFinalAssaultRetreat() { assaultPhase = FinalHiveAssaultPhase.Retreated; }

        public bool TryTriggerHeavyStrike(bool isOrbital, bool targetIsHive, int enemiesKilled, int friendlyCasualties)
        {
            if ((isOrbital && orbitalStrikeCooldown > 0f) || (!isOrbital && artilleryCooldown > 0f)) return false;
            if (isOrbital) orbitalStrikeCooldown = K_STRIKE_COOLDOWN; else artilleryCooldown = K_STRIKE_COOLDOWN;
            if (targetIsHive) return true;

            int finalDelta = Mathf.RoundToInt(((enemiesKilled * 5) - (friendlyCasualties * 25)) * K_COMMANDER_KARMA_MULT);
            if (isOrbital) admiralKarma += finalDelta; else generalKarma += finalDelta;
            return true;
        }

        public bool ApplyMorningArmyUpgrade(ArmyUpgradeChoice choice)
        {
            if (choice == ArmyUpgradeChoice.InfantryTier && generalKarma >= minKarmaForMorningUpgrade && infantryEquipmentLevel < 3) { infantryEquipmentLevel++; return true; }
            if (choice == ArmyUpgradeChoice.ArmoredTier && generalKarma >= minKarmaForMorningUpgrade && armoredEquipmentLevel < 3) { armoredEquipmentLevel++; return true; }
            if (choice == ArmyUpgradeChoice.AirTransportTier && admiralKarma >= minKarmaForMorningUpgrade && airTransportLevel < 3) { airTransportLevel++; return true; }
            if (choice == ArmyUpgradeChoice.AirCombatTier && admiralKarma >= minKarmaForMorningUpgrade && airCombatLevel < 3) { airCombatLevel++; return true; }
            return false;
        }
    }
}