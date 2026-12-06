using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Survival
{
    public class NightParasiteDirector : MonoBehaviour
    {
        [Header("Réglages Nocturnes")]
        public bool isNightTime;
        public float spawnRadius = 100f;
        public GameObject parasiteWormPrefab;
        public GameObject infectedSoldierPrefab;

        private readonly List<CorpseState> _activeCorpses = new List<CorpseState>();

        public void RegisterPlayerCorpse(CorpseState corpse)
        {
            if (corpse == null || _activeCorpses.Contains(corpse)) return;
            _activeCorpses.Add(corpse);

            if (isNightTime)
                SpawnParasiteWormNear(corpse);
        }

        public void OnInfectedKilled(Vector3 deathPosition, int originalPlayerId, GameObject corpsePrefab)
        {
            if (corpsePrefab == null) return;

            GameObject newCorpseObj = Instantiate(corpsePrefab, deathPosition, Quaternion.identity);
            CorpseState newCorpse = newCorpseObj.GetComponent<CorpseState>();
            if (newCorpse != null)
            {
                newCorpse.ownerPlayerId = originalPlayerId;
                newCorpse.isSoulExpired = true;
                RegisterPlayerCorpse(newCorpse);
            }
        }

        private void SpawnParasiteWormNear(CorpseState targetCorpse)
        {
            if (parasiteWormPrefab == null || targetCorpse == null) return;

            Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 spawnPos = targetCorpse.transform.position + new Vector3(circle.x, 0f, circle.y);

            GameObject wormObj = Instantiate(parasiteWormPrefab, spawnPos, Quaternion.identity);
            ParasiteWormAgent agent = wormObj.GetComponent<ParasiteWormAgent>();
            if (agent != null)
                agent.AssignTarget(targetCorpse, infectedSoldierPrefab);
        }
    }

    public class ParasiteWormAgent : MonoBehaviour
    {
        public float moveSpeed = 7.5f;
        private CorpseState _target;
        private GameObject _infectedPrefab;

        public void AssignTarget(CorpseState target, GameObject infectedPrefab)
        {
            _target = target;
            _infectedPrefab = infectedPrefab;
        }

        private void Update()
        {
            if (_target == null || _target.status == CorpseStatus.Evacuated || _target.status == CorpseStatus.Parasitized)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 dir = (_target.transform.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, _target.transform.position) <= 1.2f)
            {
                _target.TriggerParasiteReanimation(_infectedPrefab);
                Destroy(gameObject);
            }
        }
    }
}