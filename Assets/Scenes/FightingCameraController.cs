using UnityEngine;
using UnityEngine.Tilemaps;

public class FightingCameraController : MonoBehaviour
{
    [Header("Players - AUTO DETECTED")]
    public Transform player1;
    public Transform player2;

    [Header("Camera Settings")]
    public float followSpeed = 3f;
    public float minCameraSize = 5f;
    public float maxCameraSize = 12f;
    public float zoomPadding = 3f;

    [Header("Boundary Settings")]
    public bool autoDetectTilemapBounds = true;
    public float boundaryPadding = 1f; 

    [Header("Manual Camera Boundaries (if auto-detect disabled)")]
    public float leftBoundary = -10f;
    public float rightBoundary = 10f;
    public float topBoundary = 8f;
    public float bottomBoundary = -2f;

    [Header("Manual Player Boundaries (if auto-detect disabled)")]
    public float playerLeftBound = -8f;
    public float playerRightBound = 8f;
    public float playerTopBound = 6f;
    public float playerBottomBound = -1f;

    [Header("Debug")]
    public bool showBounds = true;
    public bool disablePlayerConstraints = false; 

    private Camera cam;
    private Vector3 targetPosition;
    private float targetCameraSize;

    private float detectedLeftBound;
    private float detectedRightBound;
    private float detectedTopBound;
    private float detectedBottomBound;
    private bool boundsDetected = false;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;

