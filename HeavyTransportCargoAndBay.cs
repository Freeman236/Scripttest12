using System.Collections;
using UnityEngine;
using SamsaraShift.Core;

namespace SamsaraShift.Gameplay.Vehicles
{
    public class HeavyTransportCargoAndBay : MonoBehaviour
    {
        [Header("Soute & Voyant Lumineux de Parachutage")]
        public bool isBayOpenForJump = false;
        public Renderer baySignalLightRenderer;
        public Color closedRedColor = Color.red;
        public Color openGreenColor = Color.green;
		
		public AudioSource bayAlarmAudioSource;
        public AudioClip greenJumpSignalClip;

        [Header("Caméra Ventrale Fixe (Touche Maintenue à l'Atterrissage)")]
        public Camera cockpitCamera;
        public Camera ventralGroundCamera;

        [Header("Cargaison Blindée (Déchargement au Sol en 2.5s)")]
        public bool isLandedOnGround = true;
        public float armorDeployDurationSeconds = 2.5f;
        public GameObject[] loadedArmorObjects; // Max 1 Tank + 2 Méchas
        public Transform cargoDropRearPoint;

        private bool isDeployingArmor = false;

        private void Start()
        {
            if (ventralGroundCamera != null) ventralGroundCamera.enabled = false;
            UpdateBaySignalLightVisual();
        }

        private void Update()
        {
            // Caméra ventrale fixe vers le sol uniquement tant que le pilote maintient la touche
            bool holdVentral = Input.GetKey(GameKeyBindings.VehicleVentralLandingCameraHold);
            if (ventralGroundCamera != null && cockpitCamera != null)
            {
                ventralGroundCamera.enabled = holdVentral;
                cockpitCamera.enabled = !holdVentral;
            }

            if (Input.GetKeyDown(GameKeyBindings.VehicleUnloadCargoOrBaySignal))
                HandlePilotCargoOrJumpSignal();
        }

        public void HandlePilotCargoOrJumpSignal()
        {
            if (isLandedOnGround)
            {
                if (!isDeployingArmor && HasLoadedArmor())
                    StartCoroutine(DeployArmorWithDelayCoroutine());
                return;
            }

            isBayOpenForJump = !isBayOpenForJump;
            UpdateBaySignalLightVisual();
        }

        private bool HasLoadedArmor()
        {
            if (loadedArmorObjects == null) return false;
            for (int i = 0; i != loadedArmorObjects.Length; i++)
                if (loadedArmorObjects[i] != null) return true;
            return false;
        }

        private IEnumerator DeployArmorWithDelayCoroutine()
        {
            isDeployingArmor = true;
            yield return new WaitForSeconds(armorDeployDurationSeconds);

            Vector3 basePos = cargoDropRearPoint != null ? cargoDropRearPoint.position : transform.position - transform.forward * 6f;
            for (int i = 0; i != loadedArmorObjects.Length; i++)
            {
                if (loadedArmorObjects[i] == null) continue;
                loadedArmorObjects[i].transform.position = basePos + transform.right * ((i - 1) * 3.5f);
                loadedArmorObjects[i].SetActive(true);
                loadedArmorObjects[i] = null;
            }
            isDeployingArmor = false;
        }

        private void UpdateBaySignalLightVisual()
        {
            if (baySignalLightRenderer != null)
                baySignalLightRenderer.material.color = isBayOpenForJump ? openGreenColor : closedRedColor;
            if (isBayOpenForJump && bayAlarmAudioSource != null && greenJumpSignalClip != null)
                bayAlarmAudioSource.PlayOneShot(greenJumpSignalClip);
        }

        // Le pilote va jusqu'au bout : seuls les Gunners vivants peuvent s'éjecter en urgence
        public bool CanCrewMemberEmergencyEject(bool isPilot, bool isGunnerAlive) => !isPilot && isGunnerAlive;
    }
}