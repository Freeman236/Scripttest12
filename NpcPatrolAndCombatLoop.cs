using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class NpcPatrolAndCombatLoop : MonoBehaviour
    {
        public BattleSimulationBridge bridge;
        public float soldierMoveSpeed = 6.5f;

        private class HumanCombatant
        {
            public Transform tr;
            public DamageableHealth hp;
            public List<Vector3> patrolLoop;
            public int wpIndex;
            public float range, damage, fireRate, cooldown;
            public Color tracerColor;
        }

        private readonly List<HumanCombatant> _forces = new List<HumanCombatant>();

        private void Start()
        {
            if (bridge == null) bridge = GetComponent<BattleSimulationBridge>();
            RegisterGeneratedForces();
        }

        private void RegisterGeneratedForces()
        {
            Transform root = transform.Find("WarMap_4km_Persistent");
            if (root == null) return;

            Vector3 basePos = new Vector3(-360f, 0.9f, -360f);
            List<Vector3> cwLoop = new List<Vector3> { basePos + new Vector3(32f, 0f, 0f), basePos + new Vector3(32f, 0f, 32f), basePos + new Vector3(-32f, 0f, 32f), basePos + new Vector3(-32f, 0f, -32f), basePos + new Vector3(32f, 0f, -32f) };
            List<Vector3> ccwLoop = new List<Vector3> { basePos + new Vector3(32f, 0f, 0f), basePos + new Vector3(32f, 0f, -32f), basePos + new Vector3(-32f, 0f, -32f), basePos + new Vector3(-32f, 0f, 32f), basePos + new Vector3(32f, 0f, 32f) };

            foreach (Transform child in root)
            {
                DamageableHealth hp = child.GetComponent<DamageableHealth>();
                if (hp == null || child.GetComponent<SwarmCreatureAgent>() != null || child.GetComponent<BroodNest>() != null || child.name == "Main_Alien_Hive") continue;

                bool isTank = child.name.StartsWith("Char_");
                bool isMecha = child.name.StartsWith("Mecha_");
                List<Vector3> route = child.name.Contains("Patrouille_Horaire") ? cwLoop : (child.name.Contains("Patrouille_AntiHoraire") ? ccwLoop : null);

                _forces.Add(new HumanCombatant
                {
                    tr = child, hp = hp, patrolLoop = route,
                    range = isTank ? 110f : (isMecha ? 75f : 45f),
                    damage = isTank ? 140f : (isMecha ? 55f : 18f),
                    fireRate = isTank ? 1.8f : (isMecha ? 0.7f : 0.4f),
                    tracerColor = isTank ? Color.cyan : (isMecha ? new Color(1f, 0.65f, 0f) : Color.yellow)
                });
            }
        }

        private void Update()
        {
            bool isNight = bridge != null && bridge.isNight;

            for (int i = _forces.Count - 1; i >= 0; i--)
            {
                HumanCombatant unit = _forces[i];
                if (unit.tr == null || unit.hp.IsDead) { if (unit.tr != null) Destroy(unit.tr.gameObject); _forces.RemoveAt(i); continue; }

                // Déplacement patrouille (Jour = boucle complète, Nuit = repli au Point 1 devant la porte)
                if (unit.patrolLoop != null && unit.patrolLoop.Count > 0)
                {
                    Vector3 dest = isNight ? unit.patrolLoop[0] : unit.patrolLoop[unit.wpIndex];
                    unit.tr.position = Vector3.MoveTowards(unit.tr.position, dest, soldierMoveSpeed * Time.deltaTime);
                    if (!isNight && Vector3.Distance(unit.tr.position, dest) < 2f)
                        unit.wpIndex = (unit.wpIndex + 1) % unit.patrolLoop.Count;
                }

                // Tir automatique avec traçantes
                unit.cooldown -= Time.deltaTime;
                if (unit.cooldown > 0f) continue;
                SwarmCreatureAgent enemy = FindNearestBug(unit.tr.position, unit.range);
                if (enemy != null)
                {
                    unit.cooldown = unit.fireRate;
                    DamageableHealth eHp = enemy.GetComponent<DamageableHealth>();
                    if (eHp != null) eHp.TakeDamage(unit.damage);
                    if (bridge != null) bridge.SpawnVisualTracer(unit.tr.position + Vector3.up * 0.8f, enemy.transform.position + Vector3.up * 0.8f, unit.tracerColor, 0.12f);
                }
            }
        }

        private SwarmCreatureAgent FindNearestBug(Vector3 pos, float maxDist)
        {
            SwarmCreatureAgent best = null; float bestSqr = maxDist * maxDist;
            for (int i = 0; i < SwarmCreatureAgent.ActiveCreatures.Count; i++)
            {
                var c = SwarmCreatureAgent.ActiveCreatures[i];
                if (c != null && (c.transform.position - pos).sqrMagnitude < bestSqr) { bestSqr = (c.transform.position - pos).sqrMagnitude; best = c; }
            }
            return best;
        }
    }
}