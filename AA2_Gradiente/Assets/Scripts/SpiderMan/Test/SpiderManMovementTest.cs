
using UnityEngine;

public class SpiderManMovementTest : MonoBehaviour
{
    void Start()
    {
        MyVector3[] waypoints =
        {
            new MyVector3(0f, 0f, 0f),
            new MyVector3(5f, 0f, 0f),
            new MyVector3(5f, 0f, 5f),
            new MyVector3(0f, 0f, 5f)
        };

        SpiderManMovementController spiderMan =
            new SpiderManMovementController(
                waypoints,
                2f,
                2f,
                2f,
                1f,
                3f
            );

        Debug.Log("=== SPIDERMAN INTERFACE TEST ===");

        for (int i = 0; i < 50; i++)
        {
            spiderMan.Update(0.1f);

            Debug.Log(
                "Time: " + ((i + 1) * 0.1f).ToString("F1") +
                " | Position: (" +
                spiderMan.Position.x.ToString("F2") + ", " +
                spiderMan.Position.y.ToString("F2") + ", " +
                spiderMan.Position.z.ToString("F2") + ")" +
                " | Direction: (" +
                spiderMan.MovementDirection.x.ToString("F2") + ", " +
                spiderMan.MovementDirection.y.ToString("F2") + ", " +
                spiderMan.MovementDirection.z.ToString("F2") + ")" +
                " | Moving: " + spiderMan.IsMoving +
                " | Jumping: " + spiderMan.IsJumping
            );
        }
    }
}


