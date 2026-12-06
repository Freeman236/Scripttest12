using System.IO;
using UnityEngine;

namespace SamsaraShift.Core.Persistence
{
    public interface ISoulRepository
    {
        SoulProfile LoadOrCreate(string playerId, string defaultCallsign);
        void Save(SoulProfile profile);
    }

    public class JsonSoulRepository : ISoulRepository
    {
        private readonly string _saveDirectory;

        public JsonSoulRepository()
        {
            _saveDirectory = Path.Combine(Application.persistentDataPath, "Souls");
            if (!Directory.Exists(_saveDirectory))
            {
                Directory.CreateDirectory(_saveDirectory);
            }
        }

        public SoulProfile LoadOrCreate(string playerId, string defaultCallsign)
        {
            string filePath = GetFilePath(playerId);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                SoulProfile existing = JsonUtility.FromJson<SoulProfile>(json);
                if (existing != null) return existing;
            }

            var newProfile = new SoulProfile
            {
                PlayerId = playerId,
                Callsign = defaultCallsign,
                LawfulChaoticScore = 0f,
                GoodEvilScore = 0f
            };

            Save(newProfile);
            return newProfile;
        }

        public void Save(SoulProfile profile)
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.PlayerId)) return;

            string json = JsonUtility.ToJson(profile, prettyPrint: true);
            File.WriteAllText(GetFilePath(profile.PlayerId), json);
        }

        private string GetFilePath(string playerId)
        {
            string safeId = string.Join("_", playerId.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_saveDirectory, $"{safeId}.json");
        }
    }
}