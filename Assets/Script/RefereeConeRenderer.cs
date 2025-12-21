using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RefereeConeRenderer : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private RefereeController referee;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Mesh")]
    [SerializeField] private float meshResolution = 1f;

    private Mesh viewMesh;
    private MeshRenderer mr;
    private bool subscribedToLives;

    private void Awake()
    {
        viewMesh = new Mesh();
        viewMesh.name = "Referee FOV Mesh";
        GetComponent<MeshFilter>().mesh = viewMesh;
        mr = GetComponent<MeshRenderer>();
    }

    private void OnEnable()
    {
        TryHookIntoGameManager();
    }

    private void OnDisable()
    {
        if (subscribedToLives && GameManager.I != null)
            GameManager.I.OnLivesChanged -= HandleLivesChanged;
        subscribedToLives = false;
    }

    private void HandleLivesChanged(int lives)
    {
        UpdateConeColor(lives);
    }

    private void LateUpdate()
    {
        // GameManager Awake order isn't deterministic across objects; self-heal if we enabled before it existed.
        TryHookIntoGameManager();

        if (GameManager.I.State != GameState.Playing)
        {
            viewMesh.Clear();
            return;
        }

        if (referee != null)
            transform.position = referee.transform.position;

        DrawFieldOfView();
    }

    private void TryHookIntoGameManager()
    {
        if (subscribedToLives) return;
        if (GameManager.I == null) return;

        GameManager.I.OnLivesChanged += HandleLivesChanged;
        subscribedToLives = true;

        // Sync immediately (also covers start-of-run BroadcastAll).
        UpdateConeColor(GameManager.I.Lives);
    }

    private void UpdateConeColor(int lives)
    {
        if (mr == null) mr = GetComponent<MeshRenderer>();
        if (mr == null) return;
        if (GameManager.I == null) return;

        Color c = GameManager.I.GetRefereeConeColorForLives(lives);

        // Support common shader property names.
        var mat = mr.material;
        if (mat == null) return;

        if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
        else if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
        else if (mat.HasProperty("_TintColor")) mat.SetColor("_TintColor", c);
    }

    private void DrawFieldOfView()
    {
        if (referee == null)
        {
            viewMesh.Clear();
            return;
        }

        float viewRadius = referee.GetViewDistance();
        float viewAngle = referee.GetConeAngle();
        Vector2 forward = referee.GetForward();

        int rayCount = Mathf.Max(1, Mathf.RoundToInt(viewAngle * meshResolution));
        float stepAngleSize = viewAngle / rayCount;

        Vector3[] vertices = new Vector3[rayCount + 2];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = Vector3.zero;

        Vector2 origin = referee.transform.position;

        for (int i = 0; i <= rayCount; i++)
        {
            float angle = -viewAngle / 2 + stepAngleSize * i;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * forward; // world-space direction
            RaycastHit2D hit = Physics2D.Raycast(origin, dir, viewRadius, obstacleMask);

            float dst = hit ? hit.distance : viewRadius;
            // Convert to local-space so the mesh still renders correctly even if this object is rotated.
            Vector3 localDir = transform.InverseTransformDirection(dir);
            vertices[i + 1] = localDir * dst;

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