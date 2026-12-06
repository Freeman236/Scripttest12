using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.Swarm
{
    public class SwarmTargetTag : MonoBehaviour
    {
        // Registre global ultra-rapide de toutes les cibles humaines / structures sur la carte
        public static readonly List<SwarmTargetTag> AllTargets = new List<SwarmTargetTag>();
		
        [Header("Identification pour l'IA de l'Essaim")]
        public TargetCategory category = TargetCategory.StandardSoldier;

        [Tooltip("Plus ce score est élevé, plus la cible attire l'attention")]
        public float threatWeight = 1.0f;

        private void OnEnable()
        {
            if (!AllTargets.Contains(this))
                AllTargets.Add(this);
        }

        private void OnDisable()
        {
            AllTargets.Remove(this);
        }

        // Permet de basculer dynamiquement un soldat en "WoundedSoldier" ou "FallenCorpse"
        public void SetCategory(TargetCategory newCategory)
        {
            category = newCategory;
        }
    }
}