using System;
using System.Collections.Generic;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Чистый математический сервис пространственной сетки (16x16x16 пикселей).
    /// Отвечает за привязку координат к шагу (1 px или 2 px), проверку границ корпуса и коллизий AABB.
    /// </summary>
    public static class GridMath
    {
        /// <summary>
        /// Полный размер стандартного блока Minecraft в пикселях.
        /// </summary>
        public const int BlockResolutionPx = 16;

        /// <summary>
        /// Фиксированная толщина стенок обшивки корпуса в пикселях (дно, крышка и 4 стенки).
        /// </summary>
        public const int CasingThicknessPx = 1;

        /// <summary>
        /// Минимальная допустимая координата внутри рабочей камеры (после дна/стенки толщиной 1 px).
        /// </summary>
        public const int InnerMinPx = 1;

        /// <summary>
        /// Максимальная внешняя граница рабочей камеры в пикселях (16 - 1 = 15, полезный объём 1..14).
        /// </summary>
        public const int InnerMaxExclusivePx = 15;

        /// <summary>
        /// Округляет вещественную координату в пикселях (0..16) до ближайшей ячейки сетки с учётом шага.
        /// </summary>
        public static Int3 SnapToGrid(Float3 pointPx, int gridStep)
        {
            int step = Math.Max(1, gridStep);
            int gx = (int)Math.Floor(pointPx.x / step) * step;
            int gy = (int)Math.Floor(pointPx.y / step) * step;
            int gz = (int)Math.Floor(pointPx.z / step) * step;
            return new Int3(gx, gy, gz);
        }

        /// <summary>
        /// Выравнивает габарит узла по шагу сетки (например, в сетке 8x8x8 размеры кратны 2 пикселям).
        /// </summary>
        public static Int3 AlignSizeToStep(Int3 rawSize, int gridStep)
        {
            int step = Math.Max(1, gridStep);
            int sx = ClampAndSnapDimension(rawSize.x, step);
            int sy = ClampAndSnapDimension(rawSize.y, step);
            int sz = ClampAndSnapDimension(rawSize.z, step);
            return new Int3(sx, sy, sz);
        }

        /// <summary>
        /// Проверяет, помещается ли узел заданного размера в указанной позиции внутри камеры корпуса
        /// и не пересекается ли он с уже установленными модулями.
        /// </summary>
        public static bool CanPlaceModule(Int3 pos, Int3 size, IReadOnlyList<PlacedModuleDto> existingModules)
        {
            if (size.x <= 0 || size.y <= 0 || size.z <= 0)
                return false;

            if (!IsInsideInnerChamber(pos, size))
                return false;

            if (existingModules == null)
                return true;

            for (int i = 0; i < existingModules.Count; i++)
            {
                var other = existingModules[i];
                if (BoxesOverlap(pos, size, other.pos, other.size))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Проверяет, что параллелепипед целиком находится внутри рабочей полости (1..14 px по всем осям).
        /// </summary>
        public static bool IsInsideInnerChamber(Int3 pos, Int3 size)
        {
            if (pos.x < InnerMinPx || pos.y < InnerMinPx || pos.z < InnerMinPx)
                return false;

            if (pos.x + size.x > InnerMaxExclusivePx ||
                pos.y + size.y > InnerMaxExclusivePx ||
                pos.z + size.z > InnerMaxExclusivePx)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверяет пересечение двух целочисленных AABB-боксов (касание гранями пересечением не считается).
        /// </summary>
        public static bool BoxesOverlap(Int3 posA, Int3 sizeA, Int3 posB, Int3 sizeB)
        {
            bool overlapX = posA.x < posB.x + sizeB.x && posA.x + sizeA.x > posB.x;
            bool overlapY = posA.y < posB.y + sizeB.y && posA.y + sizeA.y > posB.y;
            bool overlapZ = posA.z < posB.z + sizeB.z && posA.z + sizeA.z > posB.z;
            return overlapX && overlapY && overlapZ;
        }

        private static int ClampAndSnapDimension(int value, int step)
        {
            int snapped = (value / step) * step;
            int maxInner = InnerMaxExclusivePx - InnerMinPx; // 14 px
            if (snapped < step) return step;
            if (snapped > maxInner) return (maxInner / step) * step;
            return snapped;
        }
    }
}
