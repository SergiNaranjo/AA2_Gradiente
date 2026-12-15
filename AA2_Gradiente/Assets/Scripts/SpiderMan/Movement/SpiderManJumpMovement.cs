using System;

public class SpiderManJumpMovement
{
    private readonly float jumpHeight;
    private readonly float jumpDuration;
    private readonly float jumpInterval;

    private float elapsedTime;

    public float VerticalOffset { get; private set; }

    public bool IsJumping { get; private set; }

    public SpiderManJumpMovement(
        float jumpHeight, 
        float jumpDuration, 
        float jumpInterval)
    {
        if (jumpHeight <= 0f)
            throw new ArgumentException("Jump height must be greater than zero.");

        if (jumpDuration <= 0f)
            throw new ArgumentException("Jump duration must be greater than zero.");

        if (jumpInterval < jumpDuration)
            throw new ArgumentException("Jump interval cannot be shorter than jump duration.");

        this.jumpHeight = jumpHeight;
        this.jumpDuration = jumpDuration;
        this.jumpInterval = jumpInterval;

        elapsedTime = 0f;
        VerticalOffset = 0f;
        IsJumping = false;
    }

    public void Update(float deltaTime)
    {
        if (deltaTime <= 0f)
            return;

        elapsedTime += deltaTime;

        float cycleTime = elapsedTime % jumpInterval;

        if (cycleTime < jumpDuration)
        {
            float normalizedTime = cycleTime / jumpDuration;

            VerticalOffset = 4f * jumpHeight * normalizedTime * (1f - normalizedTime);

            IsJumping = true;
        }
        else
        {
            VerticalOffset = 0f;
            IsJumping = false;
        }
    }
}
