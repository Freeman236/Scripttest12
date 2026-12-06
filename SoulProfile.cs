using System;

namespace SamsaraShift.Core.Persistence
{
    public enum MilitaryCorps
    {
        Infantry,
        Armor,
        Aviation,
        SpaceFleet
    }

    public enum ShiftZone
    {
        Alpha_Europe,
        Bravo_Americas,
        Charlie_AsiaOceania
    }

    [Serializable]
    public class SoulProfile
    {
        public string PlayerId;
        public string Callsign;
        public ShiftZone PreferredShift = ShiftZone.Alpha_Europe;
        public MilitaryCorps PreferredCorps = MilitaryCorps.Infantry;

        // Alignement D&D : -100 (Chaotique / Mauvais) à +100 (Loyal / Bon)
        public float LawfulChaoticScore;
        public float GoodEvilScore;

        // Statistiques cumulées sur l'ensemble des réincarnations
        public int TotalLives;
        public int SurvivedShifts;
        public int FriendlyKills;
        public int AlliesSaved;
        public int OrdersCompleted;
    }
}