using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Demo
{
    public class FullWarMapStructuresBuilder : MonoBehaviour
    {
        public Vector3 mainBasePos = new Vector3(-360f, 0f, -360f);
        public Vector3 outpostNorthPos = new Vector3(-280f, 0f, 280f);
        public Vector3 outpostSouthPos = new Vector3(280f, 0f, -280f);
        public Vector3 mainHivePos = new Vector3(360f, 0f, 360f);

        public Transform BuildStructures(Transform root)
        {
            CreateBox(root, "Terrain_1km", new Vector3(0f, -0.5f, 0f), new Vector3(1000f, 1f, 1000f), new Color(0.28f, 0.24f, 0.20f));
            //BuildCruiserUAndFleet(root);
			BuildCruiserUWithDocks(root, new Vector3(0f, 300f, 0f));
			BuildWallEnclosure(root, "Base_Principale", mainBasePos, 50f, 12f, false, new Color(0.2f, 0.45f, 0.8f));
            BuildWallEnclosure(root, "Avant_Poste_Nord", outpostNorthPos, 28f, 10f, false, new Color(0.25f, 0.6f, 0.9f));
            BuildWallEnclosure(root, "Avant_Poste_Sud", outpostSouthPos, 28f, 10f, false, new Color(0.25f, 0.6f, 0.9f));

            BuildWallEnclosure(root, "Hive_Enceinte", mainHivePos, 50f, 12f, true, new Color(0.45f, 0.1f, 0.3f));
            GameObject hiveCore = CreateBox(root, "Main_Alien_Hive", mainHivePos + Vector3.up * 5f, new Vector3(16f, 10f, 16f), new Color(0.55f, 0.05f, 0.35f));
            hiveCore.AddComponent<DamageableHealth>().maxHealth = 25000f;

            Vector3[] caves = { new Vector3(-410f, 0f, 410f), new Vector3(410f, 0f, -410f), new Vector3(-90f, 0f, -40f), new Vector3(-40f, 0f, -90f) };
            for (int i = 0; i < caves.Length; i++)
            {
                GameObject cave = CreateBox(root, $"Grotte_Essaim_{i + 1}", caves[i] + Vector3.up * 1.5f, new Vector3(8f, 3f, 8f), new Color(0.5f, 0.12f, 0.12f));
                cave.AddComponent<DamageableHealth>().maxHealth = 1500f;
                cave.AddComponent<BroodNest>().nestSectorName = $"Grotte_{i + 1}";
            }
            return hiveCore.transform;
        }

        private void BuildWallEnclosure(Transform parent, string label, Vector3 center, float size, float gap, bool singleOpening, Color col)
        {
            GameObject grp = new GameObject(label); grp.transform.SetParent(parent); grp.transform.position = center;
            float half = size * 0.5f; float seg = (size - gap) * 0.5f; float off = (gap + seg) * 0.5f;
            // Face Sud & Ouest (ouvertes pour le Hive)
            CreateBox(grp.transform, "Wall_S1", center + new Vector3(-off, 0.5f, -half), new Vector3(seg, 1f, 2f), col);
            CreateBox(grp.transform, "Wall_S2", center + new Vector3(off, 0.5f, -half), new Vector3(seg, 1f, 2f), col);
            CreateBox(grp.transform, "Wall_W1", center + new Vector3(-half, 0.5f, -off), new Vector3(2f, 1f, seg), col);
            CreateBox(grp.transform, "Wall_W2", center + new Vector3(-half, 0.5f, off), new Vector3(2f, 1f, seg), col);
            // Face Nord & Est (fermées si singleOpening == true)
            if (singleOpening) { CreateBox(grp.transform, "Wall_N", center + new Vector3(0f, 0.5f, half), new Vector3(size, 1f, 2f), col); CreateBox(grp.transform, "Wall_E", center + new Vector3(half, 0.5f, 0f), new Vector3(2f, 1f, size), col); }
            else { CreateBox(grp.transform, "Wall_N1", center + new Vector3(-off, 0.5f, half), new Vector3(seg, 1f, 2f), col); CreateBox(grp.transform, "Wall_N2", center + new Vector3(off, 0.5f, half), new Vector3(seg, 1f, 2f), col); CreateBox(grp.transform, "Wall_E1", center + new Vector3(half, 0.5f, -off), new Vector3(2f, 1f, seg), col); CreateBox(grp.transform, "Wall_E2", center + new Vector3(half, 0.5f, off), new Vector3(2f, 1f, seg), col); }
        }

        private GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Color col)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent);
            go.transform.position = pos; go.transform.localScale = scale; go.GetComponent<Renderer>().material.color = col; return go;
        }
		
		private void BuildCruiserUWithDocks(Transform root, Vector3 origin)
        {
            GameObject cruiser = new GameObject("Croiseur_Orbital_U");
            cruiser.transform.SetParent(root); cruiser.transform.position = origin;

            // Bas du U (Salle d'embarquement + Pont Amiral en surplomb)
            CreateBox(cruiser.transform, "Hangar_BasU_Embarquement", origin + new Vector3(0f, 0f, -55f), new Vector3(56f, 4f, 22f), new Color(0.32f, 0.36f, 0.44f));
            CreateBox(cruiser.transform, "Pont_Amiral_Surplomb", origin + new Vector3(0f, 11f, -62f), new Vector3(26f, 6f, 10f), new Color(0.18f, 0.45f, 0.75f));

            // 2 Ailes du U + 6 Docks intérieurs + Flotte amarrée
            for (int side = -1; side <= 1; side += 2)
            {
                float xWing = side * 24f;
                CreateBox(cruiser.transform, side < 0 ? "Aile_U_Gauche" : "Aile_U_Droite", origin + new Vector3(xWing, 0f, 5f), new Vector3(8f, 4f, 100f), new Color(0.35f, 0.4f, 0.48f));
                for (int d = 0; d < 3; d++)
                {
                    Vector3 dockPos = origin + new Vector3(xWing - side * 8f, 2.5f, -30f + d * 32f);
                    Color shipCol = d == 0 ? Color.black : (d == 1 ? new Color(0.75f, 0.85f, 0.95f) : new Color(0.25f, 0.45f, 0.25f));
                    CreateBox(cruiser.transform, $"Vaisseau_Dock_{side}_{d + 1}", dockPos, new Vector3(7f, 2.5f, 12f), shipCol);
                }
            }
        }
		
    }
}