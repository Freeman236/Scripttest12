using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SamsaraShift.Gameplay.Swarm;
using SamsaraShift.Core;

namespace SamsaraShift.Gameplay.Squad
{
    public enum TacticalPingType
    {
        MoveOrDanger,           // Point de passage ou alerte générique
        AntiArmorPriority,      // Béhémoth / Porte-Bouclier / Artillerie -> Alerte Tanks, Méchas & Lance-roquettes
        AntiAirPriority,        // Créature volante -> Alerte DCA & VTOL
        InfantrySwarmPriority,  // Femelle Alpha / Meute -> Alerte Infanterie & Soutien
        BroodNestObjective,     // Nid / Reine repéré -> Alerte Commandement (Mission d'attaque)
        MedicEvacBeacon         // Soldat blessé ou cadavre -> Alerte Medics & Évacuation
    }

    public enum UnitCombatSpecialty
    {
        StandardInfantry,
        HeavySupport,
        AntiArmorRocket,
        MechOrTank,
        Medic,
        CommandOfficer
    }

    public class TacticalPingSystem : MonoBehaviour
    {
        [Header("Spécialité de cette unité (pour recevoir les alertes ciblées)")]
        public UnitCombatSpecialty unitSpecialty = UnitCombatSpecialty.StandardInfantry;

        [Header("Références & Portées")]
        public Camera playerCamera;
        public float maxPingDistance = 250f;
        public float specialistAlertRadius = 150f;
        public float pingDuration = 18f;
		public bool canUseReconBinoculars = true;
        public float binocularsZoomFov = 22f;
        public float maxDcaReconDistance = 1200f;

        [Header("Visuel des Balises (Optionnel)")]
        public GameObject defaultPingPrefab;

        public static readonly List<TacticalPingSystem> ActiveUnits = new List<TacticalPingSystem>();

        private void Awake()
        {
            if (playerCamera == null)
                playerCamera = Camera.main;
        }

        private void OnEnable()
        {
            if (!ActiveUnits.Contains(this))
                ActiveUnits.Add(this);
        }

        private void OnDisable()
        {
            ActiveUnits.Remove(this);
        }

        private void Update()
        {
            if (Keyboard.current == null || playerCamera == null) return;

            bool pingPressed = Keyboard.current.tKey.wasPressedThisFrame;
            if (Mouse.current != null && Mouse.current.middleButton.wasPressedThisFrame)
                pingPressed = true;

            if (pingPressed)
            {
                SendTacticalPing();
            }
        }

        public void SendTacticalPing()
        {
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, maxPingDistance))
                return;

