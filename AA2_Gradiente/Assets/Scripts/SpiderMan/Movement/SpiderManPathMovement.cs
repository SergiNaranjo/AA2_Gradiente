using System;
using UnityEngine.UIElements;

public class SpiderManPathMovement
{
    private readonly MyVector3[] waypoints;
    private readonly float speed;
    private readonly float rotationSpeed = 2f;

    private int targetIndex;

    public MyVector3 Position { get; private set; }
    public MyQuaternion Orientation { get; private set; }
    public MyVector3 CurrentDirection { get; private set; }

    public SpiderManPathMovement(MyVector3[] waypoints, float speed, float rotationSpeed = 6f)
    {
        if (waypoints == null || waypoints.Length < 2)
            throw new ArgumentException("The path needs at least two waypoints.");

        if (speed <= 0f || rotationSpeed <= 0f)
            throw new ArgumentException("Speed must be greater than zero");

        this.waypoints = new MyVector3[waypoints.Length];
        Array.Copy(waypoints, this.waypoints, waypoints.Length);

        this.speed = speed;
        this.rotationSpeed = rotationSpeed;

        Position = this.waypoints[0];
        Orientation = MyQuaternion.IdentityQuaternion();
        CurrentDirection = new MyVector3(0f, 0f, 1f);

        targetIndex = 1;
    }

    public void Update(float deltaTime)
    {
        if (deltaTime <= 0f)
            return;

        float remainingDistance = speed * deltaTime;

        while (remainingDistance > 0f)
        {
            MyVector3 target = waypoints[targetIndex];

            MyVector3 difference = MyVector3.Substrac(
                    target,
                    Position
                );

            float distance = MyVector3.Distance(Position, target);

            if (distance < 0.00001f)
            {
                Position = target;
                targetIndex = (targetIndex + 1) % waypoints.Length;
                continue;
            }

            if (remainingDistance >= distance)
            {
                Position = target;
                remainingDistance -= distance;

                targetIndex = (targetIndex + 1) % waypoints.Length;
            }
            else
            {
                CurrentDirection = difference.Normalize();

                Position = MyVector3.Add(
                        Position,
                        MyVector3.Multiply( CurrentDirection, remainingDistance)
                    );

                remainingDistance = 0f;
            }
        }

        MyVector3 nextDirection = MyVector3.Substrac(
            waypoints[targetIndex],
            Position
        ).Normalize();

        if (nextDirection.SqrMagnitude() > 0.000001f)
        {
            CurrentDirection = nextDirection;

            float angle = (float)Math.Atan2(
                    CurrentDirection.x,
                    CurrentDirection.z
                );

            MyQuaternion targetOrientation = new MyQuaternion(
                    new MyVector3(0f, 1f, 0f),
                    angle
                );

            float interpolation = (float)(
                    1.0 - Math.Exp(-rotationSpeed * deltaTime)
                );

            Orientation = MyInterpolation.Slerp(
                    Orientation,
                    targetOrientation,
                    interpolation
                );
        }
    }
}
