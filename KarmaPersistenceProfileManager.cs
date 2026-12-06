using System;
using UnityEngine;
using SamsaraShift.Gameplay.Squad;

namespace SamsaraShift.Survival
{
    public class KarmaPersistenceProfileManager : MonoBehaviour
    {
        public static KarmaPersistenceProfileManager Instance { get; private set; }

        [Header("Usure Hors Ligne (Serveur Dédié 150)")]
        public float dedicatedOfflineGoodDecayPerHour = 0.5f;
        public float dedicatedOfflineChaosDecayPerHour = 0.25f;

        private void Awake() { Instance = this; }

        // Appelé lors de la création ou reprise d'une session selon le mode serveur
        public void InitializeSessionKarma(ServerRosterMode mode, PlayerPersistentRecord record, bool isNewLanMatch)
        {
            if (record == null) return;

            if (mode == ServerRosterMode.PrivateLan32)
            {
                if (isNewLanMatch)
                {
                    record.goodPoints = 0;
                    record.chaosPoints = 0;
                    record.daysSurvived = 0;
                    record.hasSurvivorTitle = false;
                }
                return;
            }

            if (mode == ServerRosterMode.SoloCampaign1)
            {
                LoadSoloProfile(record);
                return;
            }

            if (mode == ServerRosterMode.DedicatedServer150)
            {
                LoadDedicatedProfileAndApplyOfflineDecay(record);
            }
        }

        // Mode Solo : le joueur peut effacer volontairement son Karma
        public void ResetSoloKarmaVoluntarily(PlayerPersistentRecord record)
        {
            if (record == null) return;
            record.goodPoints = 0;
            record.chaosPoints = 0;
            SaveSoloProfile(record);
        }

        // Mode Serveur Dédié : seule la suppression totale du personnage remet à zéro
        public void DeleteDedicatedCharacterCompletely(PlayerPersistentRecord record)
        {
            if (record == null) return;
            record.goodPoints = 0;
            record.chaosPoints = 0;
            record.totalKills = 0;
            record.totalDeaths = 0;
            record.daysSurvived = 0;
            record.hasSurvivorTitle = false;
            record.hasUsedOneTimeWeaponOrHullUpgrade = false;
            PlayerPrefs.DeleteKey("DED_" + record.playerId + "_Good");
            PlayerPrefs.DeleteKey("DED_" + record.playerId + "_Chaos");
            PlayerPrefs.DeleteKey("DED_" + record.playerId + "_LastSeen");
            PlayerPrefs.Save();
        }

        public void SaveProfileOnDisconnect(ServerRosterMode mode, PlayerPersistentRecord record)
        {
            if (record == null || mode == ServerRosterMode.PrivateLan32) return;
            if (mode == ServerRosterMode.SoloCampaign1) { SaveSoloProfile(record); return; }

            PlayerPrefs.SetInt("DED_" + record.playerId + "_Good", record.goodPoints);
            PlayerPrefs.SetInt("DED_" + record.playerId + "_Chaos", record.chaosPoints);
            PlayerPrefs.SetString("DED_" + record.playerId + "_LastSeen", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
            PlayerPrefs.Save();
        }

        private void LoadSoloProfile(PlayerPersistentRecord r)
        {
            r.goodPoints = PlayerPrefs.GetInt("SOLO_" + r.playerId + "_Good", r.goodPoints);
            r.chaosPoints = PlayerPrefs.GetInt("SOLO_" + r.playerId + "_Chaos", r.chaosPoints);
        }

        private void SaveSoloProfile(PlayerPersistentRecord r)
        {
            PlayerPrefs.SetInt("SOLO_" + r.playerId + "_Good", r.goodPoints);
            PlayerPrefs.SetInt("SOLO_" + r.playerId + "_Chaos", r.chaosPoints);
            PlayerPrefs.Save();
        }

        private void LoadDedicatedProfileAndApplyOfflineDecay(PlayerPersistentRecord r)
        {
            r.goodPoints = PlayerPrefs.GetInt("DED_" + r.playerId + "_Good", r.goodPoints);
            r.chaosPoints = PlayerPrefs.GetInt("DED_" + r.playerId + "_Chaos", r.chaosPoints);
            string rawTs = PlayerPrefs.GetString("DED_" + r.playerId + "_LastSeen", "");
            if (long.TryParse(rawTs, out long lastUnix))
            {
                float hoursAway = Mathf.Max(0f, (DateTimeOffset.UtcNow.ToUnixTimeSeconds() - lastUnix) / 3600f);
                r.goodPoints = Mathf.Max(0, r.goodPoints - Mathf.FloorToInt(hoursAway * dedicatedOfflineGoodDecayPerHour));
                r.chaosPoints = Mathf.Max(0, r.chaosPoints - Mathf.FloorToInt(hoursAway * dedicatedOfflineChaosDecayPerHour));
            }
        }
    }
}