using UnityEngine;

public static class Utils
{
    public static uint PackColor(Color32 c)
    {
        return (uint)(c.r << 24 | c.g << 16 | c.b << 8 | c.a);
    }

    public static Color32 UnpackColor(uint value)
    {
        return new Color32(
            (byte)(value >> 24),
            (byte)(value >> 16),
            (byte)(value >> 8),
            (byte)value
        );
    }
    public static float Round(float value, int digits = 3)
    {
        return System.MathF.Round(value, digits);
    }
}
