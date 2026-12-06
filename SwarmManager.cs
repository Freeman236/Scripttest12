using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.Swarm
{
    public class SwarmManager : MonoBehaviour
    {
        public static SwarmManager Instance { get; private set; }

        [Header("Cible Primaire (Objectif par défaut)")]
        public Transform primaryObjective;

        [Header("Configuration par Défaut des Nouveaux Groupes")]
        public TacticalFormationPreset defaultFormationPreset = TacticalFormationPreset.ShieldWallPhalanx;
        public GroupCombatStance defaultGroupStance = GroupCombatStance.AggressiveAssault;
        public float gatherRadius = 16f;
        public float mergeRadius = 18f;
        public float aggroRadius = 90f;

        [Header("Paramètres de vague de test")]
        public GameObject swarmCreaturePrefab;
        public Transform[] spawnPoints;
        public float spawnInterval = 0.8f;
        public int maxActiveCreatures = 40;
        [Range(0f, 1f)] public float alphaFemaleChance = 0.35f;

        public class BroodGroup
        {
            public int id;
            public TacticalFormationPreset formationPreset;
            public GroupCombatStance stance;
            public SwarmCreatureAgent leader;
            public bool hasAlphaFemale;
            public bool hadAlphaFemale;
            public bool isVengeanceFrenzy;
            public bool isEngagedInCombat;
            public bool frontlineBrokenCharge;
            public int initialShieldLineCount;
            public bool hasPassedFirstWaypoint;
            public SwarmMapWaypoint currentWaypoint;
            public readonly List<SwarmCreatureAgent> members = new List<SwarmCreatureAgent>();

            public Vector3 GetCenter()
            {
                if (leader != null) return leader.transform.position;
                Vector3 sum = Vector3.zero; int count = 0;
                for (int i = 0; i < members.Count; i++)
                    if (members[i] != null) { sum += members[i].transform.position; count++; }
                return count > 0 ? sum / count : Vector3.zero;
            }
        }

        private readonly List<SwarmCreatureAgent> _allCreatures = new List<SwarmCreatureAgent>();
        private readonly Dictionary<int, BroodGroup> _groups = new Dictionary<int, BroodGroup>();
        private int _nextGroupId = 1;
        private int _routeRotationIndex;
        private float _nextSpawnTime;

        private void Awake() { Instance = this; }

        private void Update()
        {
            HandleWaveSpawning();
            CleanDeadMembers();
            TryMergeNearbyGroups();
            UpdateGroupStatesAndLeaders();
            TickAllCreatures(Time.deltaTime);
        }

        private void HandleWaveSpawning()
        {
            if (swarmCreaturePrefab == null || spawnPoints == null || spawnPoints.Length == 0) return;
            if (Time.time < _nextSpawnTime || _allCreatures.Count >= maxActiveCreatures) return;
            _nextSpawnTime = Time.time + spawnInterval;
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector2 jitter = Random.insideUnitCircle * 2.5f;
            GameObject obj = Instantiate(swarmCreaturePrefab, point.position + new Vector3(jitter.x, 0f, jitter.y), point.rotation);
            SwarmCreatureAgent agent = obj.GetComponent<SwarmCreatureAgent>();
            if (agent != null && Random.value <= alphaFemaleChance) agent.ApplyRankConfiguration(HierarchyRank.AlphaFemale);
        }

        private bool CanJoinGroup(SwarmCreatureAgent c) =>
            c != null && !c.isSoloRouteUnit && c.doctrine != TacticalDoctrine.SoloAmbushHunter;

        public void RegisterCreature(SwarmCreatureAgent creature)
        {
            if (creature == null) return;
            if (!_allCreatures.Contains(creature)) _allCreatures.Add(creature);
            if (CanJoinGroup(creature)) AssignToOrCreateGroup(creature);
            else creature.groupId = -1;
        }

        public void UnregisterCreature(SwarmCreatureAgent creature)
        {
            if (creature == null) return;
            _allCreatures.Remove(creature);
            if (creature.groupId != -1 && _groups.TryGetValue(creature.groupId, out BroodGroup group))
            {
                group.members.Remove(creature);
                if (group.members.Count > 0) PrecomputeGroupFormationSlots(group);
            }
        }
		public int CreateConfiguredGroup(TacticalFormationPreset preset, GroupCombatStance stance, SwarmMapWaypoint startWp, List<SwarmCreatureAgent> units)
        {
            BroodGroup g = new BroodGroup { id = _nextGroupId++, formationPreset = preset, stance = stance, currentWaypoint = startWp != null ? startWp : PickNextStartWaypoint() };
            if (units != null)
                for (int i = 0; i < units.Count; i++)
                    if (units[i] != null) { units[i].isSoloRouteUnit = false; units[i].groupId = g.id; g.members.Add(units[i]); }
            _groups[g.id] = g; SelectGroupLeader(g); PrecomputeGroupFormationSlots(g); RecordInitialShieldCount(g);
            return g.id;
        }

        private void AssignToOrCreateGroup(SwarmCreatureAgent creature)
        {
            if (creature.groupId != -1 && _groups.ContainsKey(creature.groupId)) return;
            BroodGroup best = null; float bestSqr = gatherRadius * gatherRadius;
            foreach (var kvp in _groups)
            {
                BroodGroup g = kvp.Value;
                if (g.members.Count == 0 || g.hasPassedFirstWaypoint) continue;
                float d2 = (g.GetCenter() - creature.transform.position).sqrMagnitude;
                if (d2 < bestSqr) { bestSqr = d2; best = g; }
            }
            if (best == null)
            {
                best = new BroodGroup { id = _nextGroupId++, formationPreset = defaultFormationPreset, stance = defaultGroupStance, currentWaypoint = PickNextStartWaypoint() };
                _groups[best.id] = best;
            }
            creature.groupId = best.id; best.members.Add(creature);
            SelectGroupLeader(best); PrecomputeGroupFormationSlots(best); RecordInitialShieldCount(best);
        }

        private SwarmMapWaypoint PickNextStartWaypoint()
        {
            List<SwarmMapWaypoint> starts = new List<SwarmMapWaypoint>();
            for (int i = 0; i < SwarmMapWaypoint.AllMapWaypoints.Count; i++)
            {
                var wp = SwarmMapWaypoint.AllMapWaypoints[i];
                if (wp != null && wp.isRouteStartPoint && wp.tactic == SwarmRouteTactic.MainSwarm) starts.Add(wp);
            }
            if (starts.Count == 0) return null;
            return starts[(_routeRotationIndex++) % starts.Count];
        }

        private void CleanDeadMembers()
        {
            List<int> empty = null;
            foreach (var kvp in _groups)
            {
                BroodGroup g = kvp.Value; int before = g.members.Count;
                g.members.RemoveAll(m => m == null);
                if (g.members.Count == 0) { if (empty == null) empty = new List<int>(); empty.Add(kvp.Key); }
                else if (g.members.Count != before) { SelectGroupLeader(g); PrecomputeGroupFormationSlots(g); }
            }
            if (empty != null) for (int i = 0; i < empty.Count; i++) _groups.Remove(empty[i]);
        }

        private void TryMergeNearbyGroups()
        {
            List<BroodGroup> list = new List<BroodGroup>(_groups.Values);
            float r2 = mergeRadius * mergeRadius;
            for (int i = 0; i < list.Count; i++)
            {
                BroodGroup a = list[i]; if (a.members.Count == 0 || !a.hasPassedFirstWaypoint) continue;
                for (int j = i + 1; j < list.Count; j++)
                {
                    BroodGroup b = list[j]; if (b.members.Count == 0 || !b.hasPassedFirstWaypoint) continue;
                    if ((a.GetCenter() - b.GetCenter()).sqrMagnitude <= r2)
                    {
                        if (b.members.Count > a.members.Count) { a.stance = b.stance; a.formationPreset = b.formationPreset; }
                        for (int m = 0; m < b.members.Count; m++) if (b.members[m] != null) { b.members[m].groupId = a.id; a.members.Add(b.members[m]); }
                        if (b.isEngagedInCombat) a.isEngagedInCombat = true;
                        b.members.Clear(); SelectGroupLeader(a); PrecomputeGroupFormationSlots(a); RecordInitialShieldCount(a);
                    }
                }
            }
        }

        private void SelectGroupLeader(BroodGroup g)
        {
            if (g.members.Count == 0) return;
            SwarmCreatureAgent alpha = null;
            for (int i = 0; i < g.members.Count; i++)
                if (g.members[i] != null && (g.members[i].rank == HierarchyRank.AlphaFemale || g.members[i].assignedSlotRole == FormationSlotRole.Chef)) { alpha = g.members[i]; break; }
            g.hasAlphaFemale = (alpha != null);
            if (alpha != null) { g.hadAlphaFemale = true; g.leader = alpha; }
            else { if (g.hadAlphaFemale) g.isVengeanceFrenzy = true; if (g.leader == null || !g.members.Contains(g.leader)) g.leader = g.members[0]; }
        }

        private void RecordInitialShieldCount(BroodGroup g)
        {
            int s = 0;
            for (int i = 0; i < g.members.Count; i++) if (g.members[i] != null && g.members[i].assignedSlotRole == FormationSlotRole.LigneDef) s++;
            if (s > g.initialShieldLineCount) g.initialShieldLineCount = s;
        }

        public void PrecomputeGroupFormationSlots(BroodGroup g)
        {
            if (g == null || g.members.Count == 0) return;
            var buckets = new Dictionary<FormationSlotRole, List<SwarmCreatureAgent>>();
            for (int i = 0; i < g.members.Count; i++)
            {
                var u = g.members[i]; if (u == null) continue;
                FormationSlotRole slot = (u == g.leader) ? FormationSlotRole.Chef : u.assignedSlotRole;
                if (!buckets.ContainsKey(slot)) buckets[slot] = new List<SwarmCreatureAgent>();
                buckets[slot].Add(u);
            }
            foreach (var kvp in buckets)
                for (int idx = 0; idx < kvp.Value.Count; idx++)
                    kvp.Value[idx].formationOffset = ComputeStaticRoleOffset(g.formationPreset, kvp.Key, idx, kvp.Value.Count);
        }

        private Vector3 ComputeStaticRoleOffset(TacticalFormationPreset preset, FormationSlotRole role, int idx, int total)
        {
            if (role == FormationSlotRole.Chef) return Vector3.zero;
            float sp = (preset == TacticalFormationPreset.SkirmisherLooseScreen) ? 4.8f : 2.6f;
            float cx = (idx - (total - 1) * 0.5f) * sp; int row = idx / 5;
            switch (role)
            {
                case FormationSlotRole.LigneDef: return new Vector3(cx, 0f, 5.5f - row * 2.2f);
                case FormationSlotRole.Ligne1:
                    if (preset == TacticalFormationPreset.CavalryWedge) return new Vector3(cx * 0.8f, 0f, 6f - Mathf.Abs(cx) * 0.75f);
                    if (preset == TacticalFormationPreset.DoubleEnvelopmentCrescent) return new Vector3(cx * 1.3f, 0f, 2.5f + Mathf.Abs(cx) * 0.55f);
                    return new Vector3(cx, 0f, 2.8f - row * 2.2f);
                case FormationSlotRole.Ligne2: return new Vector3(cx, 0f, -2.5f - row * 2.4f);
                case FormationSlotRole.Tireur1: return new Vector3(-3.5f - idx * 2.5f, 0f, -6.5f);
                case FormationSlotRole.Tireur2: return new Vector3(3.5f + idx * 2.5f, 0f, -6.5f);
                case FormationSlotRole.Solo1: return new Vector3(-11f - idx * 3f, 0f, 4f);
                case FormationSlotRole.Solo2: return new Vector3(11f + idx * 3f, 0f, 4f);
                case FormationSlotRole.Volant1: return new Vector3(-8f - idx * 3.5f, 14f, 1.5f);
                case FormationSlotRole.Volant2: return new Vector3(8f + idx * 3.5f, 14f, 1.5f);
                default: return new Vector3(cx, 0f, -3f);
            }
        }

        private void UpdateGroupStatesAndLeaders()
        {
            foreach (var kvp in _groups)
            {
                BroodGroup g = kvp.Value; if (g.members.Count == 0) continue;
                if (g.currentWaypoint != null && Vector3.Distance(g.GetCenter(), g.currentWaypoint.transform.position) < 12f)
                { g.hasPassedFirstWaypoint = true; g.currentWaypoint = g.currentWaypoint.PickNextWaypoint(); }
                if (g.stance == GroupCombatStance.DefensiveHold && !g.frontlineBrokenCharge && g.initialShieldLineCount > 0)
                {
                    int alive = 0;
                    for (int i = 0; i < g.members.Count; i++) if (g.members[i] != null && g.members[i].assignedSlotRole == FormationSlotRole.LigneDef) alive++;
                    if (alive <= Mathf.FloorToInt(g.initialShieldLineCount * 0.5f)) g.frontlineBrokenCharge = true;
                }
            }
        }

        private void TickAllCreatures(float dt)
        {
            for (int i = 0; i < _allCreatures.Count; i++)
            {
                SwarmCreatureAgent c = _allCreatures[i]; if (c == null) continue;
                bool inGroup = (c.groupId != -1 && _groups.TryGetValue(c.groupId, out BroodGroup g) && g.leader != null);
                SwarmTargetTag target = FindBestTarget(c, (inGroup && _groups[c.groupId].isVengeanceFrenzy) ? 9999f : aggroRadius);
                if (inGroup)
                {
                    BroodGroup grp = _groups[c.groupId]; if (target != null) grp.isEngagedInCombat = true;
                    Vector3 goal = grp.currentWaypoint != null ? grp.currentWaypoint.transform.position : (primaryObjective != null ? primaryObjective.position : grp.leader.transform.position);
                    float mult = (grp.isVengeanceFrenzy ? 1.5f : (grp.hasAlphaFemale ? 1.15f : 1f)) * (c == grp.leader ? 0.90f : 1f);
                    Vector3 fwd = (target != null ? target.transform.position : goal) - grp.leader.transform.position; fwd.y = 0f;
                    if (fwd.sqrMagnitude < 0.01f) fwd = grp.leader.transform.forward;
                    Vector3 slotPos = (c == grp.leader) ? goal : grp.leader.transform.position + (Quaternion.LookRotation(fwd.normalized) * c.formationOffset);
					c.TickAgent(slotPos, target, grp.stance, grp.isEngagedInCombat, grp.frontlineBrokenCharge, mult, dt);
}
else c.TickAgent(target != null ? target.transform.position : (primaryObjective != null ? primaryObjective.position : c.transform.position), target, GroupCombatStance.AggressiveAssault, target != null, false, 1f, dt);
}
}
private SwarmTargetTag FindBestTarget(SwarmCreatureAgent c, float radius)
{
SwarmTargetTag best = null; float bestScore = float.MinValue; float r2 = radius * radius;
for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
{
var cand = SwarmTargetTag.AllTargets[i]; if (cand == null || !cand.gameObject.activeInHierarchy) continue;
float d2 = (cand.transform.position - c.transform.position).sqrMagnitude; if (d2 > r2) continue;
float score = (cand.threatWeight * GetPrefMult(c.targetPreference, cand.category) * 100f) - Mathf.Sqrt(d2);
if (score > bestScore) { bestScore = score; best = cand; }
}
return best;
}
private float GetPrefMult(TargetPreference pref, TargetCategory cat)
{
if (pref == TargetPreference.MedicsAndWounded && (cat == TargetCategory.Medic || cat == TargetCategory.WoundedSoldier)) return 4f;
if (pref == TargetPreference.FallenCorpses && cat == TargetCategory.FallenCorpse) return 5f;
if (pref == TargetPreference.StructuresAndArmor && (cat == TargetCategory.DestructibleCover || cat == TargetCategory.ArmoredVehicle)) return 3.5f;
if (pref == TargetPreference.AircraftAndTurrets && cat == TargetCategory.AircraftOrTurret) return 4f;
return 1f;
}
}
}