using UnityEngine;

public class FixedCamera : MonoBehaviour
{
    public GameObject boss;
    public float timeOffset;
    public Vector3 posOffset;
    private Vector3 startPos;

    private Vector3 velocity;

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, boss.transform.position + posOffset, ref velocity, timeOffset);
    }
}