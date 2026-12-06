using System;
using UnityEngine;

namespace SamsaraShift.Gameplay.Combat
{
    public enum CreatureCriticalPartType { Eyes, FlankWeakspot, AcidSac, LimbJoint }
    public enum CreatureSpecialDebuffState { None, BlindedPillbugRoll, CrippledSlow, AcidRupture }

    [Serializable]
    public class CriticalBodyZone
    {
        public string zoneName = "Yeux";
        public CreatureCriticalPartType partType = CreatureCriticalPartType.Eyes;
        public Collider zoneCollider;
        public int zoneMaxHp = 180;
        public int zoneCurrentHp = 180;
        public CreatureSpecialDebuffState stateOnDestroyed = CreatureSpecialDebuffState.BlindedPillbugRoll;
        public bool isDestroyed = false;
    }

    public class CreatureAnatomyAndTargetMark : MonoBehaviour
    {
        [Header("Résistance Sylva-1 & Carapace Frontale")]
        public int maxBodyHp = 1050; // ~1 chargeur complet de fusil (30 x 35)
        public int currentBodyHp = 1050;
        [Range(0.1f, 1f)] public float frontalArmorMultiplier = 0.55f;

        [Header("Points Critiques Anatomiques (Zéro Indication HUD)")]
        public CriticalBodyZone[] criticalZones;
        public CreatureSpecialDebuffState activeSpecialState = CreatureSpecialDebuffState.None;

        [Header("Désignation de Cible par Chef d'Escouade (+10% Dégâts)")]
        public int markedBySquadId = -1;
        public GameObject redSquadMarkerVisual; // Activé uniquement en local pour les membres de markedBySquadId

        private void Awake()
        {
            currentBodyHp = maxBodyHp;
            if (redSquadMarkerVisual != null) redSquadMarkerVisual.SetActive(false);
        }

        // Appelé par le Chef d'infanterie ou Chef SEAL pour désigner la cible à son escouade
        public void SetSquadLeaderTargetMark(int squadId, int localViewerSquadId)
        {
            markedBySquadId = squadId;
            if (redSquadMarkerVisual != null)
                redSquadMarkerVisual.SetActive(markedBySquadId >= 0 && markedBySquadId == localViewerSquadId);
        }

        public void ApplyLocalizedDamage(int rawDamage, Collider hitCollider, Vector3 hitDirection, int attackerSquadId)
        {
            if (currentBodyHp <= 0) return;

            float mult = 1f;
            bool isFrontalHit = Vector3.Dot(transform.forward, -hitDirection.normalized) > 0.5f;
            if (isFrontalHit) mult *= frontalArmorMultiplier;

            if (attackerSquadId >= 0 && attackerSquadId == markedBySquadId)
                mult *= 1.10f; // Bonus +10% escouade sur cible désignée

            int finalDmg = Mathf.Max(1, Mathf.RoundToInt(rawDamage * mult));

            // Vérifie si un point critique anatomique a été touché (sans UI)
            if (criticalZones != null && hitCollider != null)
            {
                for (int i = 0; i != criticalZones.Length; i++)
                {
                    CriticalBodyZone z = criticalZones[i];
                    if (z.isDestroyed || z.zoneCollider != hitCollider) continue;

                    z.zoneCurrentHp -= finalDmg;
                    if (z.zoneCurrentHp <= 0)
                    {
                        z.zoneCurrentHp = 0;
                        z.isDestroyed = true;
                        activeSpecialState = z.stateOnDestroyed;
                    }
                    break;
                }
            }

            currentBodyHp = Mathf.Max(0, currentBodyHp - finalDmg);
        }
    }
}