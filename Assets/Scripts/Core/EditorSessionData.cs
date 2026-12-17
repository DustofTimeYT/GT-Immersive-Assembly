using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Чистая модель состояния текущего рабочего сеанса редактора.
    /// Хранит исключительно временные параметры UI и вьюпорта, которые не сохраняются в JSON рецепта.
    /// </summary>
    public class EditorSessionData
    {
        /// <summary>
        /// Активный режим инструмента (установка узлов, прокладка провода, удаление).
        /// </summary>
        public EditorToolMode ActiveTool { get; set; } = EditorToolMode.PlaceModule;

        /// <summary>
        /// Индекс выбранного компонента в каталоге деталей.
        /// </summary>
        public int SelectedCatalogIndex { get; set; } = 0;

        /// <summary>
        /// Текущие габариты (X, Y, Z в пикселях 1..14) для устанавливаемого узла.
        /// </summary>
        public Int3 CurrentModuleSize { get; set; } = new Int3(4, 2, 4);

        /// <summary>
        /// Верхняя граница видимого среза по высоте Y (от 1 до 16 пикселей).
        /// Всё, что находится выше этого уровня, скрывается во вьюпорте для удобства осмотра.
        /// </summary>
        public int SliceY { get; set; } = 16;

        /// <summary>
        /// Отображать ли 4 боковых листа обшивки и верхнюю крышку корпуса (толщина 1 px).
        /// </summary>
        public bool ShowSideWalls { get; set; } = false;

        /// <summary>
        /// Отображать ли переднюю лицевую панель машины (финальный этап закрытия).
        /// </summary>
        public bool ShowFrontPanel { get; set; } = false;

        /// <summary>
        /// Временный список ID клемм и стяжек для провода, который протягивается в данный момент.
        /// </summary>
        public List<string> PendingWirePinIds { get; } = new List<string>();

        /// <summary>
        /// Коэффициент провисания (в пикселях) для нового создаваемого провода.
        /// </summary>
        public float CurrentWireSag { get; set; } = 0.6f;

        /// <summary>
        /// ID предмета провода, назначаемый по умолчанию новым трассам.
        /// </summary>
        public string CurrentWireItemId { get; set; } = "gtceu:copper_single_wire";

        /// <summary>
        /// Текстовое сообщение для строки состояния в интерфейсе редактора.
        /// </summary>
        public string StatusMessage { get; set; } = "Редактор готов к работе.";

        /// <summary>
        /// Флаг наличия несохранённых изменений в текущем рецепте.
        /// </summary>
        public bool IsDirty { get; set; } = false;
    }
}
