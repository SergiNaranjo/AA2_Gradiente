using UnityEngine;

public class SpiderManVisualController : MonoBehaviour
{
    [Header("Visual References")]
    [SerializeField] private Transform visual;
    [SerializeField] private Transform[] waypointTransforms;

    [Header("Movement Setting")]
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float rotationSpeed = 2f;

    [Header("Jump Setting")]
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float jumpDuration = 1f;
    [SerializeField] private float jumpInterval = 2f;

    private SpiderManMovementController movementController;

    public MyVector3 Position => movementController.Position;

    public MyQuaternion Orientation => movementController.Orientation;

    public bool IsJumping => movementController.IsJumping;

    public bool IsMoving => movementController.IsMoving;

    private void Start()
    {
        if (visual == null)
        {
            Debug.LogError("Spider-Man Visual reference is missing.");
            enabled = false;
            return;
        }

        if (waypointTransforms == null || waypointTransforms.Length < 2)
        {
            Debug.LogError("At least two waypoints are required.");
            enabled = false;
            return;
        }

        MyVector3[] waypoints = new MyVector3[waypointTransforms.Length];

        for (int i = 0; i < waypointTransforms.Length; i++)
        {
            UnityEngine.Vector3 point = waypointTransforms[i].position;

            waypoints[i] = new MyVector3(
                point.x,
                point.y,
                point.z
            );
        }

        movementController = new SpiderManMovementController(
                waypoints,
                movementSpeed,
                rotationSpeed,
                jumpHeight,
                jumpDuration,
                jumpInterval
            );

        ApplyVisualPosition();
    }

    private void Update()
    {
        if (movementController == null)
            return;

        movementController.Update(Time.deltaTime);

        ApplyVisualPosition();
    }

    private void ApplyVisualPosition()
    {
        MyVector3 position = movementController.Position;

        visual.position = new UnityEngine.Vector3(
                position.x,
                position.y,
                position.z
        );

        MyQuaternion orientation = movementController.Orientation;

        visual.rotation = new UnityEngine.Quaternion(
            orientation.x,
            orientation.y,
            orientation.z,
            orientation.w
        );
    }
}