            TacticalPingType pingType = ClassifyTarget(hit.collider.gameObject);
            SpawnPingMarker(pingType, hit.point, hit.collider.transform);
            DispatchAlertToSpecialists(pingType, hit.point, hit.collider.transform);
        }
		
		public void TrySpotDcaWithBinoculars()
        {
            if (!canUseReconBinoculars || playerCamera == null) return;
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDcaReconDistance)) return;

            EnemyDcaBattery dca = hit.collider.GetComponentInParent<EnemyDcaBattery>();
            if (dca != null)
            {
                dca.SpotBatteryForFiveMinutes();
                SpawnPingMarker(TacticalPingType.BroodNestObjective, dca.transform.position, dca.transform);
            }
        }

        private TacticalPingType ClassifyTarget(GameObject hitObj)
        {
            SwarmCreatureAgent creature = hitObj.GetComponentInParent<SwarmCreatureAgent>();
            if (creature != null)
            {
                if (creature.rank == HierarchyRank.BroodQueen)
                    return TacticalPingType.BroodNestObjective;

                if (creature.species == CreatureSpecies.Behemoth ||
                    creature.species == CreatureSpecies.ShieldBearer ||
                    creature.species == CreatureSpecies.HeavyArtillery ||
                    creature.rank == HierarchyRank.RoyalGuard ||
                    creature.hasFrontalArmor)
                {
                    return TacticalPingType.AntiArmorPriority;
                }

                if (creature.species == CreatureSpecies.Shrieker)
                    return TacticalPingType.AntiAirPriority;

                return TacticalPingType.InfantrySwarmPriority;
            }

            SwarmTargetTag humanTag = hitObj.GetComponentInParent<SwarmTargetTag>();
            if (humanTag != null)
            {
                if (humanTag.category == TargetCategory.WoundedSoldier || humanTag.category == TargetCategory.FallenCorpse)
                    return TacticalPingType.MedicEvacBeacon;
            }

            return TacticalPingType.MoveOrDanger;
        }

        private void DispatchAlertToSpecialists(TacticalPingType type, Vector3 worldPos, Transform target)
        {
            float radiusSqr = specialistAlertRadius * specialistAlertRadius;

            for (int i = 0; i != ActiveUnits.Count; i++)
            {
                TacticalPingSystem receiver = ActiveUnits[i];
                if (receiver == null) continue;

                float distSqr = (receiver.transform.position - worldPos).sqrMagnitude;
                bool isGlobalCommandAlert = (type == TacticalPingType.BroodNestObjective && receiver.unitSpecialty == UnitCombatSpecialty.CommandOfficer);

                if (!isGlobalCommandAlert && distSqr > radiusSqr)
                    continue;

                if (ShouldReceiveAlert(receiver.unitSpecialty, type))
                {
                    receiver.OnTargetedAlertReceived(type, worldPos, target);
                }
            }
        }

        private bool ShouldReceiveAlert(UnitCombatSpecialty specialty, TacticalPingType type)
        {
            switch (type)
            {
                case TacticalPingType.AntiArmorPriority:
                    return specialty == UnitCombatSpecialty.AntiArmorRocket ||
                           specialty == UnitCombatSpecialty.MechOrTank ||
                           specialty == UnitCombatSpecialty.CommandOfficer;

                case TacticalPingType.MedicEvacBeacon:
                    return specialty == UnitCombatSpecialty.Medic;

                case TacticalPingType.BroodNestObjective:
                    return specialty == UnitCombatSpecialty.CommandOfficer;

                case TacticalPingType.InfantrySwarmPriority:
                    return specialty == UnitCombatSpecialty.StandardInfantry ||
                           specialty == UnitCombatSpecialty.HeavySupport;
            }
            return true;
        }

        public void OnTargetedAlertReceived(TacticalPingType type, Vector3 worldPos, Transform target)
        {
            Debug.Log("[Alerte Spécialiste -> " + unitSpecialty + "] Cible " + type + " signalée à " + Mathf.RoundToInt(Vector3.Distance(transform.position, worldPos)) + "m !");
        }

        private void SpawnPingMarker(TacticalPingType type, Vector3 worldPos, Transform targetTransform)
        {
            Color fallbackColor = Color.yellow;
            if (type == TacticalPingType.AntiArmorPriority) fallbackColor = new Color(1f, 0.35f, 0f); // Orange Anti-Char
            else if (type == TacticalPingType.InfantrySwarmPriority) fallbackColor = Color.red;
            else if (type == TacticalPingType.BroodNestObjective) fallbackColor = new Color(0.75f, 0.1f, 0.95f);
            else if (type == TacticalPingType.MedicEvacBeacon) fallbackColor = Color.cyan;

            GameObject marker;
            if (defaultPingPrefab != null)
            {
                marker = Instantiate(defaultPingPrefab, worldPos + Vector3.up * 2.2f, Quaternion.identity);
            }
            else
            {
                marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(marker.GetComponent<Collider>());
                marker.transform.position = worldPos + Vector3.up * 3f;
                marker.transform.localScale = new Vector3(0.35f, 3f, 0.35f);
                Renderer r = marker.GetComponent<Renderer>();
                if (r != null)
                {
                    r.material.color = fallbackColor;
                    if (r.material.HasProperty("_BaseColor"))
                        r.material.SetColor("_BaseColor", fallbackColor);
                }
            }

            if (targetTransform != null && (type == TacticalPingType.AntiArmorPriority || type == TacticalPingType.InfantrySwarmPriority))
            {
                marker.transform.SetParent(targetTransform);
            }

            Destroy(marker, pingDuration);
        }
    }
}