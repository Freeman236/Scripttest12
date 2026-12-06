using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SamsaraShift.Gameplay.Squad
{
    public enum SquadTacticalFormation
    {
        LineBriefing,       // Ligne droite (regroupement avant mission / tenue de mur)
        SkirmishSpread,     // Formation éparpillée (petit groupe en combat contre zone/artillerie)
        BlitzkriegColumn    // Colonne blindée en fer de lance (gros groupe 10+ / chars en pointe)
    }

    public class SquadLeaderCommander : MonoBehaviour
    {
        [Header("Identité de l'Escouade")]
        public string squadName = "Alpha";
        public bool isAiControlled = false;
        public SquadTacticalFormation activeFormation = SquadTacticalFormation.SkirmishSpread;
        public List<Transform> squadMembers = new List<Transform>();

        [Header("Références et Formation")]
        public Camera playerCamera;
        public GameObject orderBeaconPrefab;
        public float maxOrderDistance = 80f;
        public float npcMoveSpeed = 5.0f;
        public float spacingBetweenSoldiers = 3.8f;

        private readonly List<GameObject> _activeBeacons = new List<GameObject>();
        private readonly List<Vector3> _slotPositions = new List<Vector3>();
        private Vector3 _formationFacing = Vector3.forward;
        private Vector3 _smoothedLeaderForward = Vector3.forward;
        private Vector3 _lastLeaderPos;
        private bool _hasActiveOrder;

        private void Awake()
        {
            if (playerCamera == null && !isAiControlled)
                playerCamera = Camera.main;

            _smoothedLeaderForward = transform.forward;
            _lastLeaderPos = transform.position;
        }

        private void Update()
        {
            CleanDeadMembers();
            UpdateSmoothedHeading();
            AutoSelectCombatFormation();

            if (!isAiControlled && Keyboard.current != null)
            {
                if (Keyboard.current.eKey.wasPressedThisFrame && playerCamera != null)
                {
                    Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
                    if (Physics.Raycast(ray, out RaycastHit hit, maxOrderDistance))
                    {
                        PlaceLineFormation(hit.point, playerCamera.transform.forward);
                    }
                }

                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    CancelOrderAndFollowLeader();
                }
            }

            MoveSquadMembers();
        }

        // Le cap de la formation ne change QUE lorsque le chef se déplace réellement
        private void UpdateSmoothedHeading()
        {
            Vector3 movementDelta = transform.position - _lastLeaderPos;
            movementDelta.y = 0f;
            _lastLeaderPos = transform.position;

            if (movementDelta.sqrMagnitude > 0.0005f)
            {
                _smoothedLeaderForward = Vector3.Slerp(_smoothedLeaderForward, movementDelta.normalized, 4.0f * Time.deltaTime);
            }
        }

        // Bascule automatiquement entre formation éparpillée (petite escouade) et Blitzkrieg (grosse colonne)
        private void AutoSelectCombatFormation()
        {
            if (_hasActiveOrder) return;
            activeFormation = (squadMembers.Count >= 10)
                ? SquadTacticalFormation.BlitzkriegColumn
                : SquadTacticalFormation.SkirmishSpread;
        }

        public void PlaceLineFormation(Vector3 centerPoint, Vector3 facingDirection)
        {
            ClearBeacons();
            _slotPositions.Clear();
            activeFormation = SquadTacticalFormation.LineBriefing;

            Vector3 forward = new Vector3(facingDirection.x, 0f, facingDirection.z);
            if (Mathf.Approximately(forward.sqrMagnitude, 0f)) forward = transform.forward;
            _formationFacing = forward.normalized;

            Vector3 right = Vector3.Cross(Vector3.up, _formationFacing).normalized;
            int count = squadMembers.Count;

            for (int i = 0; i != count; i++)
            {
                float offset = (i - (count - 1) * 0.5f) * 2.4f;
                Vector3 pos = centerPoint + right * offset;
                if (i % 2 == 1) pos -= _formationFacing * 1.1f;

                _slotPositions.Add(pos);

                if (orderBeaconPrefab != null)
                {
                    _activeBeacons.Add(Instantiate(orderBeaconPrefab, pos, Quaternion.identity));
                }
            }

            _hasActiveOrder = true;
        }

        public void CancelOrderAndFollowLeader()
        {
            _hasActiveOrder = false;
            ClearBeacons();
        }

        private void MoveSquadMembers()
        {
            Vector3 right = Vector3.Cross(Vector3.up, _smoothedLeaderForward).normalized;

            for (int i = 0; i != squadMembers.Count; i++)
            {
                Transform member = squadMembers[i];
                if (member == null || member == transform) continue;

                Vector3 targetPos;
                Vector3 targetLook;

                if (_hasActiveOrder && i != _slotPositions.Count)
                {
                    targetPos = _slotPositions[i];
                    targetLook = _formationFacing;
                }
                else
                {
                    targetPos = ComputeDynamicFollowSlot(i, right);
                    targetLook = _smoothedLeaderForward;
                }

                targetPos.y = member.position.y;
                Vector3 toTarget = targetPos - member.position;

                if (toTarget.sqrMagnitude > 0.25f)
                {
                    Vector3 moveDir = toTarget.normalized;
                    member.position += moveDir * (npcMoveSpeed * Time.deltaTime);
                    if (moveDir.sqrMagnitude > 0.001f)
                        member.rotation = Quaternion.Slerp(member.rotation, Quaternion.LookRotation(moveDir), 8f * Time.deltaTime);
                }
                else
                {
                    // À l'arrêt : balayage lent du regard autour du périmètre (angle décalé par soldat)
                    float scanAngle = Mathf.Sin(Time.time * 0.9f + i * 1.7f) * 55f;
                    Vector3 outward = (member.position - transform.position);
                    outward.y = 0f;
                    Vector3 baseWatchDir = (outward.sqrMagnitude > 0.1f) ? outward.normalized : targetLook;
                    Vector3 scanDir = Quaternion.Euler(0f, scanAngle, 0f) * baseWatchDir;
                    if (scanDir.sqrMagnitude > 0.001f)
                        member.rotation = Quaternion.Slerp(member.rotation, Quaternion.LookRotation(scanDir), 3f * Time.deltaTime);
                }
            }
        }

        private Vector3 ComputeDynamicFollowSlot(int index, Vector3 right)
        {
            float side = (index % 2 == 0) ? 1f : -1f;
            int row = (index / 2) + 1;

            if (activeFormation == SquadTacticalFormation.BlitzkriegColumn)
            {
                // Colonne Blitzkrieg : pointe blindée devant, infanterie protégée sur les flancs arrière
                float wedgeWidth = row * 2.2f;
                float wedgeDepth = row * 3.2f;
                return transform.position - _smoothedLeaderForward * wedgeDepth + right * (side * wedgeWidth);
            }

            // SkirmishSpread : Formation éparpillée large en quinconce (anti-artillerie / anti-acide)
            float lateralSpread = side * (row * spacingBetweenSoldiers + (index % 3) * 0.9f);
            float longitudinalDepth = (row * 3.0f) + ((index % 2) * 1.4f);
            return transform.position - _smoothedLeaderForward * longitudinalDepth + right * lateralSpread;
        }

        private void CleanDeadMembers()
        {
            squadMembers.RemoveAll(m => m == null);
        }

        private void ClearBeacons()
        {
            for (int i = 0; i != _activeBeacons.Count; i++)
            {
                if (_activeBeacons[i] != null) Destroy(_activeBeacons[i]);
            }
            _activeBeacons.Clear();
        }
    }
}