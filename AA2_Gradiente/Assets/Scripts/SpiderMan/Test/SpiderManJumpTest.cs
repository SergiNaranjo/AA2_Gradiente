
using UnityEngine;

public class SpiderManJumpTest : MonoBehaviour
{
    void Start()
    {
        SpiderManJumpMovement jump = new SpiderManJumpMovement(
            2f,  // Jump height
            1f,  // Jump duration
            3f   // Jump interval
        );

        Debug.Log("=== SPIDERMAN JUMP TEST ===");

        for (int i = 0; i <= 30; i++)
        {
            float deltaTime = 0.1f;

            jump.Update(deltaTime);

            Debug.Log(
                "Time: " + (i + 1) * deltaTime +
                " | Vertical Offset: " + jump.VerticalOffset +
                " | Is Jumping: " + jump.IsJumping
            );
        }
    }
}
