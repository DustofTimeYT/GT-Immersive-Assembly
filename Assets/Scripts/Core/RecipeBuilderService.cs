using System;
using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Сервис доменной логики редактирования рецепта (RecipeDocument).
    /// Управляет установкой/удалением модулей, пересчётом координат клемм и прокладкой проводов.
    /// </summary>
    public class RecipeBuilderService
    {
        private readonly RecipeDocument _document;
        private readonly ComponentCatalog _catalog;
        private int _nextModuleCounter = 1;

        /// <summary>
        /// Создаёт сервис управления документом рецепта.
        /// </summary>
        public RecipeBuilderService(RecipeDocument document, ComponentCatalog catalog)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        }

        /// <summary>
        /// Сбрасывает документ к чистому состоянию с заданным шагом сетки (1 или 2 пикселя).
        /// </summary>
        public void ResetDocument(int gridStep)
        {
            _document.GridStep = (gridStep == 1) ? 1 : 2;
            _document.Modules.Clear();
            _document.Wires.Clear();
            _document.ResolvedPins.Clear();
            _nextModuleCounter = 1;
        }

        /// <summary>
        /// Изменяет базовые метаданные рецепта (ID рецепта, целевой блок и лист обшивки).
        /// </summary>
        public void UpdateMetadata(string recipeId, string resultMachineId, string casingItemId)
        {
            if (!string.IsNullOrWhiteSpace(recipeId)) _document.RecipeId = recipeId.Trim();
            if (!string.IsNullOrWhiteSpace(resultMachineId)) _document.ResultMachineId = resultMachineId.Trim();
            if (!string.IsNullOrWhiteSpace(casingItemId)) _document.CasingItemId = casingItemId.Trim();
        }

        /// <summary>
        /// Пытается установить компонент в указанную координату сетки (в пикселях 1..14).
        /// Возвращает true при успехе или false при выходе за границы / пересечении с другими узлами.
        /// </summary>
        public bool TryPlaceModule(ComponentDefinitionDto definition, Int3 posPx, Int3 sizePx, out string error)
        {
            error = string.Empty;
            if (definition == null)
            {
                error = "Компонент не выбран.";
                return false;
            }

            Int3 alignedSize = GridMath.AlignSizeToStep(sizePx, _document.GridStep);
            if (!GridMath.CanPlaceModule(posPx, alignedSize, _document.Modules))
            {
                error = "Невозможно разместить узел: выход за пределы стенок или пересечение.";
                return false;
            }

            string uid = $"mod_{_nextModuleCounter++}";
            var placed = new PlacedModuleDto
            {
                uid = uid,
                componentId = definition.componentId,
                pos = posPx,
                size = alignedSize
            };

            _document.Modules.Add(placed);
            RegisterModulePins(placed, definition);
            return true;
        }

        /// <summary>
        /// Удаляет установленный узел по его uid и автоматически зачищает все связанные с ним провода.
        /// </summary>
        public bool RemoveModule(string moduleUid)
        {
            int index = _document.Modules.FindIndex(m => m.uid == moduleUid);
            if (index < 0)
                return false;

            _document.Modules.RemoveAt(index);

            // Собираем ID всех пинов, принадлежавших удалённому модулю
            var orphanedPinIds = new HashSet<string>();
            foreach (var kvp in _document.ResolvedPins)
            {
                if (kvp.Value.OwnerModuleUid == moduleUid)
                    orphanedPinIds.Add(kvp.Key);
            }

            foreach (string pinId in orphanedPinIds)
                _document.ResolvedPins.Remove(pinId);

            // Удаляем все провода, которые использовали удалённые клеммы или стяжки
            _document.Wires.RemoveAll(w => w.pinChain.Exists(id => orphanedPinIds.Contains(id)));
            return true;
        }

        /// <summary>
        /// Фиксирует готовую трассу провода по цепочке ID клемм и стяжек.
        /// </summary>
        public bool TryAddWireRoute(IReadOnlyList<string> pinChain, string wireItemId, float sagPx, out string error)
        {
            error = string.Empty;
            if (pinChain == null || pinChain.Count < 2)
            {
                error = "Для прокладки провода нужно выбрать минимум 2 точки.";
                return false;
            }

            for (int i = 0; i < pinChain.Count; i++)
            {
                if (!_document.ResolvedPins.ContainsKey(pinChain[i]))
                {
                    error = $"Точка подключения '{pinChain[i]}' не найдена в схеме.";
                    return false;
                }
            }

            var route = new WireRouteDto
            {
                wireItemId = string.IsNullOrWhiteSpace(wireItemId) ? "gtceu:copper_single_wire" : wireItemId,
                pinChain = new List<string>(pinChain),
                sag = sagPx
            };

            _document.Wires.Add(route);
            return true;
        }

        /// <summary>
        /// Полностью перестраивает словарь абсолютных координат клемм (используется после загрузки JSON).
        /// </summary>
        public void RebuildAllResolvedPins()
        {
            _document.ResolvedPins.Clear();
            int maxId = 0;

            foreach (var mod in _document.Modules)
            {
                if (mod.uid != null && mod.uid.StartsWith("mod_") && int.TryParse(mod.uid.Substring(4), out int num))
                {
                    if (num > maxId) maxId = num;
                }

                var def = _catalog.FindById(mod.componentId);
                if (def != null)
                {
                    RegisterModulePins(mod, def);
                }
            }

            _nextModuleCounter = maxId + 1;
        }

        private void RegisterModulePins(PlacedModuleDto placed, ComponentDefinitionDto definition)
        {
            if (definition.pins == null) return;

            for (int i = 0; i < definition.pins.Count; i++)
            {
                var pin = definition.pins[i];
                string globalPinId = $"{placed.uid}:{pin.id}";

                // Переводим относительное смещение пина (0..1 от размера узла) в абсолютные пиксели блока
                var worldPx = new Float3(
                    placed.pos.x + pin.localOffset.x * placed.size.x,
                    placed.pos.y + pin.localOffset.y * placed.size.y,
                    placed.pos.z + pin.localOffset.z * placed.size.z
                );

                _document.ResolvedPins[globalPinId] = new ResolvedPinInfo
                {
                    PinId = globalPinId,
                    OwnerModuleUid = placed.uid,
                    BlockPositionPx = worldPx,
                    IsClip = pin.isClip
                };
            }
        }
    }
}

