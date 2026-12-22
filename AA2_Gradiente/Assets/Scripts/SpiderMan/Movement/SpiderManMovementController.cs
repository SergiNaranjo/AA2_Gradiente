public class SpiderManMovementController
{
    private readonly SpiderManPathMovement pathMovement;   
    private readonly SpiderManJumpMovement jumpMovement;
    
    public MyVector3 Position { get; private set; }

    public MyQuaternion Orientation { get; private set; }

    public bool IsJumping { get; private set; }

    public MyVector3 MovementDirection { get; private set; }

    public bool IsMoving { get; private set; }

    public SpiderManMovementController(
        MyVector3[] waypoints,
        float movementSpeed,
        float rotationSpeed,
        float jumpHeight,
        float jumpDuration,
        float jumpInterval)
    {
        pathMovement = new SpiderManPathMovement(
            waypoints,
            movementSpeed,
            rotationSpeed
        );

        jumpMovement = new SpiderManJumpMovement(
            jumpHeight,
            jumpDuration,
            jumpInterval
        );

        Position = pathMovement.Position;
        Orientation = pathMovement.Orientation;
        IsJumping = false;
        MovementDirection = new MyVector3 ( 0f, 0f, 0f );
        IsMoving = false;
    }

    public void Update(float deltaTime)
    {
        if (deltaTime <= 0f)
            return;

        pathMovement.Update(deltaTime);
        jumpMovement.Update(deltaTime);

        MyVector3 horizontalPosition = pathMovement.Position;

        Position = new MyVector3(
            horizontalPosition.x,
            horizontalPosition.y + jumpMovement.VerticalOffset,
            horizontalPosition.z
        );

        Orientation = pathMovement.Orientation;
        MovementDirection = pathMovement.CurrentDirection;

        IsJumping = jumpMovement.IsJumping;
        IsMoving = MovementDirection.SqrMagnitude() > 0.000001f;
    }
}
