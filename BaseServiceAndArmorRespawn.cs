using System.Collections;
using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Vehicles;

namespace SamsaraShift.Gameplay.World
{
    public class BaseServiceAndArmorRespawn : MonoBehaviour
    {
        [Header("Zone Carrée de Base (Associer un MapAnchorPoint)")]
        public MapAnchorPoint anchorZone;
        public float serviceRadius = 6f;
        public bool isBaseControlledByHumans = true;

        [Header("Paramètres Respawn Blindé (Journée -> Base, Aube -> Croiseur)")]
        public bool isHeavyArmorOrMecha = true; // true = 5 min, false (VBM/Corbillard) = 3 min
        public Transform groundBaseGaragePoint;
        public Transform cruiserHangarReturnPoint;

        [Header("Jetpack Garde du Général (50-100m altitude, 2km max)")]
        public bool isGeneralGuardJetpackUser = false;
        public float jetpackCruiseAltitude = 75f;
        public float jetpackMaxDistance = 2000f;
        public float jetpackSpeed = 48f;
        public float jetpackCooldown = 90f;

        private float _nextJetpackReadyTime = 0f;
        private bool _isJetpackFlying = false;

        private void Start()
        {
            if (DualTimePlanetClock.Instance != null)
                DualTimePlanetClock.Instance.OnEarthDawnTriggered += OnEarthDawnTeleportToCruiser;
        }

        private void OnDestroy()
        {
            if (DualTimePlanetClock.Instance != null)
                DualTimePlanetClock.Instance.OnEarthDawnTriggered -= OnEarthDawnTeleportToCruiser;
        }

        private void Update()
        {
            if (anchorZone == null || !isBaseControlledByHumans) return;
            ProcessBaseSquareServices();
        }

        private void ProcessBaseSquareServices()
        {
            if (anchorZone.anchorType == MapAnchorType.VehicleRepairAndAmmoPad)
            {
                Collider[] hits = Physics.OverlapSphere(anchorZone.transform.position, serviceRadius);
                for (int i = 0; i < hits.Length; i++)
                {
                    var ammo = hits[i].GetComponentInParent<VehicleAmmoLogistics>();
                    if (ammo != null) ammo.OutpostFixedResupply(true);
                    var turret = hits[i].GetComponentInParent<TurretComponentHealth>();
                    if (turret != null && turret.isTurretDestroyed) turret.RepairTurretAndReviveGunnerAtDock();
                }
            }
        }

        // Appelé à la destruction d'un Char, Mécha, VBM ou Corbillard -> respawn à la Base en journée
        public void ScheduleDaytimeBaseRespawn(GameObject vehicleRoot)
        {
            float delay = isHeavyArmorOrMecha ? 300f : 180f;
            StartCoroutine(RespawnVehicleAtBaseGarage(vehicleRoot, delay));
        }

        private IEnumerator RespawnVehicleAtBaseGarage(GameObject vehicleRoot, float delay)
        {
            vehicleRoot.SetActive(false);
            yield return new WaitForSeconds(delay);
            if (groundBaseGaragePoint != null) vehicleRoot.transform.position = groundBaseGaragePoint.position;
            vehicleRoot.SetActive(true);
        }

        // Avant la balance matinale du Karma : téléporte Chars & Méchas au Croiseur
        private void OnEarthDawnTeleportToCruiser(int dayIndex)
        {
            if (!isHeavyArmorOrMecha || cruiserHangarReturnPoint == null) return;
            transform.position = cruiserHangarReturnPoint.position;
        }

        // Jetpack réservé aux Gardes du Général pour rallier le Général (50-100m altitude, 2km max)
        public bool TryActivateGuardJetpackToGeneral(Vector3 generalPosition)
        {
            if (!isGeneralGuardJetpackUser || _isJetpackFlying || Time.time < _nextJetpackReadyTime) return false;
            float dist = Vector3.Distance(transform.position, generalPosition);
            if (dist > jetpackMaxDistance) return false;

            _nextJetpackReadyTime = Time.time + jetpackCooldown;
            StartCoroutine(JetpackFlightCoroutine(generalPosition));
            return true;
        }

        private IEnumerator JetpackFlightCoroutine(Vector3 targetGroundPos)
        {
            _isJetpackFlying = true;
            Vector3 highCruise = new Vector3(targetGroundPos.x, targetGroundPos.y + jetpackCruiseAltitude, targetGroundPos.z);
            while (Vector3.Distance(transform.position, highCruise) > 4f)
            {
                transform.position = Vector3.MoveTowards(transform.position, highCruise, jetpackSpeed * Time.deltaTime);
                yield return null;
            }
            transform.position = targetGroundPos + Vector3.back * 2f;
            _isJetpackFlying = false;
        }
    }

}