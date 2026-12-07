using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SpaceConvoyWar.Core;

namespace SpaceConvoyWar.Managers
{
    public enum RoleTier
    {
        Tier1_Basic = 1,
        Tier2_Specialist = 2,
        Tier3_Elite = 3
    }

    [Serializable]
    public class RosterSlot
    {
        public int slotIndex;
        public SoldierRoleId role;
        public RoleTier tier;
        public ArmyBranchPreference branch;
        public int outpostIndex;
        public int squadIndex;
        public bool isCaptainControlledSquad;
        public string occupantPlayerId;
        public bool reservedForRedemption;

        public bool IsFree => string.IsNullOrEmpty(occupantPlayerId);
    }

    public class ServerRosterAllocator150 : MonoBehaviour
    {
        public static ServerRosterAllocator150 Instance { get; private set; }

        [SerializeField] private KarmaChaosRulesTable rules;

        private readonly List<RosterSlot> _allSlots150 = new List<RosterSlot>(150);
        public IReadOnlyList<RosterSlot> AllSlots => _allSlots150;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildDefault150Roster();
        }

        private void Start()
        {
            if (DailyWarCycleDirector.Instance != null)
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 += HandleDailyJudgmentReallocation;
            if (KarmaChaosManager.Instance != null)
                KarmaChaosManager.Instance.OnPlayerRedeemedReturnToCruiser += HandlePlayerRedeemed;
        }

