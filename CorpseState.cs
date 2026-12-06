using UnityEngine;

namespace SamsaraShift.Survival
{
    public enum CorpseStatus { OnGround, BeingCarried, DroppedSursis, Evacuated, Parasitized }

    public class CorpseState : MonoBehaviour
    {
        public const float K_SOUL_RECOVERY_TIME = 20f;
        public const float K_DROP_SURSIS_TIME = 10f;

        [Header("État Cadavre Joueur")]
        public int ownerPlayerId;
        public CorpseStatus status = CorpseStatus.OnGround;
        public float timer = K_SOUL_RECOVERY_TIME;
        public bool isSoulExpired;
        public bool isInfectedReanimated;

        private void Update()
        {
            if (status == CorpseStatus.Evacuated || status == CorpseStatus.Parasitized) return;
            if (status == CorpseStatus.BeingCarried) return;

            timer -= Time.deltaTime;
            if (timer <= 0f && !isSoulExpired)
            {
                isSoulExpired = true;
                // L'âme du joueur passe à l'écran de respawn classique, mais le corps physique reste au sol !
            }
        }

        public void StartCarry()
        {
            if (status == CorpseStatus.Parasitized || status == CorpseStatus.Evacuated) return;
            status = CorpseStatus.BeingCarried;
        }

        public void DropCorpse()
        {
            if (status != CorpseStatus.BeingCarried) return;
            status = CorpseStatus.DroppedSursis;
            if (!isSoulExpired) timer = K_DROP_SURSIS_TIME;
        }

        public void CompleteEvacuation()
        {
            status = CorpseStatus.Evacuated;
            Destroy(gameObject, 0.2f);
        }

        public void TriggerParasiteReanimation(GameObject infectedZombiePrefab)
        {
            if (status == CorpseStatus.Evacuated || status == CorpseStatus.Parasitized) return;
            status = CorpseStatus.Parasitized;
            isInfectedReanimated = true;
            isSoulExpired = true;

            if (infectedZombiePrefab != null)
                Instantiate(infectedZombiePrefab, transform.position, transform.rotation);

            Destroy(gameObject, 0.1f);
        }
    }
}