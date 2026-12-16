
using UnityEngine;

public class SpiderManInterfaceTest : MonoBehaviour
{
    [SerializeField] private SpiderManVisualController spiderMan;

    private float elapsedTime;
    private float testInterval = 1f;

    private void Update()
    {
        if (spiderMan == null)
            return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime < testInterval)
            return;

        elapsedTime = 0f;

        MyVector3 position = spiderMan.Position;
        MyQuaternion orientation = spiderMan.Orientation;

        Debug.Log(
            "=== SPIDERMAN PUBLIC INTERFACE ===" +
            "\nPosition: (" +
            position.x.ToString("F2") + ", " +
            position.y.ToString("F2") + ", " +
            position.z.ToString("F2") + ")" +
            "\nOrientation: (" +
            orientation.w.ToString("F2") + ", " +
            orientation.x.ToString("F2") + ", " +
            orientation.y.ToString("F2") + ", " +
            orientation.z.ToString("F2") + ")" +
            "\nIsMoving: " + spiderMan.IsMoving +
            "\nIsJumping: " + spiderMan.IsJumping
        );
    }
}
