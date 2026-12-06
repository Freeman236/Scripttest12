using System;
using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Vehicles
{
    public enum AirCraftType { Fighter, HeavyBomber }
    public enum AirSquadronState { AvailableOnCruiser, InMission, RespawnCooldown }

    [Serializable]
    public class AirSquadronSlot
    {
        public string callsign = "Valkyrie-1";
        public AirCraftType craftType = AirCraftType.Fighter;
        public AirSquadronState state = AirSquadronState.AvailableOnCruiser;
        public float cooldownRemaining;
        public Vector3 currentTargetPosition;
    }

    public class OrbitalAirSupportDirector : MonoBehaviour
    {
        public const float K_CRASH_COOLDOWN = 60f;
        public const int K_MISSION_SUCCESS_KARMA = 25;
        public const int K_MISSION_FAIL_CREW_PENALTY = -20;
        public const int K_MISSION_FAIL_ADMIRAL_PENALTY = -10;

        [Header("Flotte de Combat du Croiseur (2 Chasseurs + 1 Bombardier)")]
        public List<AirSquadronSlot> squadrons = new List<AirSquadronSlot>
        {
            new AirSquadronSlot { callsign = "Chasseur-01", craftType = AirCraftType.Fighter },
            new AirSquadronSlot { callsign = "Chasseur-02", craftType = AirCraftType.Fighter },
            new AirSquadronSlot { callsign = "Bombardier-01", craftType = AirCraftType.HeavyBomber }
        };

        private void Update()
        {
            for (int i = 0; i < squadrons.Count; i++)
            {
                AirSquadronSlot slot = squadrons[i];
                if (slot.state != AirSquadronState.RespawnCooldown) continue;

                slot.cooldownRemaining -= Time.deltaTime;
                if (slot.cooldownRemaining <= 0f)
                {
                    slot.cooldownRemaining = 0f;
                    slot.state = AirSquadronState.AvailableOnCruiser;
                }
            }
        }

        public bool LaunchAirMission(int squadronIndex, Vector3 targetPos)
        {
            if (squadronIndex < 0 || squadronIndex >= squadrons.Count) return false;
            AirSquadronSlot slot = squadrons[squadronIndex];
            if (slot.state != AirSquadronState.AvailableOnCruiser) return false;

            slot.state = AirSquadronState.InMission;
            slot.currentTargetPosition = targetPos;
            return true;
        }

        public void CompleteAirMission(int squadronIndex, bool success, out int crewKarmaDelta, out int admiralKarmaDelta)
        {
            crewKarmaDelta = 0;
            admiralKarmaDelta = 0;
            if (squadronIndex < 0 || squadronIndex >= squadrons.Count) return;

            AirSquadronSlot slot = squadrons[squadronIndex];
            if (success)
            {
                slot.state = AirSquadronState.AvailableOnCruiser;
                crewKarmaDelta = K_MISSION_SUCCESS_KARMA;
                admiralKarmaDelta = 10;
            }
            else
            {
                slot.state = AirSquadronState.RespawnCooldown;
                slot.cooldownRemaining = K_CRASH_COOLDOWN;
                crewKarmaDelta = K_MISSION_FAIL_CREW_PENALTY;
                admiralKarmaDelta = K_MISSION_FAIL_ADMIRAL_PENALTY;
            }
        }
    }
}