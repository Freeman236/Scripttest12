using System;
using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.Squad
{
    public enum ArmyBranch { Infanterie, Blindes, Espace }
    public enum ClassAccessLevel { Level1 = 1, Level2 = 2, Level3 = 3, StarCommand = 4 }

    public enum OfficialSoldierClassId
    {
        Fusilier, Medic, MitrailleurLourd, Antichar, Sergent,
        PiloteCorbillard, GunnerCorbillard, PiloteVbm, GunnerVbm, PiloteMecha, GunnerChar, PiloteChar,
        GardeDuGeneral, Colonel, SniperColonel, SapeurDuColonel,
        ChefSeal, SniperSeal, EclaireurMedicSeal, SapeurSeal,
        PiloteTransportSeal, GunnerTransportSeal, PiloteTransportLeger, GunnerTransportLeger,
        PiloteTransportLourd, GunnerTransportLourd, PiloteChasseur, PiloteBombardier, GunnerBombardier,
        General, Amiral
    }

    [Serializable]
    public struct SoldierClassDefinition
    {
        public OfficialSoldierClassId classId;
        public bool isSquadOrVehicleLeader;
        public ClassAccessLevel requiredLevel;
        public ArmyBranch armyBranch;
        public bool hasObjectiveBinoculars;
    }

    public class ClassHierarchyAndKarmaTable : MonoBehaviour
    {
        public static ClassHierarchyAndKarmaTable Instance { get; private set; }

        [Header("Seuils de Karma pour Monter de Niveau (1 -> 2 -> 3)")]
        public int karmaForLevel2 = 100;
        public int karmaForLevel3 = 250;

        [Header("Barème des Récompenses de Karma")]
        public int karmaStandardKill = 3;
        public int karmaEliteOrDcaKill = 20;
        public int karmaMissionCompleted = 30;
        public int karmaReviveWounded = 15;
        public int karmaHearseBodyRecovered = 20;
        public int karmaBinocularObjectiveSpot = 10;

        public static readonly SoldierClassDefinition[] OfficialClassCatalog = new SoldierClassDefinition[]
        {
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Fusilier, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Medic, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.MitrailleurLourd, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Antichar, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Sergent, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = true },

            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteCorbillard, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerCorbillard, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteVbm, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerVbm, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteMecha, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerChar, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteChar, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Blindes, hasObjectiveBinoculars = false },

            new SoldierClassDefinition { classId = OfficialSoldierClassId.GardeDuGeneral, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Colonel, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.SniperColonel, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.SapeurDuColonel, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },

            new SoldierClassDefinition { classId = OfficialSoldierClassId.ChefSeal, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.SniperSeal, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.EclaireurMedicSeal, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.SapeurSeal, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },

            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteTransportSeal, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerTransportSeal, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteTransportLeger, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerTransportLeger, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteTransportLourd, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerTransportLourd, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level1, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteChasseur, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.PiloteBombardier, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.Level3, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.GunnerBombardier, isSquadOrVehicleLeader = false, requiredLevel = ClassAccessLevel.Level2, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = true },

            new SoldierClassDefinition { classId = OfficialSoldierClassId.General, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.StarCommand, armyBranch = ArmyBranch.Infanterie, hasObjectiveBinoculars = false },
            new SoldierClassDefinition { classId = OfficialSoldierClassId.Amiral, isSquadOrVehicleLeader = true, requiredLevel = ClassAccessLevel.StarCommand, armyBranch = ArmyBranch.Espace, hasObjectiveBinoculars = false }
        };

        private void Awake() { Instance = this; }

        public static SoldierClassDefinition GetDefinition(OfficialSoldierClassId id) => OfficialClassCatalog[(int)id];

        public ClassAccessLevel ComputeUnlockedLevel(int netKarma, bool optedInStarCommand)
        {
            if (netKarma >= karmaForLevel3)
                return optedInStarCommand ? ClassAccessLevel.StarCommand : ClassAccessLevel.Level3;
            if (netKarma >= karmaForLevel2)
                return ClassAccessLevel.Level2;
            return ClassAccessLevel.Level1;
        }
    }
}