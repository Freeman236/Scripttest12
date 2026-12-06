using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class HiveWaveSpawnerLoop : MonoBehaviour
    {
        public BattleSimulationBridge bridge;
        public Vector3 hiveExitPos = new Vector3(326f, 0f, 326f);
        public float daySpawnInterval = 45f;
        public float nightSpawnInterval = 22f;
        private float _timer = 4f;

        private void Start() { if (bridge == null) bridge = GetComponent<BattleSimulationBridge>(); }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = (bridge != null && bridge.isNight) ? nightSpawnInterval : daySpawnInterval;
            SpawnBalancedPack30();
        }

        private void SpawnBalancedPack30()
        {
            SpawnBug(hiveExitPos + new Vector3(4f, 0.7f, 0f), new Vector3(1.8f, 1.4f, 2.6f), Color.magenta, CreatureSpecies.Skitterer, HierarchyRank.AlphaFemale, TacticalDoctrine.PackSwarm, 180f);
            for (int i = 0; i < 4; i++)
                SpawnBug(hiveExitPos + new Vector3(-4f, 1.1f, -4.5f + i * 3f), new Vector3(2.5f, 2f, 2.2f), new Color(0.45f, 0.1f, 0.5f), CreatureSpecies.ShieldBearer, HierarchyRank.Drone, TacticalDoctrine.FrontlineBulwark, 280f);
            for (int i = 0; i < 19; i++)
                SpawnBug(hiveExitPos + new Vector3(Random.Range(0f, 7f), 0.5f, Random.Range(-7f, 7f)), new Vector3(1.3f, 0.9f, 1.8f), new Color(0.85f, 0.15f, 0.2f), CreatureSpecies.Skitterer, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, 85f);
            for (int i = 0; i < 6; i++)
                SpawnBug(hiveExitPos + new Vector3(8f, 0.8f, -6f + i * 2.4f), new Vector3(1.4f, 1.5f, 1.6f), Color.green, CreatureSpecies.Spitter, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, 95f);
        }

        private void SpawnBug(Vector3 pos, Vector3 scale, Color col, CreatureSpecies sp, HierarchyRank rk, TacticalDoctrine doc, float maxHp)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.SetActive(false);
            go.transform.position = pos; go.transform.localScale = scale; go.GetComponent<Renderer>().material.color = col;
            go.AddComponent<DamageableHealth>().maxHealth = maxHp;
            SwarmCreatureAgent ag = go.AddComponent<SwarmCreatureAgent>(); ag.species = sp; ag.doctrine = doc; ag.ApplyRankConfiguration(rk);
            go.SetActive(true);
        }
    }
}