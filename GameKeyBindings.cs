using UnityEngine;

namespace SamsaraShift.Core
{
    public static class GameKeyBindings
    {
        // Déplacement & Posture Infanterie
        public static KeyCode MoveForward = KeyCode.Z;
        public static KeyCode MoveBackward = KeyCode.S;
        public static KeyCode MoveLeft = KeyCode.Q;
        public static KeyCode MoveRight = KeyCode.D;
        public static KeyCode Sprint = KeyCode.LeftShift;
        public static KeyCode Crouch = KeyCode.C;
        public static KeyCode Jump = KeyCode.Space;

        // Combat, Jumelles, Grenade & Ping Tactique
        public static KeyCode PrimaryFire = KeyCode.Mouse0;
        public static KeyCode AimOrBinocularsZoom = KeyCode.Mouse1;
        public static KeyCode Reload = KeyCode.R;
        public static KeyCode ThrowGrenade = KeyCode.G;
        public static KeyCode TacticalPing = KeyCode.T;
        public static KeyCode SwitchFireMode = KeyCode.B;

        // Interactions Contextuelles :
        // E court = Entrer véhicule / Parachute | E maintenu = Traîner corps/blessé | F = Soigner/Stabiliser
        public static KeyCode InteractBoardOrParachute = KeyCode.E;
        public static KeyCode DragBodyHoldKey = KeyCode.E;
        public static KeyCode HealOrStabilize = KeyCode.F;

        // Commandement, Véhicules & Éjection d'urgence
        public static KeyCode ToggleCommandPadOrWrist = KeyCode.Tab;
        public static KeyCode VehicleTurboBoost = KeyCode.LeftShift;
        public static KeyCode EmergencyEject = KeyCode.X;
        public static KeyCode ToggleSpectatorFreeCam = KeyCode.V;
		public static KeyCode VehicleVentralLandingCameraHold = KeyCode.C;
		// déchargement véhicule lourd ou évac urgence
		public static KeyCode VehicleUnloadCargoOrBaySignal = KeyCode.U;

        // Changement d'arme via Molette Souris (Input.mouseScrollDelta.y != 0)
        public static bool UseMouseWheelWeaponSwitch = true;

        public static void LoadCustomBindings()
        {
            MoveForward = LoadKey("KB_Forward", KeyCode.Z);
            MoveBackward = LoadKey("KB_Backward", KeyCode.S);
            MoveLeft = LoadKey("KB_Left", KeyCode.Q);
            MoveRight = LoadKey("KB_Right", KeyCode.D);
            Sprint = LoadKey("KB_Sprint", KeyCode.LeftShift);
            Crouch = LoadKey("KB_Crouch", KeyCode.C);
            Jump = LoadKey("KB_Jump", KeyCode.Space);
            PrimaryFire = LoadKey("KB_Fire", KeyCode.Mouse0);
            AimOrBinocularsZoom = LoadKey("KB_Zoom", KeyCode.Mouse1);
            Reload = LoadKey("KB_Reload", KeyCode.R);
            ThrowGrenade = LoadKey("KB_Grenade", KeyCode.G);
            TacticalPing = LoadKey("KB_Ping", KeyCode.T);
            InteractBoardOrParachute = LoadKey("KB_Interact", KeyCode.E);
            DragBodyHoldKey = InteractBoardOrParachute;
            HealOrStabilize = LoadKey("KB_Heal", KeyCode.F);
            ToggleCommandPadOrWrist = LoadKey("KB_Pad", KeyCode.Tab);
            EmergencyEject = LoadKey("KB_Eject", KeyCode.X);
			VehicleUnloadCargoOrBaySignal = LoadKey("KB_UnloadCargo", KeyCode.U);
        }

        public static void SaveBinding(string prefKey, KeyCode newKey)
        {
            PlayerPrefs.SetInt(prefKey, (int)newKey);
            PlayerPrefs.Save();
            LoadCustomBindings();
        }

        private static KeyCode LoadKey(string prefKey, KeyCode fallback) =>
            PlayerPrefs.HasKey(prefKey) ? (KeyCode)PlayerPrefs.GetInt(prefKey) : fallback;
    }
}