        private void OnDestroy()
        {
            if (DailyWarCycleDirector.Instance != null)
                DailyWarCycleDirector.Instance.OnDailyJudgment0800 -= HandleDailyJudgmentReallocation;
            if (KarmaChaosManager.Instance != null)
                KarmaChaosManager.Instance.OnPlayerRedeemedReturnToCruiser -= HandlePlayerRedeemed;
        }
		public void BuildDefault150Roster()
        {
            _allSlots150.Clear();
            int idx = 0;

            // 1. Haut Commandement & Gardes (8)
            AddSlot(ref idx, SoldierRoleId.General, RoleTier.Tier3_Elite, ArmyBranchPreference.Armored, -1, -1, false);
            for (int i = 0; i < 3; i++)
                AddSlot(ref idx, SoldierRoleId.GeneralBodyguard, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, -1, -1, false);

            AddSlot(ref idx, SoldierRoleId.Admiral, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, -1, false);
            for (int i = 0; i < 2; i++)
                AddSlot(ref idx, SoldierRoleId.AdmiralTurretGuard, RoleTier.Tier2_Specialist, ArmyBranchPreference.Aviation, -1, -1, false);

            AddSlot(ref idx, SoldierRoleId.Colonel, RoleTier.Tier3_Elite, ArmyBranchPreference.Infantry, -1, -1, false);

            // 2. Capitaines (2) & Unités Spéciales du Colonel (6)
            for (int op = 0; op < 2; op++)
            {
                AddSlot(ref idx, SoldierRoleId.OutpostCaptain, RoleTier.Tier3_Elite, ArmyBranchPreference.Infantry, op, -1, true);
                AddSlot(ref idx, SoldierRoleId.SpecialSniper, RoleTier.Tier3_Elite, ArmyBranchPreference.Infantry, op, -1, false);
                AddSlot(ref idx, SoldierRoleId.SpecialSpotter, RoleTier.Tier2_Specialist, ArmyBranchPreference.Infantry, op, -1, false);
                AddSlot(ref idx, SoldierRoleId.CombatSapper, RoleTier.Tier2_Specialist, ArmyBranchPreference.Infantry, op, -1, false);
            }

            // 3. Infanterie de Base : 14 escouades de 6 = 84 (4 Colonel + 3 Capitaine par poste)
            int squadCounter = 0;
            for (int op = 0; op < 2; op++)
            {
                for (int s = 0; s < 7; s++)
                {
                    bool isCapSquad = s >= 4;
                    AddSlot(ref idx, SoldierRoleId.SquadSergeant, RoleTier.Tier2_Specialist, ArmyBranchPreference.Infantry, op, squadCounter, isCapSquad);
                    AddSlot(ref idx, SoldierRoleId.SquadMedic, RoleTier.Tier2_Specialist, ArmyBranchPreference.Infantry, op, squadCounter, isCapSquad);
                    for (int r = 0; r < 4; r++)
                        AddSlot(ref idx, SoldierRoleId.Rifleman, RoleTier.Tier1_Basic, ArmyBranchPreference.Infantry, op, squadCounter, isCapSquad);
                    squadCounter++;
                }
            }

            // 4. SEALs : 2 escouades de 4 = 8
            for (int sq = 0; sq < 2; sq++)
            {
                AddSlot(ref idx, SoldierRoleId.SealLeader, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, 100 + sq, false);
                for (int m = 0; m < 3; m++)
                    AddSlot(ref idx, SoldierRoleId.SealOperator, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, 100 + sq, false);
            }

            // 5. Blindés : 4 Chars (8) + 4 Méchas (4) = 12
            for (int t = 0; t < 4; t++)
            {
                AddSlot(ref idx, SoldierRoleId.TankPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Armored, t % 2, -1, false);
                AddSlot(ref idx, SoldierRoleId.TankBowGunner, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, t % 2, -1, false);
            }
            for (int m = 0; m < 4; m++)
                AddSlot(ref idx, SoldierRoleId.MechPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Armored, m % 2, -1, false);

            // 6. Aviation (22) & Logistique Terrestre (8)
            for (int f = 0; f < 2; f++)
                AddSlot(ref idx, SoldierRoleId.FighterPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, -1, false);
            AddSlot(ref idx, SoldierRoleId.BomberPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, -1, false);
            AddSlot(ref idx, SoldierRoleId.BomberVentralGunner, RoleTier.Tier2_Specialist, ArmyBranchPreference.Aviation, -1, -1, false);

            for (int i = 0; i < 2; i++)
            {
                AddSlot(ref idx, SoldierRoleId.HeavyTransportPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, -1, false);
                AddSlot(ref idx, SoldierRoleId.LightTransportPilot, RoleTier.Tier2_Specialist, ArmyBranchPreference.Aviation, i, -1, false);
                AddSlot(ref idx, SoldierRoleId.SealTransportPilot, RoleTier.Tier3_Elite, ArmyBranchPreference.Aviation, -1, -1, false);
                AddSlot(ref idx, SoldierRoleId.GroundTransportDriver, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, i, -1, false);
                AddSlot(ref idx, SoldierRoleId.CorpseTruckDriver, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, i, -1, false);
                AddSlot(ref idx, SoldierRoleId.GroundVehicleGunner, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, i, -1, false);
                AddSlot(ref idx, SoldierRoleId.GroundVehicleGunner, RoleTier.Tier2_Specialist, ArmyBranchPreference.Armored, i, -1, false);
                for (int g = 0; g < 6; g++)
                    AddSlot(ref idx, SoldierRoleId.AirTransportGunner, RoleTier.Tier2_Specialist, ArmyBranchPreference.Aviation, -1, -1, false);
            }
        }
		private void AddSlot(ref int idx, SoldierRoleId role, RoleTier tier, ArmyBranchPreference branch, int outpost, int squad, bool captainSquad)
        {
            _allSlots150.Add(new RosterSlot { slotIndex = idx++, role = role, tier = tier, branch = branch, outpostIndex = outpost, squadIndex = squad, isCaptainControlledSquad = captainSquad });
        }

