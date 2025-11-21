using UnityEngine;

public class TopDownCameraFollow : MonoBehaviour
{
    public Transform target;
    public float height = 15f; 
    public float followSpeed = 8f;
    public float distance = 0f;
    public Vector3 offset = new Vector3(0, 0, 0);

    void LateUpdate()
    {
        Vector3 desiredPos = target.position + new Vector3(0, height, -distance) + offset;

        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        // Always look at the player from above (straight down)
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
