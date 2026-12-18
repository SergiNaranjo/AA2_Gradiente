using System;

public class RoboticArm
{
    public MyVector3 pivot;
    public Joint[] joints;
    public MyVector3[] positions;

    public RoboticArm(MyVector3 pivot, int jointCount, float segmentLength)
    {
        this.pivot = pivot;
        joints = new Joint[jointCount];
        positions = new MyVector3[jointCount + 1];

        for (int i = 0; i < jointCount; i++)
        {
            joints[i] = new Joint();
            joints[i].length = segmentLength;
            
            joints[i].pitch = 0.1f;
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
        MyQuaternion rot = MyQuaternion.IdentityQuaternion();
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
        return 0.5f * diff.SqrMagnitude();
    }

    private float GetAngle(int k)
    {
        Joint j = joints[k / 2];
        
        if (k %2 == 0)
        {
            return j.yaw;
        }

        return j.pitch;
    }

    private void SetAngle(int k, float value)
    {
        Joint j = joints[k / 2];
        value = MyMath.Clamp(value, j.minAngle, j.maxAngle);

        if (k % 2 == 0) 
            j.yaw = value;
        
        else j.pitch = value;
    }

    public void SolveIK(
        MyVector3 target,
        int maxIt = 10,
        float alpha = 0.1f,
        float epsilon = 0.001f,
        float tolerance = 0.01f,
        float maxStep = 0.1f)
    {
        int n = joints.Length * 2;
        float[] gradient = new float[n];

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

            for (int k = 0; k < n; k++)
            {
                float step = MyMath.Clamp(-alpha * gradient[k], -maxStep, maxStep);
                SetAngle(k, GetAngle(k) + step);
            }
        }

        ComputeFK();
    }
}