using UnityEngine;
using System.Collections;

public class CameraFolllow : MonoBehaviour
{
    public GameObject player;
    public GameObject bosspoint;
    public float timeOffset = 2f;
    public Vector3 posOffset;
    private Vector3 velocity;
    public GameObject targetObject;
    public Camera cam;
    public float targetSize;
    private Vector3 targetPosition;

    void Start()
    {
        cam = GetComponent<Camera>();
        targetObject = player; 
        targetSize = cam.orthographicSize;
        targetPosition = player.transform.position + posOffset;
    }

    void Update()
    {
        if (targetObject != null)
            targetPosition = targetObject.transform.position + posOffset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            timeOffset
        );
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetSize,
            Time.deltaTime * 1f
        );
    }

    public void TrainCamera()
    {
        timeOffset = 0.1f;
    }

    public void NormalCamera()
    {
        timeOffset = 0.3f;
    }

    public void BossMode()
    {
        targetSize = 7f;          
        targetObject = bosspoint;
    }

    public void PlayerMode()
    {
        StartCoroutine(ZoomCoroutine());
    }

    private IEnumerator ZoomCoroutine()
    {
        yield return new WaitForSeconds(2f);
        targetSize = 5f;          
        targetObject = player;    
    }
}
