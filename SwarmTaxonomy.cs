namespace SamsaraShift.Gameplay.Swarm
{
    // Axe 1 : L'espèce physique de la créature
    public enum CreatureSpecies
    {
        Skitterer,      // Grouilleur rapide de base
        ShieldBearer,   // Porte-bouclier frontal
        Spitter,        // Cracheur d'acide léger
        FlameAnt,       // Fourmi lance-flamme (considérée CaC courte portée)
        Stalker,        // Traqueur furtif (chasseur de Medic)
        BroodLeech,     // Parasite / charognard de cadavres
        HeavyArtillery, // Colosse d'artillerie / DCA bio-plasma
        Behemoth,       // Bélier blindé anti-structures
        Shrieker        // Prédateur volant (peut avoir Grab)
    }

    // Axe 2 : Le statut hiérarchique
    public enum HierarchyRank
    {
        Drone,          // Soldat de base
        AlphaFemale,    // Chef de meute mobile
        Elite,          // Troupe spéciale de choc
        RoyalGuard,     // Garde du corps d'élite du Hive
        BroodQueen      // Reine de Nid (objectif final)
    }

    // Axe 3 : La doctrine individuelle de base
    public enum TacticalDoctrine
    {
        PackSwarm,          // Meute grégaire
        FrontlineBulwark,   // Bouclier d'avant-garde
        SoloAmbushHunter,   // Chasseur solitaire (voie solo : ne fusionne JAMAIS)
        ArtillerySupport,   // Soutien à distance
        CorpseScavenger     // Charognard de cadavres
    }

    // Les 10 emplacements (slots) précalculés d'une formation Total War (tous optionnels)
    public enum FormationSlotRole
    {
        Chef,           // Leader / Femelle Alpha (pivot central)
        LigneDef,       // Mur défensif frontal (Porte-Boucliers)
        Ligne1,         // 1re ligne Corps à Corps
        Ligne2,         // 2e ligne Corps à Corps (incluant Fourmis Lance-Flammes)
        Tireur1,        // Soutien distance / Cracheurs 1
        Tireur2,        // Soutien distance / Artillerie 2
        Solo1,          // Voltigeur / flanc-garde 1
        Solo2,          // Voltigeur / flanc-garde 2
        Volant1,        // Escorte aérienne gauche
        Volant2         // Escorte aérienne droite
    }

    // Catalogue de formations tactiques inspirées de Total War
    public enum TacticalFormationPreset
    {
        SwarmCloud,               // Nuée dispersée souple
        ShieldWallPhalanx,        // Phalange : LigneDef serrée devant, Ligne1/2 derrière, Tireurs en couverture
        CavalryWedge,             // Coin de cavalerie en V : percée rapide, Chef protégé au cœur
        SkirmisherLooseScreen,    // Tirailleurs harceleurs éparpillés en quinconce
        DoubleEnvelopmentCrescent,// Tenaille : centre creux, ailes avancées pour encercler
        OutpostSiegeBreach        // Assaut de base/avant-poste : bélier frontal + tir par-dessus + piqué aérien
    }

    // Les 4 Attitudes tactiques assignées à un groupe à sa création
    public enum GroupCombatStance
    {
        AggressiveAssault, // Offensif : 1-2 lignes + Def foncent, tireurs avancent à portée, volants prennent de l'altitude
        DefensiveHold,     // Défensif : tient la position pour laisser tirer ; si 50% de LigneDef meurent -> Ligne1 & 2 chargent
        SkirmisherMongol,  // Harceleur mobile : tire et se replie (kite) dès qu'un ennemi approche
        AmbushWait         // Embuscade : caché/immobile jusqu'au contact court puis charge surprise
    }

    // Capacité spéciale modulaire attribuable à n'importe quelle créature
    public enum CreatureSpecialAbility
    {
        None,
        FrontalBulwarkShield, // Réduit de 85% les dégâts frontaux
        LeapAndGrabToCave,    // Mante & Volant ravisseur : capture de jour vers grotte, mortel de nuit
        AcidAreaBarrage,      // Projectile acide à zone d'effet
        FlamethrowerBurst     // Jet de flammes courte portée (Fourmi lance-flamme)
    }

    // Axe 4 : L'affinité de cible
    public enum TargetPreference
    {
        ClosestThreat,
        MedicsAndWounded,
        FallenCorpses,
        StructuresAndArmor,
        AircraftAndTurrets
    }

    // Étiquette posée sur chaque entité humaine, véhicule ou structure
    public enum TargetCategory
    {
        StandardSoldier,
        Medic,
        WoundedSoldier,
        FallenCorpse,
        DestructibleCover,
        ArmoredVehicle,
        AircraftOrTurret
    }
}