        if (autoDetectTilemapBounds)
        {
            DetectTilemapBounds();
        }
    }

    void DetectTilemapBounds()
    {
        Tilemap[] tilemaps = FindObjectsOfType<Tilemap>();

        if (tilemaps.Length == 0)
        {
            Debug.LogWarning("⚠️ No tilemaps found! Using manual boundaries.");
            autoDetectTilemapBounds = false;
            return;
        }

        Bounds combinedBounds = new Bounds();
        bool firstBounds = true;

        foreach (Tilemap tilemap in tilemaps)
        {
            BoundsInt cellBounds = tilemap.cellBounds;

            if (cellBounds.size.x > 0 && cellBounds.size.y > 0)
            {
                Vector3 min = tilemap.CellToWorld(new Vector3Int(cellBounds.xMin, cellBounds.yMin, 0));
                Vector3 max = tilemap.CellToWorld(new Vector3Int(cellBounds.xMax, cellBounds.yMax, 0));

                Bounds worldBounds = new Bounds();
                worldBounds.SetMinMax(min, max);

                if (firstBounds)
                {
                    combinedBounds = worldBounds;
                    firstBounds = false;
                }
                else
                {
                    combinedBounds.Encapsulate(worldBounds);
                }

                Debug.Log($"🗺️ Tilemap '{tilemap.name}' bounds: {worldBounds}");
            }
        }

        if (!firstBounds)
        {
            detectedLeftBound = combinedBounds.min.x + boundaryPadding;
            detectedRightBound = combinedBounds.max.x - boundaryPadding;
            detectedBottomBound = combinedBounds.min.y + boundaryPadding;
            detectedTopBound = combinedBounds.max.y - boundaryPadding;

            boundsDetected = true;

            Debug.Log($"✅ Auto-detected tilemap bounds:");
            Debug.Log($"   Left: {detectedLeftBound:F1}, Right: {detectedRightBound:F1}");
            Debug.Log($"   Bottom: {detectedBottomBound:F1}, Top: {detectedTopBound:F1}");
            Debug.Log($"   Total size: {detectedRightBound - detectedLeftBound:F1} x {detectedTopBound - detectedBottomBound:F1}");
        }
        else
        {
            Debug.LogWarning("⚠️ Could not detect tilemap bounds! Using manual boundaries.");
            autoDetectTilemapBounds = false;
        }
    }

    void Update()
    {
        if (player1 == null || player2 == null) return;

        CalculateCameraTarget();
        MoveCameraToTarget();

        if (!disablePlayerConstraints)
        {
            EnforceBoundaries();
        }
    }

    void CalculateCameraTarget()
    {
        Vector3 midpoint = (player1.position + player2.position) / 2f;
        float distance = Vector3.Distance(player1.position, player2.position);

        targetCameraSize = Mathf.Clamp((distance / 2f) + zoomPadding, minCameraSize, maxCameraSize);
        targetPosition = new Vector3(midpoint.x, midpoint.y, transform.position.z);

        float leftCamBound = boundsDetected ? detectedLeftBound : leftBoundary;
        float rightCamBound = boundsDetected ? detectedRightBound : rightBoundary;
        float bottomCamBound = boundsDetected ? detectedBottomBound : bottomBoundary;
        float topCamBound = boundsDetected ? detectedTopBound : topBoundary;

        targetPosition.x = Mathf.Clamp(targetPosition.x, leftCamBound, rightCamBound);
        targetPosition.y = Mathf.Clamp(targetPosition.y, bottomCamBound, topCamBound);
    }

    void MoveCameraToTarget()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
        if (cam.orthographic)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetCameraSize, followSpeed * Time.deltaTime);
        }
    }

    void EnforceBoundaries()
    {
        float leftPlayerBound = boundsDetected ? detectedLeftBound : playerLeftBound;
        float rightPlayerBound = boundsDetected ? detectedRightBound : playerRightBound;
        float bottomPlayerBound = boundsDetected ? detectedBottomBound : playerBottomBound;
        float topPlayerBound = boundsDetected ? detectedTopBound : playerTopBound;

        ConstrainPlayerPosition(player1, leftPlayerBound, rightPlayerBound, bottomPlayerBound, topPlayerBound);
        ConstrainPlayerPosition(player2, leftPlayerBound, rightPlayerBound, bottomPlayerBound, topPlayerBound);
    }

    void ConstrainPlayerPosition(Transform player, float left, float right, float bottom, float top)
    {
        if (player == null) return;

        Vector3 playerPos = player.position;
        bool positionChanged = false;

        if (playerPos.x < left)
        {
            playerPos.x = left;
            positionChanged = true;
        }
        else if (playerPos.x > right)
        {
            playerPos.x = right;
            positionChanged = true;
        }

        if (playerPos.y < bottom)
        {
            playerPos.y = bottom;
            positionChanged = true;
        }
        else if (playerPos.y > top)
        {
            playerPos.y = top;
            positionChanged = true;
        }

        if (positionChanged)
        {
            player.position = playerPos;
            Debug.Log($"🚧 Constrained {player.name} to tilemap bounds");
        }
    }

    public void SetPlayers(Transform p1, Transform p2)
    {
        player1 = p1;
        player2 = p2;
        Debug.Log($"📹 Camera tracking set to: {p1.name} and {p2.name}");
    }

    public void RecalculateBounds()
    {
        if (autoDetectTilemapBounds)
        {
            DetectTilemapBounds();
        }
    }

    void OnDrawGizmos()
    {
        if (!showBounds) return;

        float left = boundsDetected ? detectedLeftBound : (autoDetectTilemapBounds ? leftBoundary : playerLeftBound);
        float right = boundsDetected ? detectedRightBound : (autoDetectTilemapBounds ? rightBoundary : playerRightBound);
        float bottom = boundsDetected ? detectedBottomBound : (autoDetectTilemapBounds ? bottomBoundary : playerBottomBound);
        float top = boundsDetected ? detectedTopBound : (autoDetectTilemapBounds ? topBoundary : playerTopBound);

        Gizmos.color = disablePlayerConstraints ? Color.gray : Color.green;
        DrawBoundingBox(left, right, bottom, top);

        if (cam != null && cam.orthographic)
        {
            Gizmos.color = Color.yellow;
            float height = cam.orthographicSize * 2f;
            float width = height * cam.aspect;
            Vector3 camPos = transform.position;

            Vector3[] corners = {
                new Vector3(camPos.x - width/2, camPos.y - height/2, camPos.z),
                new Vector3(camPos.x + width/2, camPos.y - height/2, camPos.z),
                new Vector3(camPos.x + width/2, camPos.y + height/2, camPos.z),
                new Vector3(camPos.x - width/2, camPos.y + height/2, camPos.z)
            };

            for (int i = 0; i < 4; i++)
            {
                Gizmos.DrawLine(corners[i], corners[(i + 1) % 4]);
            }
        }

        if (player1 != null && player2 != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(player1.position, 0.5f);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player2.position, 0.5f);

            Gizmos.color = Color.white;
            Gizmos.DrawLine(player1.position, player2.position);
        }
    }

    void DrawBoundingBox(float left, float right, float bottom, float top)
    {
        Vector3 bottomLeft = new Vector3(left, bottom, 0);
        Vector3 bottomRight = new Vector3(right, bottom, 0);
        Vector3 topRight = new Vector3(right, top, 0);
        Vector3 topLeft = new Vector3(left, top, 0);

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);
    }
}
