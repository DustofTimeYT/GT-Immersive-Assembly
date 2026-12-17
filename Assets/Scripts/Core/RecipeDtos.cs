using System;
using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Описание одного визуального параллелепипеда (кубоида) внутри составного компонента.
    /// Соответствует формату элементов Blockbench (стиль Clean Industrial Blocky).
    /// </summary>
    [Serializable]
    public class PartPrimitiveDto
    {
        /// <summary>
        /// Смещение нижнего ближнего угла примитива относительно начала координат узла (в пикселях).
        /// </summary>
        public Float3 offset;

        /// <summary>
        /// Размеры примитива по осям X, Y, Z (в пикселях).
        /// </summary>
        public Float3 size;

        /// <summary>
        /// Углы поворота примитива в градусах (в стиле Blockbench, обычно кратно 22.5 по одной оси).
        /// </summary>
        public Float3 rotationEuler;

        /// <summary>
        /// Базовый цвет примитива для отображения в редакторе и прототипе.
        /// </summary>
        public ColorRgba color;
    }

    /// <summary>
    /// Описание точки подключения провода (клеммы или промежуточной кабельной стяжки) на компоненте.
    /// </summary>
    [Serializable]
    public class PinDto
    {
        /// <summary>
        /// Локальный идентификатор пина внутри компонента (например, "power_in" или "clip_top").
        /// </summary>
        public string id;

        /// <summary>
        /// Смещение точки подключения относительно угла компонента (в пикселях).
        /// </summary>
        public Float3 localOffset;

        /// <summary>
        /// Флаг типа: true — промежуточная направляющая стяжка, false — конечная электрическая клемма.
        /// </summary>
        public bool isClip;
    }

    /// <summary>
    /// Шаблон компонента из библиотеки деталей (мотор, шестерня, ЭЛТ-лампа, плата и т.д.).
    /// </summary>
    [Serializable]
    public class ComponentDefinitionDto
    {
        /// <summary>
        /// ID или тег предмета в Minecraft, который требуется для установки узла (например, "#forge:gears/steel").
        /// </summary>
        public string componentId;

        /// <summary>
        /// Отображаемое название компонента в интерфейсе редактора.
        /// </summary>
        public string displayName;

        /// <summary>
        /// Тег инструмента, который должен быть в левой руке (Off-hand) для закрепления узла при установке.
        /// </summary>
        public string offhandToolTag;

        /// <summary>
        /// Габариты компонента по умолчанию (в пикселях 1..14).
        /// </summary>
        public Int3 defaultSize;

        /// <summary>
        /// Разрешено ли изменять габариты этого компонента в редакторе (например, для валов или шин).
        /// </summary>
        public bool allowResize;

        /// <summary>
        /// Список ID модов, необходимых для загрузки этого компонента в игре (пустой = доступен всегда).
        /// </summary>
        public List<string> requiredMods = new List<string>();

        /// <summary>
        /// Набор кубоидов, формирующих 3D-модель компонента.
        /// </summary>
        public List<PartPrimitiveDto> parts = new List<PartPrimitiveDto>();

        /// <summary>
        /// Встроенные на компоненте клеммы и стяжки для проводов.
        /// </summary>
        public List<PinDto> pins = new List<PinDto>();
    }

    /// <summary>
    /// Конкретный экземпляр компонента, размещённый внутри рецепта сборки.
    /// </summary>
    [Serializable]
    public class PlacedModuleDto
    {
        /// <summary>
        /// Уникальный идентификатор экземпляра в рамках данного рецепта (например, "mod_1").
        /// </summary>
        public string uid;

        /// <summary>
        /// Ссылка на componentId из каталога деталей.
        /// </summary>
        public string componentId;

        /// <summary>
        /// Координата нижнего левого ближнего угла узла внутри камеры корпуса (1..14 px).
        /// </summary>
        public Int3 pos;

        /// <summary>
        /// Фактические габариты установленного узла (в пикселях).
        /// </summary>
        public Int3 size;
    }

    /// <summary>
    /// Описание одного провисающего провода (катенарной кривой), соединяющего цепочку клемм и стяжек.
    /// </summary>
    [Serializable]
    public class WireRouteDto
    {
        /// <summary>
        /// ID или тег предмета провода (например, "gtceu:copper_single_wire").
        /// </summary>
        public string wireItemId;

        /// <summary>
        /// Упорядоченный список глобальных ID пинов, через которые проходит трасса провода.
        /// </summary>
        public List<string> pinChain = new List<string>();

        /// <summary>
        /// Величина вертикального провисания дуги провода (в пикселях).
        /// </summary>
        public float sag;
    }

    /// <summary>
    /// Корневой объект JSON-файла рецепта сборки машины (единый контракт для редактора и Java-мода).
    /// </summary>
    [Serializable]
    public class AssemblyRecipeDto
    {
        /// <summary>
        /// Уникальный идентификатор рецепта (например, "immersive_assembly:macerator_lv").
        /// </summary>
        public string recipeId;

        /// <summary>
        /// ID блока результата, который заспавнится после установки лицевой панели.
        /// </summary>
        public string resultMachineId;

        /// <summary>
        /// Шаг монтажной сетки: 2 для сетки 8x8x8 (шаг 2 px), 1 для сетки 16x16x16 (шаг 1 px).
        /// </summary>
        public int gridStep;

        /// <summary>
        /// ID или тег металлического листа обшивки (дно и 4 боковые стенки).
        /// </summary>
        public string casingItemId;

        /// <summary>
        /// Список ID модов, необходимых для активации рецепта в игре.
        /// </summary>
        public List<string> requiredMods = new List<string>();

        /// <summary>
        /// Список всех установленных внутри корпуса модулей.
        /// </summary>
        public List<PlacedModuleDto> modules = new List<PlacedModuleDto>();

        /// <summary>
        /// Список всех проложенных внутри корпуса проводов.
        /// </summary>
        public List<WireRouteDto> wires = new List<WireRouteDto>();
    }
}
