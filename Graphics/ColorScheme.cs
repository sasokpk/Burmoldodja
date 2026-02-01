using OpenTK.Mathematics;

namespace C3.Graphics
{
    /// <summary>
    /// Схема цветов игры
    /// </summary>
    public static class ColorScheme
    {
        public static Vector4 JudgeLineColor => new(1, 1, 1, 0.3f);
        public static Vector4 NoteColor => new(1, 1, 0, 1);
        
        public static Vector4 GetHealthColor(float healthPercent)
        {
            return healthPercent > 0.6f
                ? new Vector4(0, 1, 0, 1)      // Зеленый
                : healthPercent > 0.3f
                ? new Vector4(1, 1, 0, 1)      // Желтый
                : new Vector4(1, 0, 0, 1);     // Красный
        }
    }
}
