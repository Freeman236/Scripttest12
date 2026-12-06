using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class BattleDemoArena : MonoBehaviour
    {
        public BattleSimulationBridge bridge;
        public SwarmManager swarmManager;
        public float waveInterval = 14f;
        private float _waveTimer = 1.5f;

        private class HumanDemoUnit
        {
            public GameObject go;
            public DamageableHealth hp;
            public float range, damage, fireRate, cooldown;
            public Color tracerColor;
        }

        private readonly List<HumanDemoUnit> _humans = new List<HumanDemoUnit>();

        private void Start()
        {
            if (bridge == null) bridge = GetComponent<BattleSimulationBridge>();
            if (swarmManager == null) swarmManager = FindAnyObjectByType<SwarmManager>();
            SpawnHumanOutpost();
        }

        private void SpawnHumanOutpost()
        {
            for (int i = 0; i < 12; i++)
            {
                bool isMedic = (i == 3 || i == 9);
                SpawnHuman(new Vector3(-25f + (i % 6) * 2.2f, 1f, -10f + (i / 6) * 4f), 100f, 35f, 16f, 0.4f,
                    isMedic ? TargetCategory.Medic : TargetCategory.StandardSoldier,
                    isMedic ? Color.white : new Color(0.2f, 0.6f, 1f), Color.yellow, Vector3.one);
            }
            SpawnHuman(new Vector3(-29f, 1.2f, 0f), 700f, 55f, 110f, 2.0f, TargetCategory.ArmoredVehicle, Color.cyan, Color.cyan, new Vector3(2.8f, 1.6f, 4f));
            for (int m = 0; m < 2; m++)
                SpawnHuman(new Vector3(-22f, 1.8f, -6f + m * 12f), 400f, 45f, 45f, 0.85f, TargetCategory.ArmoredVehicle, new Color(1f, 0.75f, 0.1f), new Color(1f, 0.6f, 0f), new Vector3(1.8f, 3.2f, 1.8f));
        }

        private void SpawnHuman(Vector3 pos, float maxHp, float range, float dmg, float rate, TargetCategory cat, Color bodyCol, Color shotCol, Vector3 scale)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.SetActive(false);
            go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = bodyCol;
            DamageableHealth hp = go.AddComponent<DamageableHealth>();
            hp.maxHealth = maxHp;
            SwarmTargetTag tag = go.AddComponent<SwarmTargetTag>();
            tag.category = cat; tag.threatWeight = (cat == TargetCategory.Medic) ? 2.5f : 1.2f;
            go.SetActive(true);
            _humans.Add(new HumanDemoUnit { go = go, hp = hp, range = range, damage = dmg, fireRate = rate, tracerColor = shotCol });
        }

        private void SpawnSwarmPack()
        {
            Vector3 origin = new Vector3(45f, 1f, Random.Range(-16f, 16f));
            SpawnBug(origin + Vector3.left * 2f, CreatureSpecies.ShieldBearer, HierarchyRank.Drone, TacticalDoctrine.FrontlineBulwark, TargetPreference.ClosestThreat, 240f, new Vector3(1.8f, 1.4f, 1.8f), new Color(0.45f, 0.1f, 0.5f));
            SpawnBug(origin, CreatureSpecies.Skitterer, HierarchyRank.AlphaFemale, TacticalDoctrine.PackSwarm, TargetPreference.ClosestThreat, 140f, new Vector3(1.4f, 1.1f, 1.8f), new Color(1f, 0.2f, 0.6f));
            for (int i = 0; i < 6; i++)
                SpawnBug(origin + new Vector3(Random.Range(1f, 4f), 0f, Random.Range(-4f, 4f)), CreatureSpecies.Skitterer, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, TargetPreference.ClosestThreat, 80f, Vector3.one, new Color(0.85f, 0.15f, 0.2f));
        }

        private void SpawnBug(Vector3 pos, CreatureSpecies sp, HierarchyRank rk, TacticalDoctrine doc, TargetPreference pref, float maxHp, Vector3 scale, Color col)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.SetActive(false);
            go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = col;
            DamageableHealth hp = go.AddComponent<DamageableHealth>();
            hp.maxHealth = maxHp;
            SwarmCreatureAgent agent = go.AddComponent<SwarmCreatureAgent>();
            agent.species = sp; agent.doctrine = doc; agent.targetPreference = pref;
            agent.ApplyRankConfiguration(rk);
            go.SetActive(true);
        }

        private void Update()
        {
            _waveTimer -= Time.deltaTime;
            if (_waveTimer <= 0f) { SpawnSwarmPack(); _waveTimer = waveInterval; }

            for (int i = _humans.Count - 1; i >= 0; i--)
            {
                HumanDemoUnit h = _humans[i];
                if (h.go == null || h.hp.IsDead) { if (h.go != null) Destroy(h.go); _humans.RemoveAt(i); continue; }
                h.cooldown -= Time.deltaTime;
                if (h.cooldown > 0f) continue;

                SwarmCreatureAgent target = FindClosestBug(h.go.transform.position, h.range);
                if (target != null)
                {
                    h.cooldown = h.fireRate;
                    DamageableHealth bugHp = target.GetComponent<DamageableHealth>();
                    if (bugHp != null) bugHp.TakeDamage(h.damage);
                    if (bridge != null) bridge.SpawnVisualTracer(h.go.transform.position + Vector3.up * 0.5f, target.transform.position + Vector3.up * 0.5f, h.tracerColor, 0.08f);
                }
            }
        }

        private SwarmCreatureAgent FindClosestBug(Vector3 pos, float maxRange)
        {
            SwarmCreatureAgent best = null; float bestSqr = maxRange * maxRange;
            for (int i = 0; i < SwarmCreatureAgent.ActiveCreatures.Count; i++)
            {
                var c = SwarmCreatureAgent.ActiveCreatures[i];
                if (c == null) continue;
                float dSqr = (c.transform.position - pos).sqrMagnitude;
                if (dSqr < bestSqr) { bestSqr = dSqr; best = c; }
            }
            return best;
        }
    }
}