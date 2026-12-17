using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Чистая живая модель редактируемого рецепта в памяти.
    /// Не содержит валидации и логики ввода — управляется исключительно через сервисы домена.
    /// </summary>
    public class RecipeDocument
    {
        /// <summary>
        /// Уникальный идентификатор рецепта (например, "immersive_assembly:macerator_lv").
        /// </summary>
        public string RecipeId { get; set; } = "immersive_assembly:new_machine";

        /// <summary>
        /// Строковый ID итогового блока, в который превратится стапель после закрытия панели.
        /// </summary>
        public string ResultMachineId { get; set; } = "gtceu:lv_macerator";

        /// <summary>
        /// Шаг монтажной сетки в пикселях: 2 для сетки 8x8x8 (механика), 1 для сетки 16x16x16 (электроника).
        /// </summary>
        public int GridStep { get; set; } = 2;

        /// <summary>
        /// ID или тег предмета листа обшивки (используется для дна и 4 боковых стенок).
        /// </summary>
        public string CasingItemId { get; set; } = "#forge:plates/steel";

        /// <summary>
        /// Список модов, обязательных для активации этого рецепта в игре (пустой список = доступен всегда).
        /// </summary>
        public List<string> RequiredMods { get; } = new List<string>();

        /// <summary>
        /// Список всех установленных внутри корпуса модулей.
        /// </summary>
        public List<PlacedModuleDto> Modules { get; } = new List<PlacedModuleDto>();

        /// <summary>
        /// Список всех проложенных между клеммами и стяжками проводов.
        /// </summary>
        public List<WireRouteDto> Wires { get; } = new List<WireRouteDto>();

        /// <summary>
        /// Индекс всех активных точек подключения (клемм и стяжек) в абсолютных координатах блока (0..16 px).
        /// Ключ — уникальный ID пина (например, "mod_1_pin_0").
        /// </summary>
        public Dictionary<string, ResolvedPinInfo> ResolvedPins { get; } = new Dictionary<string, ResolvedPinInfo>();
    }

    /// <summary>
    /// Вспомогательная структура с вычисленной абсолютной позицией клеммы/стяжки внутри блока.
    /// </summary>
    public class ResolvedPinInfo
    {
        /// <summary>
        /// Уникальный идентификатор точки подключения.
        /// </summary>
        public string PinId { get; set; }

        /// <summary>
        /// Уникальный идентификатор модуля, которому принадлежит эта точка.
        /// </summary>
        public string OwnerModuleUid { get; set; }

        /// <summary>
        /// Абсолютная координата точки в пространстве блока (0..16 пикселей).
        /// </summary>
        public Float3 BlockPositionPx { get; set; }

        /// <summary>
        /// Флаг типа точки: true — промежуточная стяжка (клипса), false — конечная клемма.
        /// </summary>
        public bool IsClip { get; set; }
    }
}
