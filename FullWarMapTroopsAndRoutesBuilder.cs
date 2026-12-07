using UnityEngine;
using SpaceConvoyWar.Core;
using SpaceConvoyWar.Data;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class FullWarMapTroopsAndRoutesBuilder : MonoBehaviour
    {
        public FullWarMapStructuresBuilder structures;
        public BattleSimulationBridge simBridge;

        [Header("Table Centrale Unique des Skins / Prefabs")]
        public UnitVisualRegistryTable visualRegistry;

        [ContextMenu("Générer & Conserver la Map 1km Complète")]
        public void BuildAndKeepFullWarMap()
        {
            if (structures == null) structures = GetComponent<FullWarMapStructuresBuilder>();
            if (simBridge == null) simBridge = GetComponent<BattleSimulationBridge>();
            if (simBridge != null) simBridge.dayNightCycleDuration = 600f;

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

            GameObject tankPf = visualRegistry != null ? visualRegistry.GetHumanPrefab(SoldierRoleId.TankPilot) : null;
            GameObject mechPf = visualRegistry != null ? visualRegistry.GetHumanPrefab(SoldierRoleId.MechPilot) : null;

            SpawnUnit(root, "Char_Lourd_1", tankPf, PrimitiveType.Cube, structures.outpostNorthPos + new Vector3(22f, 0f, 0f), new Vector3(4.2f, 2.6f, 7.5f), Color.cyan, 900f, TargetCategory.ArmoredVehicle);
            SpawnUnit(root, "Char_Lourd_2", tankPf, PrimitiveType.Cube, structures.outpostSouthPos + new Vector3(22f, 0f, 0f), new Vector3(4.2f, 2.6f, 7.5f), Color.cyan, 900f, TargetCategory.ArmoredVehicle);
            for (int m = 0; m < 4; m++)
            {
                Vector3 ap = (m < 2) ? structures.outpostNorthPos : structures.outpostSouthPos;
                SpawnUnit(root, $"Mecha_{m + 1}", mechPf, PrimitiveType.Cube, ap + new Vector3(16f, 0f, (m % 2 == 0 ? -7f : 7f)), new Vector3(2.6f, 5.5f, 2.6f), new Color(1f, 0.78f, 0.1f), 500f, TargetCategory.ArmoredVehicle);
            }
        }
		private void SpawnHumanSquad(Transform root, string squadName, Vector3 center)
        {
            GameObject sq = new GameObject(squadName);
            sq.transform.SetParent(root, false);
            for (int i = 0; i < 6; i++)
            {
                SoldierRoleId role = (i == 0) ? SoldierRoleId.SquadSergeant : (i == 1 ? SoldierRoleId.SquadMedic : SoldierRoleId.Infantryman);
                GameObject pf = visualRegistry != null ? visualRegistry.GetHumanPrefab(role) : null;
                Color c = (i == 0) ? new Color(1f, 0.85f, 0.1f) : (i == 1 ? Color.green : new Color(0.15f, 0.55f, 1f));
                Vector3 pos = center + new Vector3((i % 3) * 2.2f, 0f, (i / 3) * 2.2f);
                SpawnUnit(sq.transform, $"{squadName}_M{i + 1}", pf, PrimitiveType.Capsule, pos, new Vector3(0.8f, 1.8f, 0.8f), c, 100f, TargetCategory.Infantry);
            }
        }

        private void SpawnHiveGarrisonAndSwarm30(Transform root)
        {
            GameObject guardPf = visualRegistry != null ? visualRegistry.GetBugPrefab(CreatureSpecies.ShieldBeetle, HierarchyRank.RoyalGuard) : null;
            for (int g = 0; g < 6; g++)
            {
                float a = g * Mathf.PI * 2f / 6f;
                SpawnUnit(root, $"Garde_Hive_{g + 1}", guardPf, PrimitiveType.Capsule, structures.hivePos + new Vector3(Mathf.Cos(a) * 16f, 0f, Mathf.Sin(a) * 16f), new Vector3(1.8f, 2.2f, 1.8f), new Color(0.75f, 0.1f, 0.9f), 450f, TargetCategory.SwarmCreature);
            }

            CreatureSpecies[] sp = { CreatureSpecies.ScuttlerSwarm, CreatureSpecies.ShieldBeetle, CreatureSpecies.LeapMantis, CreatureSpecies.BombardierBug, CreatureSpecies.NightHornet, CreatureSpecies.CentipedeBehemoth };
            HierarchyRank[] rk = { HierarchyRank.WorkerDrone, HierarchyRank.SoldierCaste, HierarchyRank.EliteHunter, HierarchyRank.ArtilleryCaste, HierarchyRank.EliteHunter, HierarchyRank.RoyalGuard };
            Color[] cols = { new Color(0.95f, 0.25f, 0.1f), new Color(0.6f, 0.15f, 0.1f), new Color(1f, 0.5f, 0.05f), new Color(0.8f, 0.8f, 0.1f), new Color(0.45f, 0.1f, 0.7f), new Color(0.35f, 0.05f, 0.05f) };
            float[] hps = { 65f, 260f, 160f, 220f, 120f, 950f };

            for (int i = 0; i < 30; i++)
            {
                int k = i % 6;
                GameObject bugPf = visualRegistry != null ? visualRegistry.GetBugPrefab(sp[k], rk[k]) : null;
                Vector3 pos = structures.hivePos + new Vector3(-28f + (i % 6) * 10f, 0f, -25f - (i / 6) * 8f);
                GameObject mob = SpawnUnit(root, $"Essaim_{sp[k]}_{i + 1}", bugPf, PrimitiveType.Capsule, pos, k == 5 ? new Vector3(3f, 2.5f, 6f) : new Vector3(1.2f, 1.3f, 1.5f), cols[k], hps[k], TargetCategory.SwarmCreature);
                var agent = mob.AddComponent<SwarmCreatureAgent>();
                agent.species = sp[k];
                agent.rank = rk[k];
            }
        }

        private GameObject SpawnUnit(Transform parent, string n, GameObject prefab, PrimitiveType fallbackShape, Vector3 pos, Vector3 scale, Color col, float hp, TargetCategory cat)
        {
            GameObject go = prefab != null ? Instantiate(prefab, parent) : GameObject.CreatePrimitive(fallbackShape);
            go.name = n;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos + Vector3.up * (prefab != null ? 0f : scale.y * 0.5f);
            if (prefab == null)
            {
                go.transform.localScale = scale;
                go.GetComponent<Renderer>().sharedMaterial.color = col;
            }
            var h = go.GetComponent<DamageableHealth>() ?? go.AddComponent<DamageableHealth>();
            h.maxHealth = hp;
            var tag = go.GetComponent<SwarmTargetTag>() ?? go.AddComponent<SwarmTargetTag>();
            tag.category = cat;
            return go;
        }

        private void BuildAllRoutesAndPerches(Transform root)
        {
            string[] rNames = { "Route_Ouest_AP1", "Route_Est_AP2", "Route_Centre_Directe", "Piste_Solo_1", "Piste_Solo_2" };
            for (int r = 0; r < rNames.Length; r++)
            {
                float xOff = (r - 2) * 85f;
                Vector3[] pts = { structures.hivePos + new Vector3(xOff * 0.4f, 0f, -20f), new Vector3(xOff, 0f, -260f), new Vector3(xOff * 1.1f, 0f, -450f) };
                SwarmMapWaypoint prev = null;
                for (int p = 0; p < pts.Length; p++)
                {
                    var wp = new GameObject($"{rNames[r]}_WP{p + 1}").AddComponent<SwarmMapWaypoint>();
                    wp.transform.SetParent(root, false);
                    wp.transform.localPosition = pts[p];
                    wp.tactic = (r >= 3) ? SwarmRouteTactic.SoloHunter : SwarmRouteTactic.MainSwarm;
                    wp.isRouteStartPoint = (p == 0);
                    if (prev != null) prev.nextWaypoints.Add(wp);
                    prev = wp;
                }
            }
        }
    }
}