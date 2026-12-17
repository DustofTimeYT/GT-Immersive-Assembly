using System.IO;
using UnityEngine;
using ImmersiveAssembly.Core;
using ImmersiveAssembly.App;

namespace ImmersiveAssembly.Unity
{
    /// <summary>
    /// Точка входа (Composition Root) 3D-редактора рецептов в сцене Unity.
    /// Создаёт и связывает все зависимости ядра, инициализирует единый фасад и передаёт его в View-компоненты.
    /// </summary>
    public class EditorBootstrapper : MonoBehaviour
    {
        [Header("Ссылки на View-компоненты сцены")]
        [SerializeField] private AssemblyViewportView _viewportView;
        [SerializeField] private GridRaycastInput _raycastInput;
        [SerializeField] private EditorHudView _hudView;

        [Header("Настройки хранилища")]
        [SerializeField] private string _recipesSubfolder = "ExportedRecipes";

        /// <summary>
        /// Активный экземпляр фасада редактора.
        /// </summary>
        public RecipeEditorFacade Facade { get; private set; }

        private void Awake()
        {
            // 1. Инициализация моделей данных и каталога
            var session = new EditorSessionData();
            var document = new RecipeDocument();
            var catalog = new ComponentCatalog();
            catalog.LoadDefaultIndustrialPalette();

            // 2. Инициализация сервисов доменной логики и файлового хранилища
            var sessionController = new SessionController(session);
            var builderService = new RecipeBuilderService(document, catalog);
            string exportDirectory = Path.Combine(Application.dataPath, _recipesSubfolder);
            var storage = new JsonRecipeStorage(exportDirectory);

            // 3. Сборка единого фасада
            Facade = new RecipeEditorFacade(
                session,
                document,
                catalog,
                sessionController,
                builderService,
                storage
            );

            // 4. Инициализация стартового состояния и привязка View-слоя
            Facade.SelectCatalogIndex(0);

            if (_viewportView != null) _viewportView.Initialize(Facade);
            if (_raycastInput != null) _raycastInput.Initialize(Facade, _viewportView);
            if (_hudView != null) _hudView.Initialize(Facade);
        }
    }
}
