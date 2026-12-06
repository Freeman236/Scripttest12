using UnityEngine;
using SamsaraShift.Core;
using SamsaraShift.Gameplay.Player;
using SamsaraShift.Survival;

namespace SamsaraShift.Gameplay.Player
{
    public class ParachuteAndDragController : MonoBehaviour
    {
        [Header("Parachute de Secours (Chute Libre)")]
        public bool isAirborneAfterEject = false;
        public bool isParachuteDeployed = false;
        public float parachuteDescentSpeed = 6.0f;
        public float freefallDescentSpeed = 24.0f;

        [Header("Interaction Terrain (E maintenu / F soin)")]
        public float interactionRange = 2.8f;
        public Transform draggedBodyTransform;
        public bool isCurrentlyDragging = false;

        private CharacterController _cc;

        private void Awake() { _cc = GetComponent<CharacterController>(); }

        private void Update()
        {
            HandleParachuteDescent();
            HandleHealOrStabilizeInput();
            HandleDragBodyHoldInput();
        }

        public void BeginFreefallAfterEject()
        {
            isAirborneAfterEject = true;
            isParachuteDeployed = false;
        }

        private void HandleParachuteDescent()
        {
            if (!isAirborneAfterEject) return;

            if (!isParachuteDeployed && Input.GetKeyDown(GameKeyBindings.InteractBoardOrParachute))
            {
                isParachuteDeployed = true;
                Debug.Log("[PARACHUTE] Parachute de secours déployé !");
            }

            float fallSpeed = isParachuteDeployed ? parachuteDescentSpeed : freefallDescentSpeed;
            if (_cc != null)
            {
                _cc.Move(Vector3.down * (fallSpeed * Time.deltaTime));
                if (_cc.isGrounded)
                {
                    isAirborneAfterEject = false;
                    isParachuteDeployed = false;
                }
            }
        }

        private void HandleHealOrStabilizeInput()
        {
            if (!Input.GetKeyDown(GameKeyBindings.HealOrStabilize)) return;
            Collider[] hits = Physics.OverlapSphere(transform.position, interactionRange);
            for (int i = 0; i < hits.Length; i++)
            {
                var rescue = hits[i].GetComponentInParent<SquadRescueInteraction>();
                if (rescue != null && rescue.TryStabilizeCriticalSoldier()) return;
            }
        }

        private void HandleDragBodyHoldInput()
        {
            if (Input.GetKey(GameKeyBindings.DragBodyHoldKey))
            {
                if (!isCurrentlyDragging) TryGrabNearestBody();
                if (isCurrentlyDragging && draggedBodyTransform != null)
                    draggedBodyTransform.position = transform.position - transform.forward * 1.1f;
            }
            else if (isCurrentlyDragging)
            {
                isCurrentlyDragging = false;
                draggedBodyTransform = null;
            }
        }

        private void TryGrabNearestBody()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, interactionRange);
            for (int i = 0; i < hits.Length; i++)
            {
                var rescue = hits[i].GetComponentInParent<SquadRescueInteraction>();
                if (rescue != null && rescue.medicalState == SoldierMedicalState.StabilizedMedevac10s)
                {
                    draggedBodyTransform = rescue.transform;
                    isCurrentlyDragging = true;
                    return;
                }
            }
        }
    }
}