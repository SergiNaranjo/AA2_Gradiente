using System;

public static class MyMath
{
    public const float PI = (float)Math.PI;

    public static float DegreesToRadians(float degrees)
    {
        return degrees * PI/180f;
    }

    public static float RadiansToDegrees(float radians)
    {
        return radians * 180f / PI;
    }

    public static float Clamp(float value, float min, float max)
    {
        return Math.Max(min, Math.Min(max, value));
    }

    public static float Clamp01(float value)
    {
        return Clamp(value, 0.0f, 1.0f);
    }

    public static float Lerp(float a, float b, float t)
    {
        t = Clamp01(t);
        return a + (b - a) * t;
    }

    public static float SmoothStep(float a, float b, float t)
    {
        t = Clamp01(t);
        t = t * t * (3f - 2f * t);

        return Lerp(a, b, t);
    }

    public static float Sin(float radians)
    {
        return (float)Math.Sin(radians);
    }

    public static float Cos(float radians)
    {
        return (float)Math.Cos(radians);
    }

    public static float Sqrt(float value)
    {
        return (float)Math.Sqrt(value);
    }

    public static float Abs(float value)
    {
        return Math.Abs(value);
    }
}
