using UnityEngine;

public class ClampToBounds : MonoBehaviour
{
    [SerializeField] private BoxCollider2D bounds;

    private float minX, maxX, minY, maxY;

    private void Awake()
    {
        Bounds b = bounds.bounds;
        minX = b.min.x;
        maxX = b.max.x;
        minY = b.min.y;
        maxY = b.max.y;
    }

    private void LateUpdate()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}