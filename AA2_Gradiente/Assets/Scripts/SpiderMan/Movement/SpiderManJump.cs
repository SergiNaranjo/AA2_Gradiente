using System;

public class SpiderManJump
{
    private readonly float gravity;
    private readonly float initialVelocity;

    private float elapsedTime;

    public bool IsJumping { get; private set; }
    public float Height { get; private set; }
    public float VerticalVelocity { get; private set; }
    public float FlightDuration { get; private set; }
    public float MaximumHeight { get; private set; }

    public SpiderManJump(float gravity, float initialVelocity)
    {
        if (gravity <= 0f || initialVelocity <= 0f)
            throw new ArgumentException(
                "Gravity and initial velocity must be greater than zero."
            );

        this.gravity = gravity;
        this.initialVelocity = initialVelocity;

        FlightDuration = (2f * initialVelocity) / gravity;
        MaximumHeight = (initialVelocity * initialVelocity) / (2f * gravity);

        elapsedTime = 0f;
        Height = 0f;
        VerticalVelocity = 0f;  
        IsJumping = false;
    }

    public void StartJump()
    {
        if (IsJumping)
            return;

        elapsedTime = 0f;
        Height = 0f;    
        VerticalVelocity = initialVelocity;
        IsJumping= true;
    }

    public void Update(float deltaTime)
    {
        if (!IsJumping || deltaTime <= 0f)
            return;

        elapsedTime += deltaTime;

        if (elapsedTime >= FlightDuration)
        {
            elapsedTime = FlightDuration;
            Height = 0f;
            VerticalVelocity = 0f;
            IsJumping = false;
            return;
        }

        Height =
            initialVelocity * elapsedTime -
            0.5f * gravity * elapsedTime * elapsedTime;

        VerticalVelocity =
            initialVelocity - gravity * elapsedTime;
    }
}
