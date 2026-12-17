using UnityEngine;
using UnityEngine.InputSystem;
using ImmersiveAssembly.Core;
using ImmersiveAssembly.App;

namespace ImmersiveAssembly.Unity
{
    /// <summary>
    /// Компонент обработки прицеливания и кликов по 3D-сетке монтажного блока.
    /// Использует UnityEngine.InputSystem и передаёт команды в RecipeEditorFacade.
    /// </summary>
    public class GridRaycastInput : MonoBehaviour
    {
        [Header("Ссылки и настройки")]
        [SerializeField] private Camera _targetCamera;
        [SerializeField] private float _uiPanelWidthPx = 335f;

        private RecipeEditorFacade _facade;
        private AssemblyViewportView _viewport;
        private const float PxToMeters = 1f / 16f;

        /// <summary>
        /// Привязывает контроллер ввода к фасаду редактора и вьюпорту.
        /// </summary>
        public void Initialize(RecipeEditorFacade facade, AssemblyViewportView viewport)
        {
            _facade = facade;
            _viewport = viewport;
            if (_targetCamera == null)
                _targetCamera = Camera.main;
        }

        private void Update()
        {
            if (_facade == null || _viewport == null || _targetCamera == null)
                return;

            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            Vector2 screenPos = mouse.position.ReadValue();

            // Игнорируем курсор, если он находится над левой панелью HUD
            if (GUIUtility.hotControl != 0 || screenPos.x < _uiPanelWidthPx)
            {
                _viewport.HideGhost();
                return;
            }

            Ray ray = _targetCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 25f))
            {
                _viewport.HideGhost();
                return;
            }

            bool leftClicked = mouse.leftButton.wasPressedThisFrame;
            EditorToolMode mode = _facade.Session.ActiveTool;

            if (mode == EditorToolMode.PlaceModule)
            {
                HandlePlaceMode(hit, leftClicked);
            }
            else if (mode == EditorToolMode.WireTool)
            {
                _viewport.HideGhost();
                if (leftClicked)
                    HandleWireClick(hit.collider.gameObject);
            }
            else if (mode == EditorToolMode.DeleteModule)
            {
                _viewport.HideGhost();
                if (leftClicked)
                    HandleDeleteClick(hit.collider.gameObject);
            }
        }

        private void HandlePlaceMode(RaycastHit hit, bool clicked)
        {
            // Смещаем точку попадания чуть вдоль нормали грани, чтобы попасть в соседнюю свободную ячейку
            Vector3 offsetWorld = hit.point + hit.normal * (0.05f * PxToMeters);
            var pointPx = new Float3(
                offsetWorld.x / PxToMeters,
                offsetWorld.y / PxToMeters,
                offsetWorld.z / PxToMeters
            );

            Int3 snappedPos = GridMath.SnapToGrid(pointPx, _facade.Document.GridStep);
            Int3 size = _facade.Session.CurrentModuleSize;
            bool isValid = GridMath.CanPlaceModule(snappedPos, size, _facade.Document.Modules);

            _viewport.UpdateGhost(snappedPos, size, isValid);

            if (clicked && isValid)
            {
                _facade.PlaceSelectedComponentAt(snappedPos);
            }
        }

        private void HandleWireClick(GameObject hitObject)
        {
            if (_viewport.TryGetPinId(hitObject, out string globalPinId))
            {
                _facade.AppendWirePin(globalPinId);
            }
        }

        private void HandleDeleteClick(GameObject hitObject)
        {
            if (_viewport.TryGetModuleUid(hitObject, out string moduleUid))
            {
                _facade.RemoveModuleByUid(moduleUid);
            }
        }
    }
}
