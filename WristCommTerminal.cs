using UnityEngine;
using SamsaraShift.Gameplay.Missions;

namespace SamsaraShift.Gameplay.UI
{
    public class WristCommTerminal : MonoBehaviour
    {
        [Header("Identité Escouade du Joueur")]
        public int playerSquadId = 0;

        [Header("Commandes & Audio du Comm de Poignet")]
        public KeyCode toggleCommKey = KeyCode.Tab;
        public AudioSource commAudioSource;
        public AudioClip incomingMissionBeep;
        public float waypointReachedDistance = 8f;

        [Header("Couleurs des Pointeurs Synchronisés")]
        public Color directStepCyanColor = new Color(0f, 0.90f, 1f, 1f);
        public Color finalTargetAmberColor = new Color(1f, 0.70f, 0f, 1f);

        private bool _isTerminalOpen = false;
        private bool _hasUnreadAlert = false;
        private ActiveSquadMission _lastKnownMission;
        private Camera _mainCam;

        private void Start()
        {
            _mainCam = Camera.main;
        }

        private void Update()
        {
            if (_mainCam == null)
                _mainCam = Camera.main;

            if (Input.GetKeyDown(toggleCommKey))
            {
                _isTerminalOpen = !_isTerminalOpen;
                if (_isTerminalOpen)
                    _hasUnreadAlert = false;
            }

            if (MapMissionSystem.Instance == null) return;

            ActiveSquadMission current = MapMissionSystem.Instance.GetMissionForSquad(playerSquadId);
            if (current != null && current != _lastKnownMission)
            {
                _lastKnownMission = current;
                _hasUnreadAlert = true;
                PlayIncomingCommBeep();
            }

            // Validation automatique de l'étape directe (Cyan) quand le joueur arrive sur place
            if (current != null && current.CurrentDirectWaypoint != null)
            {
                float dist = Vector3.Distance(transform.position, current.CurrentDirectWaypoint.position);
                if (dist <= waypointReachedDistance)
                {
                    MapMissionSystem.Instance.AdvanceSquadWaypoint(current);
                    PlayIncomingCommBeep();
                }
            }
        }

        private void PlayIncomingCommBeep()
        {
            if (commAudioSource != null && incomingMissionBeep != null)
            {
                commAudioSource.PlayOneShot(incomingMissionBeep);
            }
        }

        private void OnGUI()
        {
            if (MapMissionSystem.Instance == null) return;
            ActiveSquadMission mission = MapMissionSystem.Instance.GetMissionForSquad(playerSquadId);
            if (mission == null) return;

            // 1. Pointeurs 3D dans la visière (Cyan = Étape directe, Ambre = Objectif final)
            if (_mainCam != null)
            {
                Transform directWp = mission.CurrentDirectWaypoint;
                Transform finalWp = mission.FinalDestinationWaypoint;

                if (directWp != null)
                    DrawWorldMarker(directWp.position + Vector3.up * 2.2f, "ÉTAPE", directStepCyanColor);

                if (finalWp != null && finalWp != directWp)
                    DrawWorldMarker(finalWp.position + Vector3.up * 3.0f, "FINAL", finalTargetAmberColor);
            }

            // 2. Notification discrète en haut à gauche si nouveau message radio
            if (_hasUnreadAlert && !_isTerminalOpen)
            {
                GUI.color = directStepCyanColor;
                GUI.Box(new Rect(20f, 20f, 330f, 34f), "[BIP RADIO] Nouvel ordre reçu — Appuyez sur [TAB]");
                GUI.color = Color.white;
            }

            // 3. Écran Holographique du Poignet (ouvert avec TAB)
            if (_isTerminalOpen)
            {
                DrawWristScreenPanel(mission);
            }
        }

        private void DrawWorldMarker(Vector3 worldPos, string label, Color markerColor)
        {
            Vector3 screenPos = _mainCam.WorldToScreenPoint(worldPos);
            if (screenPos.z <= 0f) return;

            float x = screenPos.x;
            float y = Screen.height - screenPos.y;
            float distMeters = Vector3.Distance(transform.position, worldPos);

            GUI.color = markerColor;
            GUI.Box(new Rect(x - 55f, y - 22f, 110f, 40f), label + "\n" + Mathf.RoundToInt(distMeters) + " m");
            GUI.color = Color.white;
        }

        private void DrawWristScreenPanel(ActiveSquadMission mission)
        {
            float w = 420f;
            float h = 230f;
            float x = 25f;
            float y = Screen.height - h - 25f;

            GUI.Box(new Rect(x, y, w, h), "=== TERMINAL TACTIQUE DE POIGNET ===");

            float remaining = Mathf.Max(0f, mission.expirationTime - Time.time);
            int mins = Mathf.FloorToInt(remaining / 60f);
            int secs = Mathf.FloorToInt(remaining % 60f);

            GUI.Label(new Rect(x + 15f, y + 30f, w - 30f, 22f),
                "Mission : " + mission.template.missionTitle + " (" + mission.template.category + ")");
            GUI.Label(new Rect(x + 15f, y + 52f, w - 30f, 22f),
                "Temps restant : " + mins.ToString("00") + ":" + secs.ToString("00"));
            GUI.Label(new Rect(x + 15f, y + 76f, w - 30f, 42f),
                mission.template.description);

            Transform directWp = mission.CurrentDirectWaypoint;
            if (directWp != null)
            {
                int dDist = Mathf.RoundToInt(Vector3.Distance(transform.position, directWp.position));
                GUI.color = directStepCyanColor;
                GUI.Label(new Rect(x + 15f, y + 128f, w - 30f, 24f),
                    "[CYAN] Étape en cours : " + directWp.name + " (" + dDist + " m)");
            }

            Transform finalWp = mission.FinalDestinationWaypoint;
            if (finalWp != null)
            {
                int fDist = Mathf.RoundToInt(Vector3.Distance(transform.position, finalWp.position));
                GUI.color = finalTargetAmberColor;
                GUI.Label(new Rect(x + 15f, y + 156f, w - 30f, 24f),
                    "[AMBRE] Objectif final : " + finalWp.name + " (" + fDist + " m)");
            }

            GUI.color = Color.white;
            GUI.Label(new Rect(x + 15f, y + 192f, w - 30f, 22f), "[TAB] Fermer le terminal");
        }
    }
}