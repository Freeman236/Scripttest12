using UnityEngine;

namespace SamsaraShift.Gameplay.Player
{
    public enum SoldierSpecialtyClass
    {
        Rifleman,       // Infanterie polyvalente
        MarksmanScout,  // Éclaireur / Tireur d'élite
        HeavyGunner,    // Soutien lourd / Mitrailleur
        AntiArmor,      // Spécialiste antichar / Lance-roquettes
        CombatMedic,    // Médecin de combat
        FieldOfficer    // Officier / Sergent / Colonel
    }

    public class SoldierClassProfile : MonoBehaviour
    {
        [Header("Spécialité du Soldat")]
        public SoldierSpecialtyClass soldierClass = SoldierSpecialtyClass.Rifleman;

        [Header("Précision & Stabilité Propres au Soldat")]
        [Tooltip("Dispersion angulaire de base du soldat immobile (en degrés)")]
        public float baseSoldierSpreadDeg = 1.2f;

        [Tooltip("Multiplicateur de dispersion en position accroupie (plus bas = plus précis)")]
        public float crouchStabilityMultiplier = 0.55f;

        [Tooltip("Poids du paquetage et de l'armure du soldat (hors arme)")]
        public float baseGearWeightKg = 10f;
    }
}