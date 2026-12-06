using UnityEngine;
using SamsaraShift.Core.Persistence;

namespace SamsaraShift.Gameplay.Karma
{
    public enum SoldierRole
    {
        EnemyLarderPrisoner, // Mauvais chronique : garde-manger de la ruche
        PenalTrooper,        // Mauvais / Chaotique : 1ère ligne sans armure
        LineInfantry,        // Neutre / Débutant : fusilier de ligne
        CombatMedic,         // Bon : médecin de combat
        SquadSergeant,       // Loyal + Bon : chef d'escouade (ordres 3D)
        TankCommander,       // Loyal + Bon : chef de char
        DropshipPilot,       // Très Loyal + Bon : pilote de transport de troupes
        FleetOfficer         // Exemplaire : officier de passerelle / amiral
    }

    public class CosmicKarmaService
    {
        private readonly ISoulRepository _repository;
        private int _currentLifeFriendlyKills;

        public CosmicKarmaService(ISoulRepository repository)
        {
            _repository = repository;
        }

        public void RecordAction(SoulProfile profile, float lawfulDelta, float goodDelta)
        {
            profile.LawfulChaoticScore = Mathf.Clamp(profile.LawfulChaoticScore + lawfulDelta, -100f, 100f);
            profile.GoodEvilScore = Mathf.Clamp(profile.GoodEvilScore + goodDelta, -100f, 100f);
            _repository.Save(profile);
        }

        public bool RegisterFriendlyFire(SoulProfile attackerProfile, bool isFatal)
        {
            if (!isFatal)
            {
                RecordAction(attackerProfile, -2f, -2f);
                return false; // Simple tir accidentel : avertissement
            }

            attackerProfile.FriendlyKills++;
            _currentLifeFriendlyKills++;
            RecordAction(attackerProfile, -15f, -20f);

            // Seuil anti-troll : 2 meurtres d'alliés dans la même vie = exécution + garde-manger
            if (_currentLifeFriendlyKills >= 2)
            {
                attackerProfile.GoodEvilScore = Mathf.Min(attackerProfile.GoodEvilScore, -70f);
                attackerProfile.LawfulChaoticScore = Mathf.Min(attackerProfile.LawfulChaoticScore, -80f);
                _repository.Save(attackerProfile);
                return true; // Déclenche la sanction immédiate
            }

            return false;
        }

        public SoldierRole EvaluateNextIncarnation(SoulProfile profile)
        {
            if (profile.GoodEvilScore <= -60f)
                return SoldierRole.EnemyLarderPrisoner;

            if (profile.GoodEvilScore <= -25f || profile.LawfulChaoticScore <= -50f)
                return SoldierRole.PenalTrooper;

            if (profile.LawfulChaoticScore >= 70f && profile.GoodEvilScore >= 70f)
                return SoldierRole.FleetOfficer;

            if (profile.LawfulChaoticScore >= 45f && profile.GoodEvilScore >= 45f)
            {
                return profile.PreferredCorps switch
                {
                    MilitaryCorps.Aviation => SoldierRole.DropshipPilot,
                    MilitaryCorps.Armor => SoldierRole.TankCommander,
                    _ => SoldierRole.SquadSergeant
                };
            }

            if (profile.GoodEvilScore >= 25f)
                return SoldierRole.CombatMedic;

            return SoldierRole.LineInfantry;
        }
    }
}