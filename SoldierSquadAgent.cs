using UnityEngine;
using SamsaraShift.Gameplay.Combat;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Gameplay.Squad
{
    public enum SquadMateState { Active, Downed, Dead }
    public enum SquadMateRole { Rifleman, Medic, Heavy, Scout }

    public class SoldierSquadAgent : MonoBehaviour
    {
        [Header("Rôle & État du Soldat")]
        public SquadMateRole role = SquadMateRole.Rifleman;
        public SquadMateState currentState = SquadMateState.Active;
        public float maxHealth = 100f;
        public float currentHealth = 100f;

        [Header("Statistiques de tir du soldat PNJ")]
        public float detectionRange = 45f;
        public float fireRate = 2.5f;
        public float damagePerShot = 25f;
        public float accuracy = 0.85f;

        private float _nextFireTime;

        private void Update()
        {
            if (currentState != SquadMateState.Active) return;
            if (Time.time < _nextFireTime) return;

            SwarmCreatureAgent closestEnemy = FindClosestEnemy();
            if (closestEnemy != null)
            {
                _nextFireTime = Time.time + (1f / fireRate);
                ShootAtEnemy(closestEnemy);
            }
        }

        public void PutDowned()
        {
            if (currentState != SquadMateState.Active) return;
            currentState = SquadMateState.Downed;
            currentHealth = 15f;
        }

        public void ReviveByMedic()
        {
            if (currentState != SquadMateState.Downed) return;
            currentState = SquadMateState.Active;
            currentHealth = maxHealth * 0.6f;
        }

        private SwarmCreatureAgent FindClosestEnemy()
        {
            if (SwarmManager.Instance == null) return null;

            SwarmCreatureAgent[] enemies = FindObjectsByType<SwarmCreatureAgent>();
            SwarmCreatureAgent bestTarget = null;
            float bestDistSqr = detectionRange * detectionRange;

            for (int i = 0; i < enemies.Length; i++)
            {
                float distSqr = (enemies[i].transform.position - transform.position).sqrMagnitude;
                if (distSqr < bestDistSqr)
                {
                    bestDistSqr = distSqr;
                    bestTarget = enemies[i];
                }
            }
            return bestTarget;
        }

        private void ShootAtEnemy(SwarmCreatureAgent target)
        {
            Vector3 lookDir = target.transform.position - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), 12f * Time.deltaTime);
            }

            if (Random.value <= accuracy)
            {
                DamageableHealth health = target.GetComponent<DamageableHealth>();
                if (health != null)
                {
                    health.TakeDamage(damagePerShot);
                }
            }
        }
    }
}