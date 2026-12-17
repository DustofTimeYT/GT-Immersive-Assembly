using System;
using ImmersiveAssembly.Core;

namespace ImmersiveAssembly.App
{
    /// <summary>
    /// Единый фасад редактора рецептов (Application Layer).
    /// Хранит ссылки на модели и сервисы ядра, маршрутизирует команды UI/Viewport и рассылает события обновления.
    /// Не содержит внутри себя бизнес-логики или вычислений.
    /// </summary>
    public class RecipeEditorFacade
    {
        /// <summary>
        /// Событие, вызываемое после любого изменения данных рецепта или состояния сессии.
        /// </summary>
        public event Action OnStateChanged;

        /// <summary>
        /// Ссылка на чистую модель текущего сеанса работы пользователя.
        /// </summary>
        public EditorSessionData Session { get; }

        /// <summary>
        /// Ссылка на живой редактируемый документ рецепта.
        /// </summary>
        public RecipeDocument Document { get; }

        /// <summary>
        /// Ссылка на каталог составных деталей.
        /// </summary>
        public ComponentCatalog Catalog { get; }

        private readonly SessionController _sessionController;
        private readonly RecipeBuilderService _builderService;
        private readonly JsonRecipeStorage _storage;

        /// <summary>
        /// Инициализирует фасад и связывает все зависимости ядра.
        /// </summary>
        public RecipeEditorFacade(
            EditorSessionData session,
            RecipeDocument document,
            ComponentCatalog catalog,
            SessionController sessionController,
            RecipeBuilderService builderService,
            JsonRecipeStorage storage)
        {
            Session = session ?? throw new ArgumentNullException(nameof(session));
            Document = document ?? throw new ArgumentNullException(nameof(document));
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _sessionController = sessionController ?? throw new ArgumentNullException(nameof(sessionController));
            _builderService = builderService ?? throw new ArgumentNullException(nameof(builderService));
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        /// <summary>
        /// Возвращает определение компонента, выбранного в данный момент в каталоге.
        /// </summary>
        public ComponentDefinitionDto GetSelectedComponent()
        {
            if (Session.SelectedCatalogIndex < 0 || Session.SelectedCatalogIndex >= Catalog.All.Count)
                return null;

            return Catalog.All[Session.SelectedCatalogIndex];
        }

        public void SelectTool(EditorToolMode mode)
        {
            _sessionController.SetToolMode(mode);
            NotifyChanged();
        }

        public void SelectCatalogIndex(int index)
        {
            if (index < 0 || index >= Catalog.All.Count) return;
            _sessionController.SelectCatalogComponent(index, Catalog.All[index], Document.GridStep);
            NotifyChanged();
        }

        public void ChangeModuleSize(Int3 newSize)
        {
            _sessionController.SetModuleSize(newSize, Document.GridStep);
            NotifyChanged();
        }

        public void ChangeSliceY(int layerY)
        {
            _sessionController.SetSliceY(layerY);
            NotifyChanged();
        }

        public void ToggleSideWalls(bool show)
        {
            _sessionController.SetShowSideWalls(show);
            NotifyChanged();
        }

        public void ToggleFrontPanel(bool show)
        {
            _sessionController.SetShowFrontPanel(show);
            NotifyChanged();
        }

        public void ChangeWireSag(float sagPx)
        {
            _sessionController.SetWireSag(sagPx);
            NotifyChanged();
        }

        public void UpdateRecipeMetadata(string recipeId, string resultMachineId, string casingItemId)
        {
            _builderService.UpdateMetadata(recipeId, resultMachineId, casingItemId);
            _sessionController.SetStatus("Метаданные рецепта обновлены.", markDirty: true);
            NotifyChanged();
        }

        public void PlaceSelectedComponentAt(Int3 posPx)
        {
            var component = GetSelectedComponent();
            if (_builderService.TryPlaceModule(component, posPx, Session.CurrentModuleSize, out string error))
            {
                _sessionController.SetStatus($"Установлен узел: {component.displayName} в {posPx}", markDirty: true);
            }
            else
            {
                _sessionController.SetStatus(error);
            }
            NotifyChanged();
        }

        public void RemoveModuleByUid(string uid)
        {
            if (_builderService.RemoveModule(uid))
            {
                _sessionController.SetStatus($"Узел {uid} удалён.", markDirty: true);
                NotifyChanged();
            }
        }

        public void AppendWirePin(string globalPinId)
        {
            if (string.IsNullOrEmpty(globalPinId)) return;
            if (Session.PendingWirePinIds.Count > 0 && Session.PendingWirePinIds[^1] == globalPinId) return;

            Session.PendingWirePinIds.Add(globalPinId);
            _sessionController.SetStatus($"Точка провода: {globalPinId} (всего: {Session.PendingWirePinIds.Count})");
            NotifyChanged();
        }

        public void CommitPendingWire()
        {
            if (_builderService.TryAddWireRoute(Session.PendingWirePinIds, Session.CurrentWireItemId, Session.CurrentWireSag, out string error))
            {
                Session.PendingWirePinIds.Clear();
                _sessionController.SetStatus("Трасса провода зафиксирована в рецепте.", markDirty: true);
            }
            else
            {
                _sessionController.SetStatus(error);
            }
            NotifyChanged();
        }

        public void ClearPendingWire()
        {
            Session.PendingWirePinIds.Clear();
            _sessionController.SetStatus("Текущая протяжка провода сброшена.");
            NotifyChanged();
        }

        public void CreateNewRecipe(int gridStep)
        {
            _builderService.ResetDocument(gridStep);
            _sessionController.ResetForNewDocument($"Создан чистый рецепт (шаг сетки: {Document.GridStep} px).");
            var selected = GetSelectedComponent();
            if (selected != null)
                _sessionController.SetModuleSize(selected.defaultSize, Document.GridStep);

            NotifyChanged();
        }

        public void SaveRecipeToDisk()
        {
            if (_storage.TrySave(Document, out string path, out string error))
                _sessionController.SetStatus($"Рецепт сохранён: {path}", markDirty: false);
            else
                _sessionController.SetStatus(error);

            NotifyChanged();
        }

        public void LoadRecipeFromDisk()
        {
            if (_storage.TryLoad(Document.RecipeId, Document, out string path, out string error))
            {
                _builderService.RebuildAllResolvedPins();
                _sessionController.ResetForNewDocument($"Загружен рецепт: {path}");
            }
            else
            {
                _sessionController.SetStatus(error);
            }
            NotifyChanged();
        }

        private void NotifyChanged() => OnStateChanged?.Invoke();
    }
}

