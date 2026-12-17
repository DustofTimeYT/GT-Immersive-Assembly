using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Реестр шаблонов компонентов, доступных для сборки машин.
    /// Хранит описания составных примитивов (Clean Industrial Blocky) и встроенных клемм.
    /// </summary>
    public class ComponentCatalog
    {
        private readonly List<ComponentDefinitionDto> _definitions = new List<ComponentDefinitionDto>();
        private readonly Dictionary<string, ComponentDefinitionDto> _byId = new Dictionary<string, ComponentDefinitionDto>();

        /// <summary>
        /// Возвращает упорядоченный список всех зарегистрированных компонентов для отображения в UI.
        /// </summary>
        public IReadOnlyList<ComponentDefinitionDto> All => _definitions;

        /// <summary>
        /// Регистрирует новый шаблон компонента в каталоге (или обновляет существующий по componentId).
        /// </summary>
        public void Register(ComponentDefinitionDto definition)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.componentId))
                return;

            if (_byId.ContainsKey(definition.componentId))
            {
                int idx = _definitions.FindIndex(d => d.componentId == definition.componentId);
                if (idx >= 0) _definitions[idx] = definition;
            }
            else
            {
                _definitions.Add(definition);
            }

            _byId[definition.componentId] = definition;
        }

        /// <summary>
        /// Ищет описание компонента по его строковому идентификатору или тегу.
        /// </summary>
        public ComponentDefinitionDto FindById(string componentId)
        {
            if (string.IsNullOrEmpty(componentId))
                return null;

            _byId.TryGetValue(componentId, out var def);
            return def;
        }

        /// <summary>
        /// Заполняет каталог базовой стартовой палитрой индустриальных узлов для прототипирования.
        /// </summary>
        public void LoadDefaultIndustrialPalette()
        {
            _definitions.Clear();
            _byId.Clear();

            // 1. Приводной вал (параметрический по длине)
            Register(new ComponentDefinitionDto
            {
                componentId = "#forge:rods/steel",
                displayName = "Приводной вал",
                offhandToolTag = "#forge:tools/wrenches",
                defaultSize = new Int3(2, 2, 8),
                allowResize = true,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0, 0, 0), size = new Float3(1, 1, 1), color = new ColorRgba(0.62f, 0.65f, 0.70f) }
                }
            });

            // 2. Шестерня (составная: обод + ступица)
            Register(new ComponentDefinitionDto
            {
                componentId = "#forge:gears/steel",
                displayName = "Зубчатая шестерня",
                offhandToolTag = "#forge:tools/wrenches",
                defaultSize = new Int3(4, 4, 2),
                allowResize = true,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0.05f, 0.05f, 0.1f), size = new Float3(0.9f, 0.9f, 0.8f), color = new ColorRgba(0.45f, 0.48f, 0.54f) },
                    new PartPrimitiveDto { offset = new Float3(0.3f, 0.3f, 0f), size = new Float3(0.4f, 0.4f, 1f), color = new ColorRgba(0.75f, 0.77f, 0.80f) }
                }
            });

            // 3. Электромотор (составной: статор + вал + клеммная коробка сверху)
            Register(new ComponentDefinitionDto
            {
                componentId = "gtceu:lv_electric_motor",
                displayName = "Электромотор",
                offhandToolTag = "#forge:tools/wrenches",
                defaultSize = new Int3(4, 4, 6),
                allowResize = true,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0f, 0f, 0.15f), size = new Float3(1f, 0.9f, 0.7f), color = new ColorRgba(0.24f, 0.46f, 0.78f) },
                    new PartPrimitiveDto { offset = new Float3(0.35f, 0.3f, 0f), size = new Float3(0.3f, 0.3f, 1f), color = new ColorRgba(0.75f, 0.78f, 0.82f) },
                    new PartPrimitiveDto { offset = new Float3(0.3f, 0.9f, 0.35f), size = new Float3(0.4f, 0.1f, 0.3f), color = new ColorRgba(0.85f, 0.45f, 0.15f) }
                },
                pins =
                {
                    new PinDto { id = "power_in", localOffset = new Float3(0.5f, 1.0f, 0.5f), isClip = false }
                }
            });

            // 4. Трансформатор / Силовая катушка
            Register(new ComponentDefinitionDto
            {
                componentId = "gtceu:copper_coil_block",
                displayName = "Силовая катушка",
                offhandToolTag = "#forge:tools/wrenches",
                defaultSize = new Int3(4, 6, 4),
                allowResize = true,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0.15f, 0f, 0.15f), size = new Float3(0.7f, 1f, 0.7f), color = new ColorRgba(0.35f, 0.37f, 0.40f) },
                    new PartPrimitiveDto { offset = new Float3(0.05f, 0.15f, 0.05f), size = new Float3(0.9f, 0.7f, 0.9f), color = new ColorRgba(0.82f, 0.42f, 0.18f) }
                },
                pins =
                {
                    new PinDto { id = "coil_top", localOffset = new Float3(0.5f, 1.0f, 0.5f), isClip = false }
                }
            });

            // 5. Вакуумная ЭЛТ-лампа (пайка)
            Register(new ComponentDefinitionDto
            {
                componentId = "gtceu:vacuum_tube",
                displayName = "ЭЛТ-лампа",
                offhandToolTag = "#forge:tools/soldering_irons",
                defaultSize = new Int3(2, 4, 2),
                allowResize = false,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0.1f, 0f, 0.1f), size = new Float3(0.8f, 0.25f, 0.8f), color = new ColorRgba(0.25f, 0.25f, 0.28f) },
                    new PartPrimitiveDto { offset = new Float3(0.15f, 0.25f, 0.15f), size = new Float3(0.7f, 0.75f, 0.7f), color = new ColorRgba(0.35f, 0.82f, 0.92f) }
                },
                pins =
                {
                    new PinDto { id = "anode", localOffset = new Float3(0.5f, 1.0f, 0.5f), isClip = false }
                }
            });

            // 6. Печатная плата управления (отвёртка)
            Register(new ComponentDefinitionDto
            {
                componentId = "gtceu:basic_electronic_circuit",
                displayName = "Печатная плата",
                offhandToolTag = "#forge:tools/screwdrivers",
                defaultSize = new Int3(6, 2, 6),
                allowResize = true,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0f, 0f, 0f), size = new Float3(1f, 0.5f, 1f), color = new ColorRgba(0.12f, 0.55f, 0.24f) },
                    new PartPrimitiveDto { offset = new Float3(0.25f, 0.5f, 0.25f), size = new Float3(0.5f, 0.5f, 0.5f), color = new ColorRgba(0.18f, 0.18f, 0.20f) }
                },
                pins =
                {
                    new PinDto { id = "bus_a", localOffset = new Float3(0.2f, 0.6f, 0.5f), isClip = false },
                    new PinDto { id = "bus_b", localOffset = new Float3(0.8f, 0.6f, 0.5f), isClip = false }
                }
            });

            // 7. Кабельная стяжка (изолятор для трассировки проводов)
            Register(new ComponentDefinitionDto
            {
                componentId = "gtceu:rubber_ring",
                displayName = "Кабельная стяжка",
                offhandToolTag = "#forge:tools/wire_cutters",
                defaultSize = new Int3(1, 1, 1),
                allowResize = false,
                parts =
                {
                    new PartPrimitiveDto { offset = new Float3(0.2f, 0f, 0.2f), size = new Float3(0.6f, 0.8f, 0.6f), color = new ColorRgba(0.15f, 0.85f, 0.90f) }
                },
                pins =
                {
                    new PinDto { id = "clip", localOffset = new Float3(0.5f, 0.8f, 0.5f), isClip = true }
                }
            });
        }
    }
}

