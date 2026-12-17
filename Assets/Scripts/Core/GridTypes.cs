using System;

namespace ImmersiveAssembly.Core
{
    /// <summary>
    /// Режимы работы активного инструмента в 3D-редакторе рецептов.
    /// </summary>
    public enum EditorToolMode
    {
        /// <summary>
        /// Установка выбранного компонента в монтажную сетку корпуса.
        /// </summary>
        PlaceModule,

        /// <summary>
        /// Последовательная прокладка провода по клеммам и кабельным стяжкам.
        /// </summary>
        WireTool,

        /// <summary>
        /// Удаление установленного узла и привязанных к нему проводов.
        /// </summary>
        DeleteModule
    }

    /// <summary>
    /// Движково-независимая целочисленная 3D-координата (в пикселях блока 0..16).
    /// Используется вместо UnityEngine.Vector3Int для 100% переносимости ядра в Java.
    /// </summary>
    [Serializable]
    public struct Int3 : IEquatable<Int3>
    {
        /// <summary>
        /// Координата по оси X (ширина блока, 0..16).
        /// </summary>
        public int x;

        /// <summary>
        /// Координата по оси Y (высота блока снизу вверх, 0..16).
        /// </summary>
        public int y;

        /// <summary>
        /// Координата по оси Z (глубина блока от лицевой панели Z=0 к задней стенке Z=15).
        /// </summary>
        public int z;

        /// <summary>
        /// Создаёт новый экземпляр целочисленного вектора.
        /// </summary>
        public Int3(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public bool Equals(Int3 other) => x == other.x && y == other.y && z == other.z;
        public override bool Equals(object obj) => obj is Int3 other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(x, y, z);
        public override string ToString() => $"({x}, {y}, {z})";

        public static bool operator ==(Int3 a, Int3 b) => a.Equals(b);
        public static bool operator !=(Int3 a, Int3 b) => !a.Equals(b);
        public static Int3 operator +(Int3 a, Int3 b) => new Int3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Int3 operator -(Int3 a, Int3 b) => new Int3(a.x - b.x, a.y - b.y, a.z - b.z);
    }

    /// <summary>
    /// Движково-независимая вещественная 3D-координата для точного смещения примитивов и клемм.
    /// </summary>
    [Serializable]
    public struct Float3
    {
        public float x;
        public float y;
        public float z;

        /// <summary>
        /// Создаёт новый экземпляр вещественного вектора.
        /// </summary>
        public Float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    /// <summary>
    /// Движково-независимое представление цвета RGBA (значения в диапазоне 0.0..1.0).
    /// </summary>
    [Serializable]
    public struct ColorRgba
    {
        public float r;
        public float g;
        public float b;
        public float a;

        /// <summary>
        /// Создаёт новый экземпляр цвета.
        /// </summary>
        public ColorRgba(float r, float g, float b, float a = 1f)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }
}
