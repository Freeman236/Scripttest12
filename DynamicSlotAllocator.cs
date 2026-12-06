using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.Spawning
{
    public class DynamicSlotAllocator : MonoBehaviour
    {
        [Header("Configuration")]
        public SpawnTableConfig config;

        [Header("État Temps Réel")]
        public bool isPenitentiaryPurgeActive;
        public int activeNpcSquadCount;

        private readonly Dictionary<string, int> _occupiedHumanSlots = new Dictionary<string, int>();

        public void RefreshAllocation(int totalHumans, int chaosHumans)
        {
            if (config == null) return;
            isPenitentiaryPurgeActive = (config.serverMode != ServerRosterMode.SoloCampaign1) && (chaosHumans > 12);
        }

        public bool CanPlayerTakeRole(string roleTitle, int playerRank, bool isChaos)
        {
            if (config == null) return false;
            if (isChaos && isPenitentiaryPurgeActive) return false;

            RoleSpawnEntry entry = config.activeRoleEntries.Find(r => r.roleTitle == roleTitle);
            if (entry == null) return false;

            if (config.serverMode != ServerRosterMode.SoloCampaign1 && entry.isEliteCommandRole && playerRank < 3)
                return false;

            int current = _occupiedHumanSlots.TryGetValue(roleTitle, out int count) ? count : 0;
            return current < entry.slotCount;
        }

        public void OnNpcSquadWipedOut()
        {
            activeNpcSquadCount = Mathf.Max(0, activeNpcSquadCount - 1);
            activeNpcSquadCount++;
        }
    }
}