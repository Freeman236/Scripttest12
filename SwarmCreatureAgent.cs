using System;
using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Player;

namespace SamsaraShift.Gameplay.Swarm
{
    public enum SwarmAiPosture { AssaultRush, WaypointPatrol, HoldPositionGuard }

    [Serializable]
    public class CreatureAttackProfile
    {
        public string attackName = "Griffe";
        public bool enabled = true;
        public bool isRanged = false;
        public float damage = 15f;
        public float range = 2.2f;
        public float cooldown = 1.2f;
        public float areaOfEffectRadius = 0f;
        [HideInInspector] public float nextReadyTime;
    }

    public class SwarmCreatureAgent : MonoBehaviour
    {
        [Header("Identité, Rôle de Formation & Hiérarchie")]
        public CreatureSpecies species = CreatureSpecies.Skitterer;
        public HierarchyRank rank = HierarchyRank.Drone;
        public TacticalDoctrine doctrine = TacticalDoctrine.PackSwarm;
        public TargetPreference targetPreference = TargetPreference.ClosestThreat;
        public FormationSlotRole assignedSlotRole = FormationSlotRole.Ligne1;
        public bool isSoloRouteUnit = false;

        [Header("Groupe & Slot Précalculé")]
        public int groupId = -1;
        public Vector3 formationOffset = Vector3.zero;
        public bool hasFrontalArmor = false;
        public float flyingAltitude = 14f;

        [Header("Posture Tactique, Waypoints & Garde")]
        public SwarmAiPosture aiPosture = SwarmAiPosture.AssaultRush;
        public Transform[] patrolWaypoints;
        public float guardAggroRadius = 22f;
        public float maxChaseDistanceFromPost = 35f;

        [Header("Déplacement & 2 Attaques Max")]
        public float moveSpeed = 5.5f;
        public CreatureAttackProfile primaryAttack = new CreatureAttackProfile
        {
            attackName = "Attaque Principale", enabled = true, isRanged = false, damage = 14f, range = 2.2f, cooldown = 1.2f
        };
        public CreatureAttackProfile secondaryAttack = new CreatureAttackProfile
        {
            attackName = "Attaque Secondaire", enabled = false, isRanged = true, damage = 22f, range = 28f, cooldown = 3.2f, areaOfEffectRadius = 2.5f
        };

        [Header("Capacité Spéciale Modulaire")]
        public CreatureSpecialAbility specialAbility = CreatureSpecialAbility.None;
        public float abilityCooldown = 12f;
        public float grabRange = 3.2f;
        public float kiteRetreatDistance = 18f;

        public static readonly List<SwarmCreatureAgent> ActiveCreatures = new List<SwarmCreatureAgent>();

        private SwarmTargetTag _currentTarget;
        private Vector3 _guardAnchorPos;
        private int _currentWaypointIndex;
        private float _nextAbilityTime;
        private bool _isCarryingPrisoner;

        private void OnEnable()
        {
            if (!ActiveCreatures.Contains(this)) ActiveCreatures.Add(this);
            if (SwarmManager.Instance != null) SwarmManager.Instance.RegisterCreature(this);
        }

        private void OnDisable()
        {
            ActiveCreatures.Remove(this);
            if (SwarmManager.Instance != null) SwarmManager.Instance.UnregisterCreature(this);
        }

        private void Start()
        {
            _guardAnchorPos = transform.position;
            ApplySpeciesDefaults();
            if (SwarmManager.Instance != null) SwarmManager.Instance.RegisterCreature(this);
        }
		private void ApplySpeciesDefaults()
        {
            if (species == CreatureSpecies.ShieldBearer)
            { assignedSlotRole = FormationSlotRole.LigneDef; hasFrontalArmor = true; specialAbility = CreatureSpecialAbility.FrontalBulwarkShield; }
            else if (species == CreatureSpecies.Spitter || species == CreatureSpecies.HeavyArtillery)
            {
                assignedSlotRole = FormationSlotRole.Tireur1;
                primaryAttack.isRanged = true;
                primaryAttack.range = (species == CreatureSpecies.HeavyArtillery) ? 65f : 38f;
                primaryAttack.damage = (species == CreatureSpecies.HeavyArtillery) ? 45f : 18f;
                if (specialAbility == CreatureSpecialAbility.None) specialAbility = CreatureSpecialAbility.AcidAreaBarrage;
            }
            else if (species == CreatureSpecies.FlameAnt)
            { assignedSlotRole = FormationSlotRole.Ligne2; primaryAttack.range = 6.5f; primaryAttack.damage = 22f; primaryAttack.areaOfEffectRadius = 2.2f; specialAbility = CreatureSpecialAbility.FlamethrowerBurst; }
            else if (species == CreatureSpecies.Shrieker) assignedSlotRole = FormationSlotRole.Volant1;
            else if (species == CreatureSpecies.Stalker)
            { assignedSlotRole = FormationSlotRole.Solo1; if (specialAbility == CreatureSpecialAbility.None) specialAbility = CreatureSpecialAbility.LeapAndGrabToCave; }
        }

