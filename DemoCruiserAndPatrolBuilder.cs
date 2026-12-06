using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class DemoCruiserAndPatrolBuilder : MonoBehaviour
    {
        [Header("Position du Croiseur en U au-dessus du Champ de Bataille")]
        public Vector3 cruiserOrigin = new Vector3(-42f, 36f, 0f);
        public Vector3 baseCenter = new Vector3(-25f, 1f, 0f);
        public float patrolSpeed = 4.2f;

        private class PatrolSquadBot
        {
            public GameObject go;
            public DamageableHealth hp;
            public Vector3[] route;
            public int wpIndex;
            public float fireCooldown;
        }

        private readonly List<PatrolSquadBot> _patrolBots = new List<PatrolSquadBot>();
        private BattleSimulationBridge _bridge;

        private void Start()
        {
            _bridge = GetComponent<BattleSimulationBridge>();
            BuildCruiserUAndFleet();
            SpawnTwoCounterRotatingPatrols();
        }

        private void BuildCruiserUAndFleet()
        {
            GameObject root = new GameObject("Cruiser_U_Hangar_Preview");
            root.transform.position = cruiserOrigin;

            // Bas du U (Salle d'embarquement + Pont Amiral en surplomb)
            CreateBlock(root.transform, "HangarBase_Deck", new Vector3(0f, 0f, 0f), new Vector3(12f, 1f, 34f), new Color(0.22f, 0.25f, 0.30f));
            CreateBlock(root.transform, "AdmiralBridge_Overlook", new Vector3(-4f, 6f, 0f), new Vector3(4f, 3f, 14f), new Color(0.15f, 0.45f, 0.75f));

            // 2 Ailes du U + 6 Docks + Flotte (SEALs, Transports, Chasseurs, Bombardier)
            for (int side = -1; side <= 1; side += 2)
            {
                float zWing = side * 15f;
                CreateBlock(root.transform, side < 0 ? "Wing_Left" : "Wing_Right", new Vector3(14f, 0f, zWing), new Vector3(28f, 1f, 4f), new Color(0.25f, 0.28f, 0.34f));
                for (int d = 0; d < 3; d++)
                {
                    Vector3 dockPos = new Vector3(6f + d * 8f, 1.2f, zWing - side * 2.5f);
                    Color shipCol = d == 0 ? Color.black : (d == 1 ? Color.gray : new Color(0.2f, 0.4f, 0.2f));
                    CreateBlock(root.transform, $"DockShip_{side}_{d}", dockPos, new Vector3(4.5f, 1.4f, 2.8f), shipCol);
                }
            }
        }

        private void SpawnTwoCounterRotatingPatrols()
        {
            Vector3 cNW = baseCenter + new Vector3(-11f, 0f, 14f);
            Vector3 cNE = baseCenter + new Vector3(11f, 0f, 14f);
            Vector3 cSE = baseCenter + new Vector3(11f, 0f, -14f);
            Vector3 cSW = baseCenter + new Vector3(-11f, 0f, -14f);

            // Patrouille Porte Nord (sens horaire) vs Patrouille Porte Sud (sens inverse)
            Vector3[] clockwise = new Vector3[] { cNW, cNE, cSE, cSW };
            Vector3[] counterClockwise = new Vector3[] { cSE, cNE, cNW, cSW };

            for (int i = 0; i < 4; i++)
                SpawnPatrolUnit(cNW + Vector3.right * (i * 1.1f), clockwise, i);
            for (int i = 0; i < 4; i++)
                SpawnPatrolUnit(cSE - Vector3.right * (i * 1.1f), counterClockwise, i);
        }

        private void SpawnPatrolUnit(Vector3 startPos, Vector3[] route, int offsetIdx)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.transform.position = startPos;
            go.GetComponent<Renderer>().material.color = new Color(0.1f, 0.85f, 0.55f);
            DamageableHealth hp = go.AddComponent<DamageableHealth>();
            hp.maxHealth = 100f;
            var tag = go.AddComponent<SwarmTargetTag>();
            tag.category = TargetCategory.StandardSoldier;
            _patrolBots.Add(new PatrolSquadBot { go = go, hp = hp, route = route, wpIndex = offsetIdx % 4 });
        }

        private void Update()
        {
            for (int i = _patrolBots.Count - 1; i >= 0; i--)
            {
                PatrolSquadBot b = _patrolBots[i];
                if (b.go == null || b.hp.IsDead) { if (b.go != null) Destroy(b.go); _patrolBots.RemoveAt(i); continue; }

                Vector3 targetWp = b.route[b.wpIndex];
                b.go.transform.position = Vector3.MoveTowards(b.go.transform.position, targetWp, patrolSpeed * Time.deltaTime);
                if ((b.go.transform.position - targetWp).sqrMagnitude < 0.5f)
                    b.wpIndex = (b.wpIndex + 1) % b.route.Length;
            }
        }

        private void CreateBlock(Transform parent, string n, Vector3 localPos, Vector3 scale, Color col)
        {
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = n; b.transform.SetParent(parent, false);
            b.transform.localPosition = localPos; b.transform.localScale = scale;
            b.GetComponent<Renderer>().material.color = col;
        }
    }
}