using UnityEngine;

public class CameraFollow : MonoBehaviour 
{
    public Transform target;
    public float smooth = 8f;
    float fixedX;

    void Start() => fixedX = transform.position.x;

    void LateUpdate()
    {
        if (target == null)
            return;

        float y = transform.position.y;
        if (target.position.y > y)
            y = Mathf.Lerp(y, target.position.y, smooth * Time.deltaTime);

        transform.position = new Vector3(fixedX, y, transform.position.z);
    }
}