        public void ApplyRankConfiguration(HierarchyRank assignedRank)
        {
            rank = assignedRank;
            if (rank == HierarchyRank.AlphaFemale) { assignedSlotRole = FormationSlotRole.Chef; moveSpeed *= 1.12f; primaryAttack.damage *= 1.5f; }
            else if (rank == HierarchyRank.BroodQueen || rank == HierarchyRank.RoyalGuard) { hasFrontalArmor = true; primaryAttack.damage *= 2.0f; }
        }

        public void TickAgent(Vector3 formationWorldPos, SwarmTargetTag target, GroupCombatStance stance, bool groupEngaged, bool frontlineBroken, float speedMult, float dt)
        {
            _currentTarget = target;
            if (_isCarryingPrisoner) { MoveTowardsPoint(_guardAnchorPos, speedMult * 1.25f, dt, IsFlying()); return; }

            if (aiPosture == SwarmAiPosture.HoldPositionGuard)
            {
                bool inPost = (_currentTarget != null && Vector3.Distance(_currentTarget.transform.position, _guardAnchorPos) <= maxChaseDistanceFromPost);
                if (!inPost) { if (Vector3.Distance(transform.position, _guardAnchorPos) > 1.5f) MoveTowardsPoint(_guardAnchorPos, speedMult * 0.7f, dt, IsFlying()); return; }
            }

            if (groupId == -1 && aiPosture == SwarmAiPosture.WaypointPatrol && patrolWaypoints != null && patrolWaypoints.Length != 0)
            {
                bool close = (_currentTarget != null && Vector3.Distance(_currentTarget.transform.position, transform.position) <= guardAggroRadius);
                if (!close)
                {
                    Transform wp = patrolWaypoints[_currentWaypointIndex];
                    if (wp != null) { MoveTowardsPoint(wp.position, speedMult * 0.7f, dt, IsFlying()); if (Vector3.Distance(transform.position, wp.position) <= 2f) _currentWaypointIndex = (_currentWaypointIndex + 1) % patrolWaypoints.Length; }
                    return;
                }
            }

            if (stance == GroupCombatStance.AmbushWait && !groupEngaged && (_currentTarget == null || Vector3.Distance(transform.position, _currentTarget.transform.position) > 22f)) return;

            Vector3 movePos = formationWorldPos;
            bool canAttack = groupEngaged || (groupId == -1 && _currentTarget != null);
            if (canAttack && _currentTarget != null)
            {
                Vector3 ePos = _currentTarget.transform.position;
                float dist = Vector3.Distance(transform.position, ePos);
                if (stance == GroupCombatStance.SkirmisherMongol)
                {
                    if (dist < kiteRetreatDistance) movePos = transform.position + (transform.position - ePos).normalized * 10f;
                    else movePos = (dist > Mathf.Max(primaryAttack.range * 0.85f, kiteRetreatDistance + 4f)) ? ePos : transform.position;
                }
                else if (stance == GroupCombatStance.DefensiveHold && !frontlineBroken) movePos = formationWorldPos;
                else if (IsFlying()) movePos = ePos + Vector3.up * (dist > 10f ? flyingAltitude : 1.5f);
                else if (IsRanged()) movePos = (dist > Mathf.Max(primaryAttack.range * 0.85f, 12f)) ? ePos : transform.position;
                else movePos = ePos;
            }

            if (Vector3.Distance(transform.position, movePos) > (canAttack && _currentTarget != null ? Mathf.Max(1.4f, primaryAttack.range * 0.75f) : 0.6f))
                MoveTowardsPoint(movePos, speedMult, dt, IsFlying());

            if (canAttack && _currentTarget != null)
            {
                TryUseAbility(_currentTarget);
                TryAttack(primaryAttack, _currentTarget);
                TryAttack(secondaryAttack, _currentTarget);
            }
        }

