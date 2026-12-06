using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;


namespace SamsaraShift.Demo
{
    public class FullWarMapTroopsAndRoutesBuilder : MonoBehaviour
    {
        public FullWarMapStructuresBuilder structures;
        public BattleSimulationBridge simBridge;

        [ContextMenu("Générer & Conserver la Map 1km Complète")]
        public void BuildAndKeepFullWarMap()
        {
            if (structures == null) structures = GetComponent<FullWarMapStructuresBuilder>();
            if (simBridge == null) simBridge = GetComponent<BattleSimulationBridge>();
            if (simBridge != null) simBridge.dayNightCycleDuration = 600f; // 10 min = 1 journée

            Transform old = transform.Find("WarMap_4km_Persistent");
            if (old != null) DestroyImmediate(old.gameObject);
            GameObject root = new GameObject("WarMap_4km_Persistent");
            root.transform.SetParent(transform, false);

            structures.BuildStructures(root.transform);
            SpawnAllHumanForces(root.transform);
            SpawnHiveGarrisonAndSwarm30(root.transform);
            BuildAllRoutesAndPerches(root.transform);
        }

        private void SpawnAllHumanForces(Transform root)
        {
            SpawnHumanSquad(root, "Base_Garde_Nord", structures.mainBasePos + new Vector3(22f, 0f, 22f));
            SpawnHumanSquad(root, "Base_Garde_Est", structures.mainBasePos + new Vector3(22f, 0f, -22f));
            SpawnHumanSquad(root, "Base_Patrouille_Horaire", structures.mainBasePos + new Vector3(32f, 0f, 4f));
            SpawnHumanSquad(root, "Base_Patrouille_AntiHoraire", structures.mainBasePos + new Vector3(32f, 0f, -4f));

            Vector3[] outposts = { structures.outpostNorthPos, structures.outpostSouthPos };
            for (int o = 0; o < outposts.Length; o++)
                for (int s = 0; s < 4; s++)
                    SpawnHumanSquad(root, $"AP{o + 1}_Escouade_{s + 1}", outposts[o] + new Vector3(18f, 0f, -9f + s * 6f));

            SpawnUnit(root, "Char_Lourd_1", PrimitiveType.Cube, structures.outpostNorthPos + new Vector3(22f, 1.3f, 0f), new Vector3(4.2f, 2.6f, 7.5f), Color.cyan, 900f, TargetCategory.ArmoredVehicle);
            SpawnUnit(root, "Char_Lourd_2", PrimitiveType.Cube, structures.outpostSouthPos + new Vector3(22f, 1.3f, 0f), new Vector3(4.2f, 2.6f, 7.5f), Color.cyan, 900f, TargetCategory.ArmoredVehicle);
            for (int m = 0; m < 4; m++)
            {
                Vector3 ap = (m < 2) ? structures.outpostNorthPos : structures.outpostSouthPos;
                SpawnUnit(root, $"Mecha_{m + 1}", PrimitiveType.Cube, ap + new Vector3(16f, 2.7f, (m % 2 == 0 ? -7f : 7f)), new Vector3(2.6f, 5.5f, 2.6f), new Color(1f, 0.78f, 0.1f), 500f, TargetCategory.ArmoredVehicle);
            }
        }

        private void SpawnHumanSquad(Transform root, string squadName, Vector3 origin)
        {
            for (int i = 0; i < 6; i++)
            {
                bool isMedic = (i == 3);
                Color col = isMedic ? Color.white : (i == 0 ? new Color(0.4f, 0.8f, 1f) : new Color(0.15f, 0.45f, 0.9f));
                SpawnUnit(root, $"{squadName}_M{i + 1}", PrimitiveType.Capsule, origin + new Vector3((i % 3) * 1.8f, 0.9f, (i / 3) * 1.8f), new Vector3(0.8f, 1.8f, 0.8f), col, 100f, isMedic ? TargetCategory.Medic : TargetCategory.StandardSoldier);
            }
        }

        private void SpawnHiveGarrisonAndSwarm30(Transform root)
        {
            SpawnBugUnit(root, "Brood_Queen", structures.mainHivePos + new Vector3(-8f, 3f, -8f), new Vector3(6f, 5f, 8f), new Color(0.3f, 0f, 0.25f), CreatureSpecies.Behemoth, HierarchyRank.BroodQueen, TacticalDoctrine.SoloAmbushHunter, 4000f);
            for (int g = 0; g < 10; g++)
                SpawnBugUnit(root, $"RoyalGuard_{g + 1}", structures.mainHivePos + new Vector3(-14f - (g % 5) * 3f, 1.6f, -10f - (g / 5) * 4f), new Vector3(2.8f, 2.8f, 3f), new Color(0.55f, 0.05f, 0.2f), CreatureSpecies.ShieldBearer, HierarchyRank.RoyalGuard, TacticalDoctrine.SoloAmbushHunter, 600f);

            Vector3 swarmStart = structures.mainHivePos + new Vector3(-34f, 0f, -34f);
            for (int i = 0; i < 30; i++)
            {
                if (i < 4) SpawnBugUnit(root, $"Swarm30_Shield_{i}", swarmStart + new Vector3(-3f, 1.1f, -4f + i * 2.5f), new Vector3(2.5f, 2f, 2.2f), new Color(0.45f, 0.1f, 0.5f), CreatureSpecies.ShieldBearer, HierarchyRank.Drone, TacticalDoctrine.FrontlineBulwark, 260f);
                else if (i < 6) SpawnBugUnit(root, $"Swarm30_Alpha_{i}", swarmStart + new Vector3(2f, 0.7f, (i == 4 ? -2f : 2f)), new Vector3(1.8f, 1.4f, 2.6f), Color.magenta, CreatureSpecies.Skitterer, HierarchyRank.AlphaFemale, TacticalDoctrine.PackSwarm, 180f);
                else if (i < 24) SpawnBugUnit(root, $"Swarm30_Skitterer_{i}", swarmStart + new Vector3(Random.Range(-2f, 6f), 0.5f, Random.Range(-7f, 7f)), new Vector3(1.3f, 0.9f, 1.8f), new Color(0.85f, 0.15f, 0.2f), CreatureSpecies.Skitterer, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, 85f);
                else SpawnBugUnit(root, $"Swarm30_Spitter_{i}", swarmStart + new Vector3(6f, 0.8f, -6f + (i - 24) * 2f), new Vector3(1.4f, 1.5f, 1.6f), Color.green, CreatureSpecies.Spitter, HierarchyRank.Drone, TacticalDoctrine.PackSwarm, 95f);
            }
        }

