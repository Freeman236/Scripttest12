using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Combat;

namespace SamsaraShift.Gameplay.Swarm
{
    public class BroodNest : MonoBehaviour
    {
        public static readonly List<BroodNest> ActiveNests = new List<BroodNest>();

        [Header("Identité & État du Nid")]
        public string nestSectorName = "Nid Souterrain Alpha";
        public bool isAlerted = false;
        public float alertDecayDelay = 25f;

        [Header("Garnison & Ponte de Défense")]
        public GameObject[] nestDefenderPrefabs;
        public Transform[] nestSpawnPoints;
        public int maxGarrisonSize = 12;
        public float spawnWaveInterval = 8f;

        private readonly List<GameObject> _spawnedDefenders = new List<GameObject>();
        private DamageableHealth _nestHealth;
        private float _alertEndTime;
        private float _nextSpawnTime;

        private void OnEnable()
        {
            if (!ActiveNests.Contains(this))
                ActiveNests.Add(this);
        }

        private void OnDisable()
        {
            ActiveNests.Remove(this);
        }

        private void Awake()
        {
            _nestHealth = GetComponent<DamageableHealth>();
        }

        private void Update()
        {
            if (_nestHealth != null && _nestHealth.IsDead)
            {
                OnNestDestroyed();
                return;
            }

            if (isAlerted && Time.time > _alertEndTime)
            {
                isAlerted = false;
            }

            if (isAlerted && Time.time >= _nextSpawnTime)
            {
                _nextSpawnTime = Time.time + spawnWaveInterval;
                SpawnDefenderWave();
            }
        }

        // Appelé lorsqu'un coup de feu est tiré à proximité (arme bruyante vs silencieux)
        public static void BroadcastGunfireNoise(Vector3 origin, bool isSuppressed)
        {
            float radius = isSuppressed
                ? GameConstants.K_NEST_SILENCED_GUNFIRE_ALERT_RADIUS
                : GameConstants.K_NEST_LOUD_GUNFIRE_ALERT_RADIUS;

            for (int i = 0; i != ActiveNests.Count; i++)
            {
                BroodNest nest = ActiveNests[i];
                if (nest == null) continue;

                if (Vector3.Distance(origin, nest.transform.position) <= radius)
                {
                    nest.TriggerNestAlert(origin);
                }
            }
        }

        public void TriggerNestAlert(Vector3 threatPosition)
        {
            if (!isAlerted)
            {
                Debug.Log("[Alerte Essaim] Le nid '" + nestSectorName + "' a repéré une intrusion et libère sa garnison !");
            }
            isAlerted = true;
            _alertEndTime = Time.time + alertDecayDelay;
        }

        private void SpawnDefenderWave()
        {
            _spawnedDefenders.RemoveAll(d => d == null);
            if (_spawnedDefenders.Count >= maxGarrisonSize) return;
            if (nestDefenderPrefabs == null || nestDefenderPrefabs.Length == 0) return;

            Transform point = (nestSpawnPoints != null && nestSpawnPoints.Length != 0)
                ? nestSpawnPoints[Random.Range(0, nestSpawnPoints.Length)]
                : transform;

            GameObject prefab = nestDefenderPrefabs[Random.Range(0, nestDefenderPrefabs.Length)];
            Vector2 offset = Random.insideUnitCircle * 2.5f;
            Vector3 spawnPos = point.position + new Vector3(offset.x, 0f, offset.y);

            GameObject defender = Instantiate(prefab, spawnPos, point.rotation);
            _spawnedDefenders.Add(defender);
        }

        private void OnNestDestroyed()
        {
            Debug.Log("[Victoire Secteur] Le nid '" + nestSectorName + "' a été détruit ! Bonus de Karma pour l'escouade.");
            Destroy(gameObject);
        }
    }
}