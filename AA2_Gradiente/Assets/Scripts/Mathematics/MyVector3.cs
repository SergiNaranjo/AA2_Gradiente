using System;

public struct MyVector3
{
    public float x;
    public float y; 
    public float z;

    public MyVector3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static MyVector3 Add(MyVector3 a, MyVector3 b)
    {
        return new MyVector3(
                a.x + b.x,
                a.y + b.y,
                a.z + b.z
            );
    }

    public static MyVector3 Substrac(MyVector3 a, MyVector3 b)
    {
        return new MyVector3(
                a.x - b.x,
                a.y - b.y,
                a.z - b.z
            );
    }

    public static MyVector3 Multiply(MyVector3 v, float scalar)
    {
        return new MyVector3(
                v.x * scalar,
                v.y * scalar,
                v.z * scalar
            );
    }

    public float Magnitude()
    {
        return (float)Math.Sqrt(
                x * x + y * y + z * z
            );
    }

    public MyVector3 Normalize()
    {
        float magnitude = Magnitude();

        if (magnitude < 1e-8f)
            return new MyVector3(0, 0, 0);

        return Multiply(this, 1f / magnitude);
    }

    public static float Distance(MyVector3 a, MyVector3 b)
    {
        return Substrac(a, b).Magnitude();
    }

    public static float DotProduct(MyVector3 a, MyVector3 b)
    {
        return a.x * b.x + a.y * b.y + a.z * b.z;
    }

    public float SqrMagnitude()
    {
        return x * x + y * y + z * z;
    }

    public static MyVector3 CrossProduct(MyVector3 a, MyVector3 b)
    {
        return new MyVector3(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
    }

    public static MyVector3 Lerp(MyVector3 a, MyVector3 b, float t)
    {
        t = MyMath.Clamp01(t);

        return new MyVector3(
                MyMath.Lerp(a.x, b.x, t),
                MyMath.Lerp(a.y, b.y, t),
                MyMath.Lerp(a.z, b.z, t)
            );
    }

    public static float Angle(MyVector3 a, MyVector3 b)
    {
        float denominator = a.Magnitude() * b.Magnitude();

        if (denominator < 1e-8f)
            return 0f;

        float dot = DotProduct(a, b) / denominator;

        dot = MyMath.Clamp(dot, -1f, 1f);

        return MyMath.RadiansToDegrees(
                (float)Math.Acos(dot)
            );
    }
}
