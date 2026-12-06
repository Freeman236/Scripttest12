using UnityEngine;

namespace SamsaraShift.Demo
{
    public class FreeSpectatorCamera : MonoBehaviour
    {
        public float moveSpeed = 25f;
        public float fastMultiplier = 2.5f;
        public float lookSensitivity = 2.5f;

        private float _yaw;
        private float _pitch;

        private void Start()
        {
            Vector3 angles = transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x;
        }

        private void Update()
        {
            if (Input.GetMouseButton(1))
            {
                _yaw += Input.GetAxis("Mouse X") * lookSensitivity;
                _pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
                _pitch = Mathf.Clamp(_pitch, -89f, 89f);
                transform.eulerAngles = new Vector3(_pitch, _yaw, 0f);
            }

            float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? fastMultiplier : 1f);
            Vector3 dir = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
            if (Input.GetKey(KeyCode.E)) dir.y += 1f;
            if (Input.GetKey(KeyCode.Q)) dir.y -= 1f;

            transform.position += transform.TransformDirection(dir) * speed * Time.deltaTime;
        }
    }
}