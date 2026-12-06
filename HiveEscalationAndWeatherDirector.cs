using UnityEngine;
using SamsaraShift.Gameplay.Missions;

namespace SamsaraShift.Gameplay.Swarm
{
    public enum DailyHiveMutationEvent { NormalCycle, HiveFrenzy24h, SingleSpeciesBroodDefect }
    public enum PlanetWeatherState { ClearEquatorial, HeavyJungleRain, DenseCanopyFog, IonStorm }

    public class HiveEscalationAndWeatherDirector : MonoBehaviour
    {
        public static HiveEscalationAndWeatherDirector Instance { get; private set; }

        [Header("Événement Matinal de la Ruche (Tiré à l'Aube)")]
        public DailyHiveMutationEvent todayHiveEvent = DailyHiveMutationEvent.NormalCycle;
        public int forcedSingleSpeciesIndex = 0;

        [Header("Escalade de Pression (Vétérans Survivants)")]
        public float veteranPressureMultiplier = 1.0f;

        [Header("Waypoints Opportunistes & Météo Planétaire")]
        public Transform[] opportunisticRearWaypoints;
        public float opportunisticSpawnInterval = 45f;
        public PlanetWeatherState currentWeather = PlanetWeatherState.ClearEquatorial;

        private float opportunisticTimer = 0f;

        private void Awake() { Instance = this; }

        private void Update()
        {
            // Alimente l'arrière de la carte en rythme lent tant que les 2 Avant-Postes ne sont pas tous repris
            if (OutpostAndLandingDirector.Instance == null) return;
            if (OutpostAndLandingDirector.Instance.currentPhase != PlanetCampaignPhase.ActiveFrontline) return;

            bool allOutpostsSecured = true;
            var ops = OutpostAndLandingDirector.Instance.outposts;
            for (int i = 0; i != ops.Length; i++)
                if (!ops[i].isControlledByHumans) allOutpostsSecured = false;

            if (allOutpostsSecured || opportunisticRearWaypoints == null || opportunisticRearWaypoints.Length == 0) return;

            opportunisticTimer += Time.deltaTime;
            if (opportunisticTimer >= opportunisticSpawnInterval)
            {
                opportunisticTimer = 0f;
                // Sélectionne un waypoint opportuniste aléatoire pour maintenir la tension
                Transform chosenWp = opportunisticRearWaypoints[Random.Range(0, opportunisticRearWaypoints.Length)];
            }
        }

        // Appelé chaque matin à l'aube lors du bilan de Karma
        public void RollMorningHiveAndWeather(int veteransAliveOver3Days, int totalAlivePlayers, int availableSpeciesCount)
        {
            float vetRatio = totalAlivePlayers > 0 ? (float)veteransAliveOver3Days / totalAlivePlayers : 0f;
            veteranPressureMultiplier = 1f + Mathf.Clamp(vetRatio * 0.45f, 0f, 0.45f);

            int roll = Random.Range(0, 100);
            if (roll < 20) todayHiveEvent = DailyHiveMutationEvent.HiveFrenzy24h;
            else if (roll < 35 && availableSpeciesCount > 0)
            {
                todayHiveEvent = DailyHiveMutationEvent.SingleSpeciesBroodDefect;
                forcedSingleSpeciesIndex = Random.Range(0, availableSpeciesCount);
            }
            else todayHiveEvent = DailyHiveMutationEvent.NormalCycle;

            currentWeather = (PlanetWeatherState)Random.Range(0, 4);
        }

        public float GetEffectiveHiveSpawnRateMultiplier()
        {
            float frenzyMult = todayHiveEvent == DailyHiveMutationEvent.HiveFrenzy24h ? 1.35f : 1.0f;
            return veteranPressureMultiplier * frenzyMult;
        }
		public bool IsHiveInLocalNightRegime()
        {
            if (SamsaraShift.Gameplay.World.DualTimePlanetClock.Instance == null) return false;
            return SamsaraShift.Gameplay.World.DualTimePlanetClock.Instance.IsLocalPlanetNight();
        }

        // Appelé au lever du soleil local de la planète (ex. tous les 3 jours terrestres sur une planète Pitch Black)
        public void OnLocalPlanetSunrise(int availableSpeciesCount)
        {
            RollMorningHiveAndWeather(0, 1, availableSpeciesCount);
        }
		
    }
}