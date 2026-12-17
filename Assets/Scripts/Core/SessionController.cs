using System;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Сервис управления состоянием рабочего сеанса (EditorSessionData).
    /// Инкапсулирует всю логику изменения режимов инструментов, среза слоёв и габаритов.
    /// </summary>
    public class SessionController
    {
        private readonly EditorSessionData _session;

        /// <summary>
        /// Создаёт контроллер сессии, привязанный к модели данных сеанса.
        /// </summary>
        public SessionController(EditorSessionData session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
        }

        /// <summary>
        /// Переключает активный инструмент и очищает незавершённую цепочку провода при выходе из WireTool.
        /// </summary>
        public void SetToolMode(EditorToolMode mode)
        {
            if (_session.ActiveTool == mode)
                return;

            _session.ActiveTool = mode;
            if (mode != EditorToolMode.WireTool && _session.PendingWirePinIds.Count > 0)
            {
                _session.PendingWirePinIds.Clear();
            }

            _session.StatusMessage = $"Выбран инструмент: {mode}";
        }

        /// <summary>
        /// Выбирает компонент из каталога и подстраивает стартовые габариты под текущий шаг сетки.
        /// </summary>
        public void SelectCatalogComponent(int index, ComponentDefinitionDto component, int gridStep)
        {
            _session.SelectedCatalogIndex = index;
            if (component != null)
            {
                _session.CurrentModuleSize = GridMath.AlignSizeToStep(component.defaultSize, gridStep);
                _session.StatusMessage = $"Деталь: {component.displayName} (инструмент: {component.offhandToolTag})";
            }
        }

        /// <summary>
        /// Изменяет текущий габарит устанавливаемого узла с проверкой границ и шага сетки.
        /// </summary>
        public void SetModuleSize(Int3 desiredSize, int gridStep)
        {
            _session.CurrentModuleSize = GridMath.AlignSizeToStep(desiredSize, gridStep);
        }

        /// <summary>
        /// Устанавливает высоту горизонтального среза видимости (в диапазоне 1..16 пикселей).
        /// </summary>
        public void SetSliceY(int layerY)
        {
            int clamped = Math.Clamp(layerY, 1, GridMath.BlockResolutionPx);
            _session.SliceY = clamped;
        }

        /// <summary>
        /// Переключает видимость 4 боковых стенок и верхней крышки обшивки корпуса.
        /// </summary>
        public void SetShowSideWalls(bool visible)
        {
            _session.ShowSideWalls = visible;
        }

        /// <summary>
        /// Переключает видимость передней лицевой панели контроллера.
        /// </summary>
        public void SetShowFrontPanel(bool visible)
        {
            _session.ShowFrontPanel = visible;
        }

        /// <summary>
        /// Устанавливает величину провисания дуги для нового провода (в пикселях).
        /// </summary>
        public void SetWireSag(float sagPx)
        {
            _session.CurrentWireSag = Math.Clamp(sagPx, 0f, 4f);
        }

        /// <summary>
        /// Обновляет строку статуса и флаг несохранённых изменений.
        /// </summary>
        public void SetStatus(string message, bool? markDirty = null)
        {
            _session.StatusMessage = message;
            if (markDirty.HasValue)
            {
                _session.IsDirty = markDirty.Value;
            }
        }

        /// <summary>
        /// Сбрасывает временное состояние сессии при создании или загрузке нового рецепта.
        /// </summary>
        public void ResetForNewDocument(string statusMessage)
        {
            _session.PendingWirePinIds.Clear();
            _session.SliceY = GridMath.BlockResolutionPx;
            _session.ShowSideWalls = false;
            _session.ShowFrontPanel = false;
            _session.IsDirty = false;
            _session.StatusMessage = statusMessage;
        }
    }
}
