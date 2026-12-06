using UnityEngine;
using UnityEngine.InputSystem;

namespace SamsaraShift.Gameplay.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class SimpleFPSController : MonoBehaviour
    {
        [Header("Vitesses de base (m/s)")]
        public float walkSpeed = 5.5f;
        public float sprintSpeed = 9.0f;
        public float crouchSpeed = 3.0f;
        public float jumpHeight = 1.2f;
        public float gravity = -19.82f;

        [Header("Endurance & Poids de l'équipement")]
        public float maxStamina = 100f;
        public float currentStamina = 100f;
        public float staminaDrainPerSec = 22f;
        public float staminaRegenPerSec = 16f;
        [Range(0f, 50f)] public float carriedWeightKg = 12f;

        [Header("Accroupissement (Touche C ou Ctrl)")]
        public float standingHeight = 1.8f;
        public float crouchingHeight = 1.05f;
        public float crouchTransitionSpeed = 10f;

        [Header("Caméra Souris")]
        public float mouseSensitivity = 0.15f;
        public float maxLookAngle = 85f;

        private CharacterController _controller;
        private Transform _cameraTransform;
        private float _verticalVelocity;
        private float _xRotation;
        private bool _isCrouching;
        private bool _staminaExhausted;
		public bool IsCrouching => _isCrouching;
        public bool IsSprinting { get; private set; }
        public bool IsMoving { get; private set; }

        private void Start()
        {
            _controller = GetComponent<CharacterController>();
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) _cameraTransform = cam.transform;
            currentStamina = maxStamina;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            HandleMouseLook();
            HandleCrouchState();
            HandleMovementAndStamina();
        }

        private void HandleMouseLook()
        {
            if (Mouse.current == null || _cameraTransform == null) return;

            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            float mouseX = mouseDelta.x * mouseSensitivity;
            float mouseY = mouseDelta.y * mouseSensitivity;

            _xRotation = Mathf.Clamp(_xRotation - mouseY, -maxLookAngle, maxLookAngle);
            _cameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }

        private void HandleCrouchState()
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.cKey.wasPressedThisFrame || Keyboard.current.leftCtrlKey.wasPressedThisFrame)
                {
                    _isCrouching = !_isCrouching;
                }
            }

            float targetHeight = _isCrouching ? crouchingHeight : standingHeight;
            _controller.height = Mathf.Lerp(_controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
            _controller.center = new Vector3(0f, _controller.height * 0.5f, 0f);

            if (_cameraTransform != null)
            {
                Vector3 camPos = _cameraTransform.localPosition;
                camPos.y = Mathf.Lerp(camPos.y, targetHeight - 0.15f, crouchTransitionSpeed * Time.deltaTime);
                _cameraTransform.localPosition = camPos;
            }
        }

        private void HandleMovementAndStamina()
        {
            if (Keyboard.current == null) return;

            Vector2 input = Vector2.zero;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;

            Vector3 moveDir = (transform.right * input.x + transform.forward * input.y).normalized;
            bool isMoving = moveDir.sqrMagnitude > 0.01f;

            float weightFactor = 1f - (carriedWeightKg / 50f) * 0.35f;
            bool wantsSprint = Keyboard.current.leftShiftKey.isPressed && isMoving && !_isCrouching && !_staminaExhausted;
            float activeSpeed = walkSpeed;
			IsMoving = isMoving;
            IsSprinting = wantsSprint && currentStamina > 0.5f;
            if (_isCrouching)
            {
                activeSpeed = crouchSpeed;
            }
            else if (wantsSprint && currentStamina > 0.5f)
            {
                activeSpeed = sprintSpeed;
                float drainMultiplier = 1f + (carriedWeightKg / 50f) * 0.6f;
                currentStamina = Mathf.Max(0f, currentStamina - (staminaDrainPerSec * drainMultiplier * Time.deltaTime));
                if (Mathf.Approximately(currentStamina, 0f))
                    _staminaExhausted = true;
            }
            else
            {
                currentStamina = Mathf.Min(maxStamina, currentStamina + (staminaRegenPerSec * Time.deltaTime));
                if (_staminaExhausted && currentStamina >= maxStamina * 0.25f)
                    _staminaExhausted = false;
            }

            if (_controller.isGrounded && _verticalVelocity != 0f && _verticalVelocity * -1f > 0f)
            {
                _verticalVelocity = -2f;
            }

            if (_controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (_isCrouching) _isCrouching = false;
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 finalMove = moveDir * (activeSpeed * weightFactor) + Vector3.up * _verticalVelocity;
            _controller.Move(finalMove * Time.deltaTime);
        }
		private void OnGUI()
        {
            float barWidth = 200f;
            float barHeight = 14f;
            float x = 24f;
            float y = Screen.height - 44f;

            // Fond sombre semi-transparent
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.Box(new Rect(x - 2f, y - 2f, barWidth + 4f, barHeight + 4f), GUIContent.none);

            // Remplissage Stamina (Vert tactique -> Orange si essoufflé)
            float ratio = Mathf.Clamp01(currentStamina / maxStamina);
            GUI.color = _staminaExhausted ? new Color(0.95f, 0.45f, 0.1f, 0.9f) : new Color(0.25f, 0.85f, 0.45f, 0.9f);
            GUI.DrawTexture(new Rect(x, y, barWidth * ratio, barHeight), Texture2D.whiteTexture);

            GUI.color = Color.white;
            GUI.Label(new Rect(x, y - 20f, 260f, 20f), "ENDURANCE (" + Mathf.RoundToInt(carriedWeightKg) + " kg)");
        }
    }
}