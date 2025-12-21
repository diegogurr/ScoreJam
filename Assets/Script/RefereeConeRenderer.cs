using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RefereeConeRenderer : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private RefereeController referee;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Rendering (2D Sorting)")]
    [SerializeField] private int orderInLayer = 5;

    [Header("Mesh")]
    [SerializeField] private float meshResolution = 1f;

    private Mesh viewMesh;

    private void Awake()
    {
        ApplySorting();
        viewMesh = new Mesh();
        viewMesh.name = "Referee FOV Mesh";
        GetComponent<MeshFilter>().mesh = viewMesh;
    }

    private void OnValidate()
    {
        ApplySorting();
    }

    private void ApplySorting()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr != null)
            mr.sortingOrder = orderInLayer;
    }

    private void LateUpdate()
    {
        if (GameManager.I.State != GameState.Playing)
        {
            viewMesh.Clear();
            return;
        }

        DrawFieldOfView();
    }

    private void DrawFieldOfView()
    {
        float viewRadius = referee.GetViewDistance();
        float viewAngle = referee.GetConeAngle();
        Vector2 forward = referee.GetForward();

        int rayCount = Mathf.RoundToInt(viewAngle * meshResolution);
        float stepAngleSize = viewAngle / rayCount;

        Vector3[] vertices = new Vector3[rayCount + 2];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = Vector3.zero;

        for (int i = 0; i <= rayCount; i++)
        {
            float angle = -viewAngle / 2 + stepAngleSize * i;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * forward;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, viewRadius, obstacleMask);

            float dst = hit ? hit.distance : viewRadius;
            vertices[i + 1] = (Vector3)(dir * dst);

            if (i < rayCount)
            {
                int triIndex = i * 3;
                triangles[triIndex] = 0;
                triangles[triIndex + 1] = i + 1;
                triangles[triIndex + 2] = i + 2;
            }
        }

        viewMesh.Clear();
        viewMesh.vertices = vertices;
        viewMesh.triangles = triangles;
        viewMesh.RecalculateNormals();
    }
}