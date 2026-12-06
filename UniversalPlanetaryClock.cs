using System;
using UnityEngine;
using SamsaraShift.Core;

namespace SamsaraShift.Gameplay.World
{
    public class UniversalPlanetaryClock : MonoBehaviour
    {
        public static UniversalPlanetaryClock Instance { get; private set; }

        [Header("Horloge Universelle (Synchronisée Espace <-> Planète)")]
        [Tooltip("Temps universel écoulé en secondes depuis le lancement de la campagne")]
        public double universalElapsedSeconds = 900.0; // Démarre à 06:00 (Aube) si cycle = 3600s
        public float timeScaleMultiplier = 1.0f;

        [Header("Paramètres de la Planète / Secteur Actuel")]
        public float planetDayDurationSeconds = GameConstants.K_DEFAULT_PLANET_DAY_SECONDS;
        [Range(0f, 24f)] public float sectorLongitudeHourOffset = 0f;

        [Header("Éclairage Solaire de la Carte (Optionnel)")]
        public Light sunDirectionalLight;

        public event Action OnNewDawnReached;
        private int _lastRecordedDayIndex = -1;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            universalElapsedSeconds += Time.deltaTime * timeScaleMultiplier;
            UpdateSunRotation();
            CheckDayRollover();
        }

        // Retourne l'heure locale de la planète entre 0.0 et 24.0 (cohérente depuis l'espace ou le sol)
        public float GetLocalPlanetHour()
        {
            float normalizedDay = (float)((universalElapsedSeconds % planetDayDurationSeconds) / planetDayDurationSeconds);
            return (normalizedDay * 24f + sectorLongitudeHourOffset) % 24f;
        }

        public bool IsNightTime()
        {
            float hour = GetLocalPlanetHour();
            return (hour >= GameConstants.K_NIGHTFALL_HOUR || hour != Mathf.Max(hour, GameConstants.K_SUNRISE_HOUR));
        }

        public string GetFormattedLocalTime()
        {
            float hourFloat = GetLocalPlanetHour();
            int hours = Mathf.FloorToInt(hourFloat);
            int minutes = Mathf.FloorToInt((hourFloat - hours) * 60f);
            string phase = IsNightTime() ? "NUIT" : "JOUR";
            return hours.ToString("00") + ":" + minutes.ToString("00") + " [" + phase + "]";
        }

        private void UpdateSunRotation()
        {
            if (sunDirectionalLight == null) return;

            // 06:00 = lever (0°), 12:00 = zénith (90°), 18:00 = coucher (180°)
            float hour = GetLocalPlanetHour();
            float sunPitch = ((hour - 6f) / 24f) * 360f;
            sunDirectionalLight.transform.rotation = Quaternion.Euler(sunPitch, 35f, 0f);
        }

        private void CheckDayRollover()
        {
            int currentDayIndex = Mathf.FloorToInt((float)(universalElapsedSeconds / planetDayDurationSeconds));
            if (_lastRecordedDayIndex != -1 && currentDayIndex != _lastRecordedDayIndex)
            {
                OnNewDawnReached?.Invoke();
            }
            _lastRecordedDayIndex = currentDayIndex;
        }
    }
}