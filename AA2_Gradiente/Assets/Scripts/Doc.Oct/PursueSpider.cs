using UnityEngine;
using System;

public class PursueSpider : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform spiderMan;

    [Header("Movement")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private float rotationSpeed = 6f;

    private MyVector3 Position;
    private MyQuaternion Orientation;

    void Start()
    {
        Position = new MyVector3(
            transform.position.x,
            transform.position.y,
            transform.position.z
        );

        Orientation = MyQuaternion.IdentityQuaternion();
    }

    void Update()
    {
        if (spiderMan == null)
            return;

        float deltaTime = Time.deltaTime;

        if (deltaTime <= 0f)
            return;

        // Posición actual de Spider-Man
        MyVector3 targetPosition = new MyVector3(
            spiderMan.position.x,
            spiderMan.position.y,
            spiderMan.position.z
        );

        // Dirección hacia Spider-Man
        MyVector3 direction = MyVector3.Substrac(
            targetPosition,
            Position
        );

        float distance = MyVector3.Distance(
            Position,
            targetPosition
        );

        if (distance < 0.00001f)
            return;

        direction = direction.Normalize();

        // Movimiento hacia Spider-Man
        float movement = Math.Min(speed * deltaTime, distance);

        Position = MyVector3.Add(
            Position,
            MyVector3.Multiply(direction, movement)
        );

        // Calculamos el ángulo de rotación
        float angle = (float)Math.Atan2(
            direction.x,
            direction.z
        );

        // Orientación objetivo
        MyQuaternion targetOrientation = new MyQuaternion(
            new MyVector3(0f, 1f, 0f),
            angle
        );

        // Interpolación de la rotación
        float interpolation = 1f - (float)Math.Exp(
            -rotationSpeed * deltaTime
        );

        Orientation = MyInterpolation.Slerp(
            Orientation,
            targetOrientation,
            interpolation
        );

        // Actualizamos el Transform de Unity
        transform.position = new Vector3(
            Position.x,
            Position.y,
            Position.z
        );

        transform.rotation = new Quaternion(
            Orientation.x,
            Orientation.y,
            Orientation.z,
            Orientation.w
        );
    }
}

