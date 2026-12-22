using System;
using UnityEngine.UIElements;

public class SpiderManPathMovement
{
    private readonly MyVector3[] waypoints;
    private readonly float speed;
    private readonly float rotationSpeed = 2f;
    private MyVector3 pursuerPosition;
    private float avoidanceRadius = 3f;
    private float avoidanceStrength = 5f;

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
    public void SetObstaclePosition(MyVector3 position)
    {
        pursuerPosition = position;
    }
    private MyVector3 CalculateAvoidanceDirection()
{
    MyVector3 awayDirection = MyVector3.Substrac(
        Position,
        pursuerPosition
    );

    float distance = MyVector3.Distance(
        Position,
        pursuerPosition
    );

    if (distance >= avoidanceRadius || distance < 0.00001f)
        return new MyVector3(0f, 0f, 0f);

    float strength = 1f - (distance / avoidanceRadius);

    return MyVector3.Multiply(
        awayDirection.Normalize(),
        strength * avoidanceStrength
    );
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

            // Dirección hacia el siguiente waypoint
            MyVector3 pathDirection = difference.Normalize();

            // Dirección para escapar del perseguidor
            MyVector3 avoidanceDirection = CalculateAvoidanceDirection();

            // Combinamos ambas direcciones
            MyVector3 finalDirection = MyVector3.Add(
                pathDirection,
                avoidanceDirection
            );

            if (finalDirection.SqrMagnitude() < 0.000001f)
                finalDirection = pathDirection;
            else
                finalDirection = finalDirection.Normalize();

            CurrentDirection = finalDirection;

            // Calculamos cuánto podemos avanzar
            // sin sobrepasar el waypoint
            float movement = Math.Min(remainingDistance, distance);

            Position = MyVector3.Add(
                Position,
                MyVector3.Multiply(finalDirection, movement)
            );

            remainingDistance -= movement;

            // Si hemos llegado al waypoint, pasamos al siguiente
            if (movement >= distance)
            {
                targetIndex = (targetIndex + 1) % waypoints.Length;
            }
        }

        // Orientación hacia la dirección real de movimiento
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
