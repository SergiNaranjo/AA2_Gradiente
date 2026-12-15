
using UnityEngine;

public class MathematicsTest : MonoBehaviour
{
    void Start()
    {
        MyVector3 a = new MyVector3(3, 0, 0);
        MyVector3 b = new MyVector3(0, 4, 0);

        Debug.Log("Magnitude A: " + a.Magnitude());
        Debug.Log("Distance A-B: " + MyVector3.Distance(a, b));

        MyVector3 sum = MyVector3.Add(a, b);

        Debug.Log("Sum: " + sum.x + ", " + sum.y + ", " + sum.z);

        Debug.Log("Lerp: " + MyMath.Lerp(0, 10, 0.5f));

        Debug.Log("Sin 90 degrees: " +
            MyMath.Sin(MyMath.DegreesToRadians(90)));


        MyVector3 c = new MyVector3(1, 0, 0);
        MyVector3 d = new MyVector3(0, 1, 0);

        MyVector3 cross = MyVector3.CrossProduct(c, d);

        Debug.Log("Cross Product: " +
            cross.x + ", " + cross.y + ", " + cross.z);

        Debug.Log("Angle: " + MyVector3.Angle(c, d));

        MyVector3 interpolation = MyVector3.Lerp(
            new MyVector3(0, 0, 0),
            new MyVector3(10, 0, 0),
            0.5f
        );

        Debug.Log("Vector Lerp: " +
            interpolation.x + ", " +
            interpolation.y + ", " +
            interpolation.z);

        Debug.Log("Squared Magnitude: " + c.SqrMagnitude());


        // Rotation of 90 degrees around the Y axis
        MyVector3 original = new MyVector3(1, 0, 0);

        MyQuaternion rotation = new MyQuaternion(
            new MyVector3(0, 1, 0),
            MyMath.DegreesToRadians(90)
        );

        MyVector3 rotated = rotation.RotateVector(original);

        Debug.Log("Rotated vector: " +
            rotated.x + ", " +
            rotated.y + ", " +
            rotated.z);

        Debug.Log("Quaternion norm: " + rotation.Norm());

        // Test SLERP
        MyQuaternion startRotation = MyQuaternion.IdentityQuaternion();

        MyQuaternion endRotation = new MyQuaternion(
            new MyVector3(0f, 1f, 0f),
            MyMath.DegreesToRadians(90f)
        );

        MyQuaternion middleRotation = MyInterpolation.Slerp(
            startRotation,
            endRotation,
            0.5f
        );

        MyVector3 testVector = new MyVector3(1f, 0f, 0f);
        MyVector3 rotatedMiddle = middleRotation.RotateVector(testVector);

        UnityEngine.Debug.Log(
            "SLERP 50%: " +
            rotatedMiddle.x + ", " +
            rotatedMiddle.y + ", " +
            rotatedMiddle.z
        );
    }
}
