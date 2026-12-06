using System;
using UnityEngine;

namespace SamsaraShift.Gameplay.World
{
    public class DualTimePlanetClock : MonoBehaviour
    {
        public static DualTimePlanetClock Instance { get; private set; }

        [Header("Horloge Terrestre Universelle (Flotte / Karma)")]
        public float earthDayDurationSeconds = 3600f; // 1 heure réelle = 24h terrestres
        public int earthDayCount = 1;
        [Range(0f, 24f)] public float earthHour = 6f; // Démarre à l'aube terrestre (06:00)

        [Header("Rotation Locale de la Planète (1.0 = normal, 0.33 = jour/nuit de 3j)")]
        public float localSolarSpeedMultiplier = 1.0f;
        public int localSolarDayCount = 1;
        [Range(0f, 24f)] public float localSolarHour = 6f;

        public event Action<int> OnEarthDawnTriggered;

        private void Awake() { Instance = this; }

        private void Update()
        {
            float earthHoursPerSec = 24f / Mathf.Max(60f, earthDayDurationSeconds);
            float prevEarthHour = earthHour;

            earthHour += earthHoursPerSec * Time.deltaTime;
            if (earthHour >= 24f)
            {
                earthHour -= 24f;
                earthDayCount++;
            }

            // Déclenche le bilan de Karma / renforts exactement à 06:00 heure terrestre
            if (prevEarthHour < 6f && earthHour >= 6f)
                OnEarthDawnTriggered?.Invoke(earthDayCount);

            // Avance le soleil local selon la rotation propre de la planète
            localSolarHour += earthHoursPerSec * localSolarSpeedMultiplier * Time.deltaTime;
            if (localSolarHour >= 24f)
            {
                localSolarHour -= 24f;
                localSolarDayCount++;
            }
        }

        public bool IsLocalPlanetNight()
        {
            return localSolarHour >= 20f || localSolarHour < 5.5f;
        }
    }
}