        private void HandleDailyJudgmentReallocation(List<PlayerWarProfile> survivors, List<PlayerWarProfile> toReassignNormal)
        {
            var survivorIds = new HashSet<string>(survivors.Select(s => s.playerId));
            foreach (var slot in _allSlots150)
            {
                if (!slot.IsFree && !survivorIds.Contains(slot.occupantPlayerId))
                {
                    slot.occupantPlayerId = null;
                    slot.reservedForRedemption = false;
                }
            }

            if (KarmaChaosManager.Instance == null) return;

            // Tous les non-survivants (morts normaux + chaotiques en Rédemption) passent au tirage par niveau (3 -> 2 -> 1)
            var allToDraw = new List<PlayerWarProfile>(toReassignNormal);
            foreach (var p in KarmaChaosManager.Instance.AllProfiles)
            {
                if (p.isInRedemption && !allToDraw.Contains(p))
                    allToDraw.Add(p);
            }

            var t3 = allToDraw.Where(p => KarmaChaosManager.Instance.GetEquipmentKarmaLevel(p) >= 3).ToList();
            var t2 = allToDraw.Where(p => KarmaChaosManager.Instance.GetEquipmentKarmaLevel(p) == 2).ToList();
            var t1 = allToDraw.Where(p => KarmaChaosManager.Instance.GetEquipmentKarmaLevel(p) <= 1).ToList();

            t2.AddRange(AssignTier(t3, RoleTier.Tier3_Elite, true));
            t1.AddRange(AssignTier(t2, RoleTier.Tier2_Specialist, false));
            var leftover = AssignTier(t1, RoleTier.Tier1_Basic, false);
            foreach (var p in leftover)
            {
                var free = _allSlots150.Where(s => s.IsFree).ToList();
                if (free.Count > 0) BindSlot(p, PickWeighted(free, p.preferredBranch));
            }
        }

        private List<PlayerWarProfile> AssignTier(List<PlayerWarProfile> list, RoleTier tier, bool checkOptIn)
        {
            var unassigned = new List<PlayerWarProfile>();
            for (int i = list.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); (list[i], list[j]) = (list[j], list[i]); }

            foreach (var p in list)
            {
                if (checkOptIn && !p.optInEliteRoles) { unassigned.Add(p); continue; }
                var free = _allSlots150.Where(s => s.IsFree && s.tier == tier).ToList();
                if (free.Count == 0) { unassigned.Add(p); continue; }
                BindSlot(p, PickWeighted(free, p.preferredBranch));
            }
            return unassigned;
        }

        private RosterSlot PickWeighted(List<RosterSlot> slots, ArmyBranchPreference pref)
        {
            float bonus = rules != null ? rules.preferredBranchBonusChance : 0.05f;
            float total = slots.Sum(s => 1f + (pref != ArmyBranchPreference.None && s.branch == pref ? bonus : 0f));
            float roll = UnityEngine.Random.Range(0f, total);
            foreach (var s in slots)
            {
                roll -= 1f + (pref != ArmyBranchPreference.None && s.branch == pref ? bonus : 0f);
                if (roll <= 0f) return s;
            }
            return slots[slots.Count - 1];
        }

        private void BindSlot(PlayerWarProfile p, RosterSlot s)
        {
            s.occupantPlayerId = p.playerId;
            s.reservedForRedemption = p.isInRedemption;
            p.assignedOutpostIndex = s.outpostIndex;
            p.assignedSquadIndex = s.squadIndex;
            // Si en Rédemption, il garde son rôle temporaire de pénitence jusqu'à chaos == 0, puis bascule sur s.role
            if (!p.isInRedemption) p.currentRole = s.role;
        }

        private void HandlePlayerRedeemed(PlayerWarProfile p)
        {
            var reserved = _allSlots150.FirstOrDefault(s => s.occupantPlayerId == p.playerId);
            if (reserved != null)
            {
                reserved.reservedForRedemption = false;
                p.currentRole = reserved.role;
                p.assignedOutpostIndex = reserved.outpostIndex;
                p.assignedSquadIndex = reserved.squadIndex;
            }
        }
    }
}