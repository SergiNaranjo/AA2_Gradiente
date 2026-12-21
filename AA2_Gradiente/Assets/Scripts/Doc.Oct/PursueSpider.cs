using UnityEngine;

public class PursueSpider : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Transform _origin;
    public float _offset = 10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _origin = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        _origin.forward += _target.forward * _offset;
    }
}
