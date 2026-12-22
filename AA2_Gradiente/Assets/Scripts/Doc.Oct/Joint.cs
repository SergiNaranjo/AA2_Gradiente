using System;

[Serializable]
public class Joint
{
    public float length = 1f;
    public float yaw = 0f;
    public float pitch = 0f;
    public float minAngle = -MyMath.PI * 0.75f;
    public float maxAngle = MyMath.PI * 0.75f;
}
