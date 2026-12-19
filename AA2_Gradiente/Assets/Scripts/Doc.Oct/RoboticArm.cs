using System;

public class RoboticArm
{
    public MyVector3 pivot;
    public Joint[] joints;
    public MyQuaternion baseRotation = MyQuaternion.IdentityQuaternion();
    public MyVector3[] positions;
    public float regularization = 0.05f;

    public RoboticArm(MyVector3 pivot, int jointCount, float segmentLength)
    {
        this.pivot = pivot;
        joints = new Joint[jointCount];
        positions = new MyVector3[jointCount + 1];

        for (int i = 0; i < jointCount; i++)
        {
            joints[i] = new Joint();
            joints[i].length = segmentLength;
            joints[i].yaw = 0f;
            joints[i].pitch = 0f;
        }

        ComputeFK();
    }

    public MyVector3 Tip
    {
        get { return positions[joints.Length]; }
    }

    public void ComputeFK()
    {
        MyVector3 pos = pivot;
        MyQuaternion rot = baseRotation;
        positions[0] = pos;

        for (int i = 0; i < joints.Length; i++)
        {
            MyQuaternion qYaw = new MyQuaternion(new MyVector3(0, 1, 0), joints[i].yaw);
            MyQuaternion qPitch = new MyQuaternion(new MyVector3(1, 0, 0), joints[i].pitch);

            rot = MyQuaternion.Multiply(rot, MyQuaternion.Multiply(qYaw, qPitch));

            MyVector3 dir = rot.RotateVector(new MyVector3(0, 0, 1));
            pos = MyVector3.Add(pos, MyVector3.Multiply(dir, joints[i].length));
            positions[i + 1] = pos;
        }
    }

    private float Cost(MyVector3 target)
    {
        MyVector3 diff = MyVector3.Substrac(Tip, target);
        float cost = 0.5f * diff.SqrMagnitude();

        float penalty = 0f;
        for (int i = 0; i < joints.Length; i++)
            penalty += joints[i].yaw * joints[i].yaw + joints[i].pitch * joints[i].pitch;

        return cost + 0.5f * regularization * penalty;
    }

    private float GetAngle(int k)
    {
        Joint j = joints[k / 2];
        return (k % 2 == 0) ? j.yaw : j.pitch;
    }

    private void SetAngle(int k, float value)
    {
        Joint j = joints[k / 2];

        if (k % 2 == 0)
            j.yaw = value;
        else
            j.pitch = value;
    }

    private void ClampJoint(Joint j)
    {
        float maxBend = j.maxAngle;
        if (maxBend <= 0f) return;

        float m = (float)Math.Sqrt(j.yaw * j.yaw + j.pitch * j.pitch);
        if (m > maxBend)
        {
            float s = maxBend / m;
            j.yaw *= s;
            j.pitch *= s;
        }
    }

    private void ClampAll()
    {
        for (int i = 0; i < joints.Length; i++)
            ClampJoint(joints[i]);
    }

    public void SolveIK(
        MyVector3 target,
        int maxIt = 10,
        float alpha = 0.1f,
        float epsilon = 0.001f,
        float tolerance = 0.01f,
        float maxStep = 0.05f)
    {
        int n = joints.Length * 2;
        float[] gradient = new float[n];
        float[] saved = new float[n];

        for (int i = 0; i < maxIt; i++)
        {
            ComputeFK();

            if (MyVector3.Distance(Tip, target) < tolerance)
                break;

            float baseCost = Cost(target);

            for (int k = 0; k < n; k++)
            {
                float original = GetAngle(k);

                SetAngle(k, original + epsilon);
                ComputeFK();
                gradient[k] = (Cost(target) - baseCost) / epsilon;

                SetAngle(k, original);
            }

            float maxGrad = 0f;
            for (int k = 0; k < n; k++)
            {
                float g = gradient[k] < 0f ? -gradient[k] : gradient[k];
                if (g > maxGrad)
                    maxGrad = g;
            }

            if (maxGrad < 1e-6f)
                break;

            float stepSize = maxStep / maxGrad;
            if (stepSize > alpha)
                stepSize = alpha;

            for (int k = 0; k < n; k++)
                saved[k] = GetAngle(k);

            bool improved = false;

            for (int attempt = 0; attempt < 12; attempt++)
            {
                for (int k = 0; k < n; k++)
                    SetAngle(k, saved[k] - stepSize * gradient[k]);

                ClampAll();
                ComputeFK();

                if (Cost(target) < baseCost)
                {
                    improved = true;
                    break;
                }

                stepSize *= 0.5f;
            }

            if (!improved)
            {
                for (int k = 0; k < n; k++)
                    SetAngle(k, saved[k]);

                break;
            }
        }

        ComputeFK();
    }
}