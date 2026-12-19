using System.Collections.Generic;
using UnityEngine;

public class MyRobotController : MonoBehaviour
{
    [Header("Tentacle")]
    public Transform rootBone;
    public int maxBones = 0;
    public Transform target;

    [Header("IK")]
    public int iterationsPerFrame = 10;
    public float alpha = 0.1f;
    public float maxStep = 0.05f;
    public float tolerance = 0.01f;
    public float epsilon = 0.001f;
    public float maxBendDegrees = 30f;

    [Header("Debug")]
    public bool drawDebugLines = true;

    private List<Transform> bones = new List<Transform>();
    private Quaternion[] restLocalRot;
    private RoboticArm arm;
    private MyVector3 localRestDirection;

    private void Start()
    {
        CollectBones();

        if (bones.Count < 2)
        {
            Debug.LogError("MyRobotController: la cadena necesita al menos 2 huesos. Asigna rootBone.");
            enabled = false;
            return;
        }

        restLocalRot = new Quaternion[bones.Count];
        for (int i = 0; i < bones.Count; i++)
            restLocalRot[i] = bones[i].localRotation;

        int segments = bones.Count - 1;
        arm = new RoboticArm(ToMy(rootBone.position), segments, 1f);

        float maxBend = MyMath.DegreesToRadians(maxBendDegrees);

        for (int i = 0; i < segments; i++)
        {
            arm.joints[i].length = MyVector3.Distance(ToMy(bones[i].position), ToMy(bones[i + 1].position));

            arm.joints[i].minAngle = -maxBend;
            arm.joints[i].maxAngle = maxBend;

            arm.joints[i].yaw = 0f;
            arm.joints[i].pitch = 0f;
        }

        MyVector3 restDir = MyVector3.Substrac(ToMy(bones[bones.Count - 1].position), ToMy(rootBone.position));
        MyQuaternion myRot = ToMyQ(transform.rotation);
        localRestDirection = myRot.Conjugate().RotateVector(restDir);

        arm.ComputeFK();
    }

    private void LateUpdate()
    {
        if (target == null || arm == null)
            return;

        arm.pivot = ToMy(rootBone.position);

        MyQuaternion myRot = ToMyQ(transform.rotation);
        MyVector3 worldRestDir = myRot.RotateVector(localRestDirection);

        arm.baseRotation = FromTo(new MyVector3(0, 0, 1), worldRestDir);

        arm.SolveIK(
            ToMy(target.position),
            iterationsPerFrame,
            alpha,
            epsilon,
            tolerance,
            maxStep
        );

        ApplyToBones();

        if (drawDebugLines)
            DrawDebug();
    }

    private void CollectBones()
    {
        bones.Clear();

        Transform t = rootBone;

        while (t != null)
        {
            bones.Add(t);

            if (maxBones > 0 && bones.Count >= maxBones)
                break;

            t = t.childCount > 0 ? t.GetChild(0) : null;
        }
    }

    private void ApplyToBones()
    {
        for (int i = 0; i < bones.Count; i++)
            bones[i].localRotation = restLocalRot[i];

        for (int i = 0; i < bones.Count - 1; i++)
        {
            MyVector3 current = MyVector3.Substrac(ToMy(bones[i + 1].position), ToMy(bones[i].position));
            MyVector3 desired = MyVector3.Substrac(arm.positions[i + 1], arm.positions[i]);

            MyQuaternion delta = FromTo(current, desired);
            MyQuaternion currentRot = ToMyQ(bones[i].rotation);

            MyQuaternion result = MyQuaternion.Multiply(delta, currentRot).Normalize();

            bones[i].rotation = ToUnityQ(result);
        }
    }

    private void DrawDebug()
    {
        for (int i = 0; i < bones.Count - 1; i++)
            Debug.DrawLine(bones[i].position, bones[i + 1].position, Color.magenta);
    }

    private static MyQuaternion FromTo(MyVector3 from, MyVector3 to)
    {
        if (from.SqrMagnitude() < 1e-12f || to.SqrMagnitude() < 1e-12f)
            return MyQuaternion.IdentityQuaternion();

        MyVector3 a = from.Normalize();
        MyVector3 b = to.Normalize();

        float dot = MyMath.Clamp(MyVector3.DotProduct(a, b), -1f, 1f);
        MyVector3 axis = MyVector3.CrossProduct(a, b);
        float sqr = axis.SqrMagnitude();

        if (sqr < 1e-10f)
        {
            if (dot > 0f)
                return MyQuaternion.IdentityQuaternion();

            
            MyVector3 helper = MyMath.Abs(a.x) < 0.9f ? new MyVector3(1, 0, 0) : new MyVector3(0, 1, 0);
            MyVector3 perp = MyVector3.CrossProduct(a, helper).Normalize();
            return new MyQuaternion(perp, MyMath.PI);
        }

        float angle = (float)System.Math.Atan2(MyMath.Sqrt(sqr), dot);
        return new MyQuaternion(axis.Normalize(), angle);
    }

    private static MyVector3 ToMy(Vector3 v) { return new MyVector3(v.x, v.y, v.z); }
    private static MyQuaternion ToMyQ(Quaternion q) { return new MyQuaternion(q.w, q.x, q.y, q.z); }
    private static Quaternion ToUnityQ(MyQuaternion q) { return new Quaternion(q.x, q.y, q.z, q.w); }
}