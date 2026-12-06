namespace SamsaraShift.Core
{
    public static class GameConstants
    {
        // ==========================================
        // RANGS D'ÉQUIPEMENT & LOGISTIQUE (COLONEL)
        // ==========================================
        public const int K_MIN_EQUIPMENT_RANK = 1;
        public const int K_ELITE_DEFAULT_RANK = 2;
        public const int K_MAX_EQUIPMENT_RANK = 3;
        public const float K_KARMA_POINTS_PER_RANK = 100f;
        public const float K_VETERAN_DAY_KARMA_VALUE = 25f;

        // ==========================================
        // ÉCHELLE GLOBALE (1 000 JOUEURS) & PLANÈTE (150)
        // ==========================================
        public const int K_GLOBAL_ROSTER_CAPACITY = 1000;
        public const int K_MAX_PLAYERS_PER_PLANET = 150;
        public const int K_MAIN_HQ_BASE_CAPACITY = 70;
        public const int K_FORWARD_OUTPOST_CAPACITY = 40;
        public const int K_FORWARD_OUTPOST_COUNT = 2;
        public const float K_PLANET_MAP_SIZE_METERS = 4000f; // Carte 4 km x 4 km

        // ==========================================
        // ORGANISATION DES ESCOUAIDES & PORTÉES
        // ==========================================
        public const int K_MIN_HUMAN_FORCE_ON_MAP = 15;
        public const int K_MAX_SQUAD_SIZE = 5;
        public const int K_BLITZKRIEG_FORMATION_MIN_UNITS = 10;
        public const float K_MAX_TACTICAL_ORDER_RANGE = 80f;
        public const float K_MAX_RECON_PING_RANGE = 250f;
        public const float K_SPECIALIST_ALERT_RADIUS = 150f;

        // ==========================================
        // BALISTIQUE & BONUS PAR RANG D'ARME
        // ==========================================
        public const float K_RANK2_ACCURACY_BONUS = 10f;
        public const float K_RANK3_SCOPE_ACCURACY_BONUS = 25f;

        public const float K_RANK2_MAGAZINE_MULT = 1.20f;
        public const float K_RANK3_MAGAZINE_MULT = 1.35f;

        public const float K_RANK2_FIRERATE_MULT = 1.10f;
        public const float K_RANK3_FIRERATE_MULT = 1.18f;

        public const float K_RANK2_DAMAGE_MULT = 1.12f;
        public const float K_RANK3_DAMAGE_MULT = 1.25f;

        public const float K_RANK2_RANGE_MULT = 1.10f;
        public const float K_RANK3_RANGE_MULT = 1.25f;

        // ==========================================
        // BLINDAGE, HIVE & NUÉES DE L'ESSAIM
        // ==========================================
        public const float K_FRONTAL_SHIELD_DAMAGE_REDUCTION = 0.85f;
        public const float K_ALPHA_AURA_SPEED_BONUS = 1.25f;
        public const float K_NEST_LOUD_GUNFIRE_ALERT_RADIUS = 65f;
        public const float K_NEST_SILENCED_GUNFIRE_ALERT_RADIUS = 14f;
        public const int K_STAGING_SWARM_RELEASE_THRESHOLD = 18; // Seuil de regroupement avant assaut massif
        public const float K_HIVE_ANTI_SOLO_DEFENSE_RADIUS = 120f;

        // ==========================================
        // TEMPS UNIVERSEL & CYCLE JOUR / NUIT
        // ==========================================
        public const float K_DEFAULT_PLANET_DAY_SECONDS = 3600f; // 1 jour en jeu = 60 min réelles
        public const float K_SUNRISE_HOUR = 6f;
        public const float K_NIGHTFALL_HOUR = 20f;
    }
}