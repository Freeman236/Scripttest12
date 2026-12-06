using System.Collections;
using UnityEngine;
using SamsaraShift.Survival;
using SamsaraShift.Command;

namespace SamsaraShift.Demo
{
    public class BattleSimulationBridge : MonoBehaviour
    {
        [Header("Références Modules")]
        public NightParasiteDirector parasiteDirector;
        public HighCommandAndMorningUpgrades highCommand;

        [Header("Cycle Jour / Nuit (10 min = 24h)")]
        public float dayNightCycleDuration = 600f;
        [Range(0f, 1f)] public float normalizedTime = 0.25f;
        public bool isNight;

        [Header("Balistique Visuelle (Traçantes)")]
        public Material tracerMaterial;

        private bool _lastNightState;

        private void Update()
        {
            normalizedTime = (normalizedTime + Time.deltaTime / Mathf.Max(10f, dayNightCycleDuration)) % 1f;
            isNight = normalizedTime >= 0.70f || normalizedTime < 0.20f;

            if (parasiteDirector != null) parasiteDirector.isNightTime = isNight;
            if (_lastNightState && !isNight && highCommand != null)
                highCommand.ApplyMorningArmyUpgrade(ArmyUpgradeChoice.InfantryTier);

            _lastNightState = isNight;
        }

        private void OnGUI()
        {
            float totalHours = normalizedTime * 24f;
            int hours = Mathf.FloorToInt(totalHours);
            int minutes = Mathf.FloorToInt((totalHours - hours) * 60f);

            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.fontSize = 20;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = isNight ? new Color(0.5f, 0.8f, 1f) : new Color(1f, 0.92f, 0.35f);

            string phase = isNight ? "NUIT (Repli & Vers)" : "JOUR (Patrouilles)";
            GUI.Box(new Rect(20, 20, 380, 45), $"Heure : {hours:00}h{minutes:00} | {phase}", style);
        }

        public void SpawnVisualTracer(Vector3 start, Vector3 end, Color tracerColor, float width = 0.06f)
        {
            GameObject lineObj = new GameObject("TracerFX");
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.positionCount = 2; lr.SetPosition(0, start); lr.SetPosition(1, end);
            lr.startWidth = width; lr.endWidth = width * 0.5f;
            lr.material = tracerMaterial != null ? tracerMaterial : new Material(Shader.Find("Sprites/Default"));
            lr.startColor = tracerColor; lr.endColor = tracerColor;
            StartCoroutine(FadeTracer(lineObj, 0.09f));
        }

        private IEnumerator FadeTracer(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (obj != null) Destroy(obj);
        }
    }
}