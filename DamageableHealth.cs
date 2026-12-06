using UnityEngine;

namespace SamsaraShift.Gameplay.Combat
{
    public class DamageableHealth : MonoBehaviour
    {
        public float maxHealth = 100f;
        public bool destroyOnDeath = true;

        private float _currentHealth;
        private bool _isDead;
		public float CurrentHealth => _currentHealth;

        public bool IsDead => _isDead;

        private void Awake()
        {
            _currentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (_isDead) return;

            _currentHealth -= amount;
            if (_currentHealth <= 0f)
            {
                _currentHealth = 0f;
                _isDead = true;

                if (destroyOnDeath)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}