using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Data
{
    [CreateAssetMenu(fileName = "PlanetSwarmCatalog_Map1", menuName = "SamsaraShift/Tables Mobs/3. Catalogue Planète Essaim (PlanetSwarmCatalog)")]
    public class PlanetSwarmCatalogSO : ScriptableObject
    {
        [Header("Planète Associée")]
        public string planetCode = "Map_1";
        public string planetDisplayName = "Sylva-1 (Forêt Géante)";

        [Header("Bestiaire Complet de cette Planète")]
        public List<SwarmCreatureDefinitionSO> planetCreatures = new List<SwarmCreatureDefinitionSO>();

        [Header("Recettes de Groupes du Hive")]
        public List<SwarmWaveRecipeSO> waveRecipes = new List<SwarmWaveRecipeSO>();

        [Header("Cadences du Hive selon l'État (Secondes)")]
        public float dayDispatchInterval = 180f;
        public float nightDispatchInterval = 110f;
        public float frenzyDispatchInterval = 75f;
        public float nightSoloSpawnInterval = 45f;
        public float rearFlyerRefillInterval = 55f;
    }
}