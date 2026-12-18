using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MyRobotController : MonoBehaviour
{
    [Header("Tracked Movement")]
    public float trackSpeed = 5f;
    public float turnSpeed = 2f;
    public float trackDistance = 2f;
    private float leftTrack;
    private float rightTrack;
    private Rigidbody rb;

    [Header("Arm")]
    public Transform armPivot;

    public Transform target;
    public int jointCount = 5;
    public float segmentLength = 1f;


    [Header("IK")]
    public int iterationsPerFrame = 10;
    public float alpha = 0.1f;
    public float maxStep = 0.1f;
    public float tolerance = 0.01f;

    [Header("Arm Visuals")]
    public List<LineRenderer> armLines;

    private RoboticArm arm;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        arm = new RoboticArm(ToMy(GetPivotPosition()), jointCount, segmentLength);

        CreateLinksIfNeeded();
    }

    private void Update()
    {
        UpdateArmIK();
        UpdateArmVisuals();
    }
    private void UpdateArmIK()
    {
        if (target == null || arm == null) 
            return;
        
        arm.pivot = ToMy(GetPivotPosition());

        arm.SolveIK(
            ToMy(target.position),
            iterationsPerFrame,
            alpha,
            0.001f,
            tolerance,
            maxStep
        );
    }

    private void UpdateArmVisuals()
    {
        if (arm == null) return;

        for (int i = 0; i < armLines.Count && i < arm.joints.Length; i++)
        {
            armLines[i].SetPosition(0, ToUnity(arm.positions[i]));
            armLines[i].SetPosition(1, ToUnity(arm.positions[i + 1]));
        }
    }

    private void CreateLinksIfNeeded()
    {
        if (armLines == null) armLines = new List<LineRenderer>();
        if (armLines.Count >= jointCount) return;

        armLines.Clear();

        for (int i = 0; i < jointCount; i++)
        {
            GameObject obj = new GameObject("Link_" + i);
            obj.transform.SetParent(transform);

            LineRenderer line = obj.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.1f;
            line.endWidth = 0.1f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = Color.white;
            line.endColor = Color.white;

            armLines.Add(line);
        }
    }

    private Vector3 GetPivotPosition()
    {
        return armPivot != null ? armPivot.position : transform.position;
    }

    // Conversio nomes a la frontera amb Unity
    private static MyVector3 ToMy(Vector3 v) { return new MyVector3(v.x, v.y, v.z); }
    private static Vector3 ToUnity(MyVector3 v) { return new Vector3(v.x, v.y, v.z); }
}


