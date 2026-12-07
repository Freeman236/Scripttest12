using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum NetworkSessionMode { DedicatedServerCluster, LocalSoloOrLan }

    [Serializable]
    public class CampaignMapNode
    {
        public string mapId;
        public string mapDisplayName;
        public string requiredPreviousMapId; // Vide si planète de départ
        public float requiredTotalArmyKarma;
        public bool isCompleted;
    }

    [Serializable]
    public class PlayerProfileSaveWrapper { public List<PlayerWarProfile> profiles = new List<PlayerWarProfile>(); }

    public class DynamicCampaignDirector : MonoBehaviour
    {
        public static DynamicCampaignDirector Instance { get; private set; }

        [Header("Mode Réseau & Campagne")]
        [SerializeField] private NetworkSessionMode sessionMode = NetworkSessionMode.DedicatedServerCluster;
        [SerializeField] private List<CampaignMapNode> campaignMaps = new List<CampaignMapNode>();
        [SerializeField] private string currentMapId;

        public NetworkSessionMode SessionMode => sessionMode;
        public string CurrentMapId => currentMapId;

        public event Action<string, bool> OnBattleEnded; // (mapId, victory)
        public event Action<List<CampaignMapNode>> OnUnlockedMapsReadyForAdmiral;
        public event Action<string> OnNextCampaignMapSelected;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public string GetPersistenceFilePath()
        {
            string fileName = sessionMode == NetworkSessionMode.DedicatedServerCluster
                ? "cluster_server_profiles.json"
                : "local_solo_lan_profiles.json";
            return Path.Combine(Application.persistentDataPath, fileName);
        }

        public void SaveAllProfilesToStorage()
        {
            if (KarmaChaosManager.Instance == null) return;
            var wrapper = new PlayerProfileSaveWrapper { profiles = KarmaChaosManager.Instance.AllProfiles.ToList() };
            File.WriteAllText(GetPersistenceFilePath(), JsonUtility.ToJson(wrapper, true));
        }

        public void LoadProfilesFromStorage()
        {
            string path = GetPersistenceFilePath();
            if (!File.Exists(path) || KarmaChaosManager.Instance == null) return;

            var wrapper = JsonUtility.FromJson<PlayerProfileSaveWrapper>(File.ReadAllText(path));
            if (wrapper == null || wrapper.profiles == null) return;
            foreach (var p in wrapper.profiles)
                KarmaChaosManager.Instance.RegisterOrUpdateProfile(p);
        }
		public void OnPlayerJoinedMidBattle(PlayerWarProfile profile)
        {
            if (profile == null) return;
            var currentMap = campaignMaps.FirstOrDefault(m => m.mapId == currentMapId);
            bool isAdvancedMap = currentMap != null && !string.IsNullOrEmpty(currentMap.requiredPreviousMapId);

            // Un nouveau joueur qui arrive en cours de partie sur une carte avancée est protégé de la cinématique du Garde-Manger au début
            if (isAdvancedMap && profile.karmaPoints <= 100 && !profile.hasExperiencedHiveLarder)
                profile.isNewRecruitOnAdvancedMap = true;

            if (KarmaChaosManager.Instance != null)
                KarmaChaosManager.Instance.RegisterOrUpdateProfile(profile);
        }

        public void EndCurrentMapBattle(bool isVictory)
        {
            var currentMap = campaignMaps.FirstOrDefault(m => m.mapId == currentMapId);
            if (isVictory && currentMap != null)
            {
                currentMap.isCompleted = true;
                // Attribution d'une médaille (bonus de Karma collectif) aux participants de la victoire
                if (KarmaChaosManager.Instance != null)
                {
                    foreach (var p in KarmaChaosManager.Instance.AllProfiles)
                        KarmaChaosManager.Instance.AddKarma(p.playerId, 50);
                }
            }

            SaveAllProfilesToStorage();
            OnBattleEnded?.Invoke(currentMapId, isVictory);

            // Réévaluation de la force de l'armée et envoi de la liste des planètes débloquées à l'Amiral
            var unlocked = GetUnlockedCampaignMaps();
            OnUnlockedMapsReadyForAdmiral?.Invoke(unlocked);
        }

        public List<CampaignMapNode> GetUnlockedCampaignMaps()
        {
            float armyKarma = KarmaChaosManager.Instance != null ? KarmaChaosManager.Instance.TotalArmyKarma : 0f;
            var result = new List<CampaignMapNode>();

            foreach (var map in campaignMaps)
            {
                bool prevOk = string.IsNullOrEmpty(map.requiredPreviousMapId)
                           || campaignMaps.Any(m => m.mapId == map.requiredPreviousMapId && m.isCompleted);

                if (prevOk && armyKarma >= map.requiredTotalArmyKarma)
                    result.Add(map);
            }
            return result;
        }

        public bool SelectNextCampaignMapByAdmiral(string targetMapId)
        {
            var unlocked = GetUnlockedCampaignMaps();
            if (!unlocked.Any(m => m.mapId == targetMapId)) return false;

            currentMapId = targetMapId;

            // Reset des upgrades d'armée temporaires de la bataille précédente (les profils/Karma/Rédemption restent intacts)
            if (ArmyAndSurvivalUpgradesManager.Instance != null)
                ArmyAndSurvivalUpgradesManager.Instance.ResetBattleArmyUpgrades();

            OnNextCampaignMapSelected?.Invoke(currentMapId);
            return true;
        }
    }
}