using UnityEngine;
using UnityEngine.InputSystem;

namespace ImmersiveAssembly.Unity
{
    /// <summary>
    /// Контроллер орбитальной камеры вокруг центра монтажного блока (0.5, 0.45, 0.5).
    /// Использует UnityEngine.InputSystem (Mouse.current) для вращения ПКМ и зума колесом мыши.
    /// </summary>
    public class OrbitCameraController : MonoBehaviour
    {
        [Header("Настройки вращения и зума")]
        [SerializeField] private Vector3 _pivotPoint = new Vector3(0.5f, 0.45f, 0.5f);
        [SerializeField] private float _rotationSpeed = 0.25f;
        [SerializeField] private float _zoomSpeed = 0.002f;
        [SerializeField] private float _minDistance = 0.9f;
        [SerializeField] private float _maxDistance = 5.0f;

        private float _yaw = 35f;
        private float _pitch = 30f;
        private float _distance = 2.2f;

        private void Start()
        {
            UpdateCameraTransform();
        }

        private void LateUpdate()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            bool changed = false;

            // Вращение камеры при удержании правой кнопки мыши
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _yaw += delta.x * _rotationSpeed;
                _pitch = Mathf.Clamp(_pitch - delta.y * _rotationSpeed, -80f, 85f);
                changed = true;
            }

            // Приближение и отдаление колесом мыши
            float scrollY = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scrollY) > 0.01f)
            {
                _distance = Mathf.Clamp(_distance - scrollY * _zoomSpeed, _minDistance, _maxDistance);
                changed = true;
            }

            if (changed)
            {
                UpdateCameraTransform();
            }
        }

        private void UpdateCameraTransform()
        {
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position = _pivotPoint + rotation * (Vector3.back * _distance);
            transform.LookAt(_pivotPoint);
        }
    }
}
