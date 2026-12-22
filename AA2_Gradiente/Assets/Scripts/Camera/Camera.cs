using Unity.VisualScripting;
using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] private Transform docOckt;
    [SerializeField] private float smoothTime = 0.3f;
    public Vector3 velocity; 
    public Vector3 offset = new Vector3(0,3,-6);

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 target = docOckt.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, smoothTime);
    }
}
