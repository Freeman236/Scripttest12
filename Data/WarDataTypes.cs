using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceConvoyWar.Core
{
    public enum ArmyBranchPreference
    {
        None = 0,
        Infantry = 1,
        Armored = 2,
        Aviation = 3
    }

    public enum SoldierRoleId
    {
        // Haut Commandement & Gardes (8)
        General,
        GeneralBodyguard,
        Admiral,
        AdmiralTurretGuard,
        Colonel,

        // Officiers de terrain & Spécialistes Colonel (8)
        OutpostCaptain,
        SpecialSniper,
        SpecialSpotter,
        CombatSapper,

        // Infanterie de base (84 : 14 x 6)
        SquadSergeant,
        Rifleman,
        SquadMedic,

        // Forces Spéciales SEALs (8 : 2 x 4)
        SealLeader,
        SealOperator,

        // Corps Blindé (12)
        TankPilot,
        TankBowGunner,
        MechPilot,

        // Flotte Aérienne (22)
        FighterPilot,
        BomberPilot,
        BomberVentralGunner,
        HeavyTransportPilot,
        LightTransportPilot,
        SealTransportPilot,
        AirTransportGunner,

        // Logistique Terrestre (8)
        GroundTransportDriver,
        CorpseTruckDriver,
        GroundVehicleGunner,

        // Classes de Rédemption (effectif variable)
        RedemptionStretcherBearer,
        RedemptionAmmoSupplier
    }

    [Serializable]
    public class PlayerWarProfile
    {
        public string playerId;
        public string displayName;

        // Préférences joueur
        public bool optInEliteRoles = true;
        public ArmyBranchPreference preferredBranch = ArmyBranchPreference.None;

        // Moral & Progression
        public int karmaPoints = 100;
        public int chaosPoints = 0;
        public int consecutiveDaysSurvived = 0;

        // États de journée (réévalués au Jugement de 08h00)
        public SoldierRoleId currentRole = SoldierRoleId.Rifleman;
        public int assignedOutpostIndex = 0; // 0 = Nord, 1 = Sud, -1 = Base Principale / Croiseur
        public int assignedSquadIndex = -1;
        public bool diedDuringCurrentDay = false;
        public bool isInRedemption = false;
        public bool hasExperiencedHiveLarder = false;
        public bool isNewRecruitOnAdvancedMap = false;

        // Rangs de survie individuels (3 + 1 + 1 = 5 max)
        public int survivalBranch1Rank = 0; // 0..3
        public bool survivalBranch2Unlocked = false;
        public bool survivalBranch3Unlocked = false;

        public void ResetSurvivalUpgrades()
        {
            survivalBranch1Rank = 0;
            survivalBranch2Unlocked = false;
            survivalBranch3Unlocked = false;
        }
    }
}