        private void BuildAllRoutesAndPerches(Transform root)
        {
            Vector3 hExit = structures.mainHivePos + new Vector3(-32f, 1f, -32f);
            CreateWaypointChain(root, "RouteL_CoinNord", SwarmRouteTactic.MainSwarm, new[] { hExit, new Vector3(-280f, 1f, 440f), structures.outpostNorthPos });
            CreateWaypointChain(root, "RouteL_CoinSud", SwarmRouteTactic.MainSwarm, new[] { hExit, new Vector3(440f, 1f, -280f), structures.outpostSouthPos });
            CreateWaypointChain(root, "RouteL_CentreNord", SwarmRouteTactic.MainSwarm, new[] { hExit, new Vector3(0f, 1f, 0f), structures.outpostNorthPos });
            CreateWaypointChain(root, "RouteL_CentreSud", SwarmRouteTactic.MainSwarm, new[] { hExit, new Vector3(0f, 1f, 0f), structures.outpostSouthPos });

            CreateWaypointChain(root, "RouteSolo_Nord", SwarmRouteTactic.SoloHunter, new[] { hExit, new Vector3(-260f, 1f, 400f), structures.outpostNorthPos });
            CreateWaypointChain(root, "RouteSolo_Sud", SwarmRouteTactic.SoloHunter, new[] { hExit, new Vector3(400f, 1f, -260f), structures.outpostSouthPos });
            CreateWaypointChain(root, "RouteSolo_Centre", SwarmRouteTactic.SoloHunter, new[] { hExit, new Vector3(-20f, 1f, -20f), structures.mainBasePos });

            for (int p = 0; p < 16; p++)
            {
                Vector3 pos = new Vector3(50f + (p % 4) * 105f, 18f, 50f + (p / 4) * 105f);
                CreateWaypointNode(root, $"Perchoir_Volant_{p + 1}", pos, SwarmRouteTactic.FlyingSwarm, MapWaypointType.AmbushPerch, false);
                SpawnBugUnit(root, $"Frelon_Embuscade_{p + 1}", pos, new Vector3(2.4f, 0.8f, 2f), new Color(1f, 0.5f, 0f), CreatureSpecies.Shrieker, HierarchyRank.Drone, TacticalDoctrine.SoloAmbushHunter, 75f);
            }
        }

        private void CreateWaypointChain(Transform root, string routeName, SwarmRouteTactic tactic, Vector3[] pts)
        {
            SwarmMapWaypoint prev = null;
            for (int i = 0; i < pts.Length; i++)
            {
                SwarmMapWaypoint wp = CreateWaypointNode(root, $"{routeName}_WP{i + 1}", pts[i], tactic, i == pts.Length - 1 ? MapWaypointType.FinalObjective : MapWaypointType.Advance, i == 0);
                if (prev != null) prev.nextWaypoints = new[] { wp };
                prev = wp;
            }
        }

        private SwarmMapWaypoint CreateWaypointNode(Transform root, string label, Vector3 pos, SwarmRouteTactic tactic, MapWaypointType type, bool isStart)
        {
            GameObject go = new GameObject(label); go.transform.SetParent(root); go.transform.position = pos;
            SwarmMapWaypoint wp = go.AddComponent<SwarmMapWaypoint>(); wp.tactic = tactic; wp.waypointType = type; wp.isRouteStartPoint = isStart;
            return wp;
        }

        private void SpawnUnit(Transform root, string label, PrimitiveType shape, Vector3 pos, Vector3 scale, Color col, float maxHp, TargetCategory cat)
        {
            GameObject go = GameObject.CreatePrimitive(shape); go.SetActive(false); go.name = label; go.transform.SetParent(root);
            go.transform.position = pos; go.transform.localScale = scale; go.GetComponent<Renderer>().material.color = col;
            go.AddComponent<DamageableHealth>().maxHealth = maxHp; go.AddComponent<SwarmTargetTag>().category = cat; go.SetActive(true);
        }

        private void SpawnBugUnit(Transform root, string label, Vector3 pos, Vector3 scale, Color col, CreatureSpecies sp, HierarchyRank rk, TacticalDoctrine doc, float maxHp)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.SetActive(false); go.name = label; go.transform.SetParent(root);
            go.transform.position = pos; go.transform.localScale = scale; go.GetComponent<Renderer>().material.color = col;
            go.AddComponent<DamageableHealth>().maxHealth = maxHp;
            SwarmCreatureAgent ag = go.AddComponent<SwarmCreatureAgent>(); ag.species = sp; ag.doctrine = doc; ag.ApplyRankConfiguration(rk);
            go.SetActive(true);
        }
    }
}