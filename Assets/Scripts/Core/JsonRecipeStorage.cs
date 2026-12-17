using System;
using System.IO;
using UnityEngine;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Сервис сериализации рецепта в формат JSON и чтения/записи файлов на диск.
    /// Формирует чистый JSON-контракт, полностью совместимый с датапаками мода для Minecraft.
    /// </summary>
    public class JsonRecipeStorage
    {
        private readonly string _directoryPath;

        /// <summary>
        /// Инициализирует хранилище с указанием базовой папки для сохранения JSON-рецептов.
        /// </summary>
        public JsonRecipeStorage(string directoryPath)
        {
            _directoryPath = string.IsNullOrWhiteSpace(directoryPath)
                ? Application.dataPath
                : directoryPath;
        }

        /// <summary>
        /// Возвращает полный путь к JSON-файлу для указанного идентификатора рецепта.
        /// </summary>
        public string BuildFilePath(string recipeId)
        {
            string safeName = string.IsNullOrWhiteSpace(recipeId)
                ? "unnamed_recipe"
                : recipeId.Replace(":", "_").Replace("/", "_");

            return Path.Combine(_directoryPath, $"{safeName}.json");
        }

        /// <summary>
        /// Конвертирует живой документ рецепта в плоский DTO и записывает его в JSON-файл.
        /// </summary>
        public bool TrySave(RecipeDocument document, out string savedPath, out string error)
        {
            savedPath = string.Empty;
            error = string.Empty;

            if (document == null)
            {
                error = "Документ рецепта не инициализирован.";
                return false;
            }

            try
            {
                if (!Directory.Exists(_directoryPath))
                    Directory.CreateDirectory(_directoryPath);

                var dto = MapToDto(document);
                string jsonText = JsonUtility.ToJson(dto, true);

                savedPath = BuildFilePath(document.RecipeId);
                File.WriteAllText(savedPath, jsonText);
                return true;
            }
            catch (Exception ex)
            {
                error = $"Ошибка записи JSON: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Читает JSON-файл по ID рецепта и разворачивает его обратно в живой RecipeDocument.
        /// </summary>
        public bool TryLoad(string recipeId, RecipeDocument targetDocument, out string loadedPath, out string error)
        {
            loadedPath = BuildFilePath(recipeId);
            error = string.Empty;

            if (targetDocument == null)
            {
                error = "Целевой документ рецепта не инициализирован.";
                return false;
            }

            if (!File.Exists(loadedPath))
            {
                error = $"Файл рецепта не найден: {loadedPath}";
                return false;
            }

            try
            {
                string jsonText = File.ReadAllText(loadedPath);
                var dto = JsonUtility.FromJson<AssemblyRecipeDto>(jsonText);
                if (dto == null)
                {
                    error = "Не удалось распарсить структуру JSON.";
                    return false;
                }

                ApplyDtoToDocument(dto, targetDocument);
                return true;
            }
            catch (Exception ex)
            {
                error = $"Ошибка чтения JSON: {ex.Message}";
                return false;
            }
        }

        private static AssemblyRecipeDto MapToDto(RecipeDocument doc)
        {
            var dto = new AssemblyRecipeDto
            {
                recipeId = doc.RecipeId,
                resultMachineId = doc.ResultMachineId,
                gridStep = doc.GridStep,
                casingItemId = doc.CasingItemId
            };

            dto.requiredMods.AddRange(doc.RequiredMods);
            dto.modules.AddRange(doc.Modules);
            dto.wires.AddRange(doc.Wires);
            return dto;
        }

        private static void ApplyDtoToDocument(AssemblyRecipeDto dto, RecipeDocument doc)
        {
            doc.RecipeId = string.IsNullOrWhiteSpace(dto.recipeId) ? "immersive_assembly:loaded" : dto.recipeId;
            doc.ResultMachineId = string.IsNullOrWhiteSpace(dto.resultMachineId) ? "gtceu:lv_machine" : dto.resultMachineId;
            doc.GridStep = (dto.gridStep == 1) ? 1 : 2;
            doc.CasingItemId = string.IsNullOrWhiteSpace(dto.casingItemId) ? "#forge:plates/steel" : dto.casingItemId;

            doc.RequiredMods.Clear();
            if (dto.requiredMods != null) doc.RequiredMods.AddRange(dto.requiredMods);

            doc.Modules.Clear();
            if (dto.modules != null) doc.Modules.AddRange(dto.modules);

            doc.Wires.Clear();
            if (dto.wires != null) doc.Wires.AddRange(dto.wires);
        }
    }
}