        private bool IsFlying() => species == CreatureSpecies.Shrieker || assignedSlotRole == FormationSlotRole.Volant1 || assignedSlotRole == FormationSlotRole.Volant2;
        private bool IsRanged() => assignedSlotRole == FormationSlotRole.Tireur1 || assignedSlotRole == FormationSlotRole.Tireur2 || primaryAttack.isRanged;

        private void TryAttack(CreatureAttackProfile atk, SwarmTargetTag target)
        {
            if (atk == null || !atk.enabled || target == null || Time.time < atk.nextReadyTime) return;
            if (Vector3.Distance(transform.position, target.transform.position) > atk.range + 0.6f) return;
            atk.nextReadyTime = Time.time + atk.cooldown;
			if (atk.range > 4f && target != null)
                SpawnBugAcidTracer(transform.position + Vector3.up * 1.4f, target.transform.position + Vector3.up * 1.0f);
            if (atk.areaOfEffectRadius > 0.1f)
            {
                float r2 = atk.areaOfEffectRadius * atk.areaOfEffectRadius;
                for (int i = 0; i < SwarmTargetTag.AllTargets.Count; i++)
                {
                    var t = SwarmTargetTag.AllTargets[i];
                    if (t != null && t.gameObject.activeInHierarchy && (t.transform.position - target.transform.position).sqrMagnitude <= r2)
                        t.GetComponentInParent<DamageableHealth>()?.TakeDamage(atk.damage);
                }
            }
            else target.GetComponentInParent<DamageableHealth>()?.TakeDamage(atk.damage);
        }
		
		private void SpawnBugAcidTracer(Vector3 startPos, Vector3 endPos)
        {
            GameObject lineObj = new GameObject("BugAcidTracer");
            LineRenderer lr = lineObj.AddComponent(typeof(LineRenderer)) as LineRenderer;
            if (lr != null)
            {
                lr.positionCount = 2;
                lr.SetPosition(0, startPos);
                lr.SetPosition(1, endPos);
                lr.startWidth = 0.25f;
                lr.endWidth = 0.12f;
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startColor = new Color(0.25f, 1f, 0.15f, 0.95f);
                lr.endColor = new Color(0.75f, 0.15f, 1f, 0.95f);
            }
            Destroy(lineObj, 0.22f);
        }

        private void TryUseAbility(SwarmTargetTag target)
        {
            if (specialAbility != CreatureSpecialAbility.LeapAndGrabToCave || Time.time < _nextAbilityTime) return;
            if (Vector3.Distance(transform.position, target.transform.position) <= grabRange && target.category == TargetCategory.StandardSoldier)
            {
                var rescue = target.GetComponentInParent<SquadRescueInteraction>();
                if (rescue != null && !rescue.isCapturedByMantis)
                {
                    _nextAbilityTime = Time.time + abilityCooldown; _isCarryingPrisoner = true;
                    rescue.TriggerMantisAbduction(transform, true, 0);
                    if (rescue.targetAbductionCave != null) _guardAnchorPos = rescue.targetAbductionCave.transform.position;
                }
            }
        }

        private void MoveTowardsPoint(Vector3 dest, float mult, float dt, bool vertical)
        {
            if (!vertical) dest.y = transform.position.y;
            Vector3 d = dest - transform.position;
            if (d.sqrMagnitude > 0.04f)
            {
                transform.position += d.normalized * (moveSpeed * mult * dt);
                Vector3 flat = new Vector3(d.x, 0f, d.z);
                if (flat.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 10f * dt);
            }
        }

        public float FilterIncomingDamage(float raw, Vector3 dir) =>
            ((hasFrontalArmor || specialAbility == CreatureSpecialAbility.FrontalBulwarkShield) && Vector3.Dot(transform.forward, -dir.normalized) > 0.45f)
            ? raw * (1f - GameConstants.K_FRONTAL_SHIELD_DAMAGE_REDUCTION) : raw;
    }
}