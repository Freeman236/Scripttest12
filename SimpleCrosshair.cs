using UnityEngine;

namespace SamsaraShift.UI
{
    public class SimpleCrosshair : MonoBehaviour
    {
        private void OnGUI()
        {
            float x = Screen.width * 0.5f;
            float y = Screen.height * 0.5f;
            GUI.Box(new Rect(x - 2f, y - 2f, 4f, 4f), GUIContent.none);
        }
    }
}