using System;
using UnityEngine;

namespace SamsaraShift.Gameplay.Squad
{
    public enum UnitRoleType
    {
        Infantry,
        Armor,
        Aviation,
        Support
    }

    [Serializable]
    public class PlayerPersistentRecord
    {
        public string playerId;
        public string playerName;
        public int totalKills;
        public int totalDeaths;
        public int daysSurvived;
        public int goodPoints;
        public int chaosPoints;
		public bool hasSurvivorTitle;
		public bool hasUsedOneTimeWeaponOrHullUpgrade;
    }
}

